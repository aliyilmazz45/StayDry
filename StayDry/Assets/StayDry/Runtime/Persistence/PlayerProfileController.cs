using System;
using System.IO;
using System.Linq;
using StayDry.Run;
using StayDry.Equipment;
using StayDry.Economy;
using UnityEngine;
namespace StayDry.Persistence
{
    [DefaultExecutionOrder(-350),DisallowMultipleComponent]
    public sealed class PlayerProfileController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunBoostController boosts;
        [SerializeField] private RunCoinController coins;
        [SerializeField] private StayDry.Runner.RunnerController runner;
        [SerializeField] private string directoryOverride="";
        private ProfileStore store;
        private bool applying;
        private float oldVolume;
        private bool audioOwned;
        public ProfileStore Store=>store;
        public double BestDistance=>store==null?0:store.BestDistance;
        public double PreviousBestDistance {get;private set;}
        public bool LastRunWasNewRecord {get;private set;}
        public string Message {get;private set;}="";
        public string LoadStatus {get;private set;}="";
        public event Action Changed;
        public string DirectoryPath=>string.IsNullOrEmpty(directoryOverride)?Path.Combine(Application.persistentDataPath,"StayDry"):directoryOverride;
        private void OnEnable()
        {
            if(!Application.isPlaying||session==null||boosts==null)return;
            oldVolume=AudioListener.volume;audioOwned=true;
            try{var repo=new ProfileFileRepository(DirectoryPath);store=new ProfileStore(repo);LoadStatus=repo.Status;Message=repo.ReadOnly?"Kayıt daha yeni bir sürüme ait. Bu sürümle koşu başlatılamaz.":"";ApplyStocks();ApplyPreferences();}
            catch(Exception ex) when(ex is IOException||ex is UnauthorizedAccessException||ex is ArgumentException){store=null;Message="Kayıt açılamadı: "+ex.Message;}
            session.Session.RunStarted+=BeginRun;session.Session.StateChanged+=OnStateChanged;boosts.Inventory.Changed+=InventoryChanged;if(coins!=null)coins.Changed+=BankCoins;
            BankCoins();Changed?.Invoke();
        }
        private void OnDisable()
        {
            Flush();if(session!=null){session.Session.RunStarted-=BeginRun;session.Session.StateChanged-=OnStateChanged;}if(boosts!=null)boosts.Inventory.Changed-=InventoryChanged;if(coins!=null)coins.Changed-=BankCoins;
            if(audioOwned){AudioListener.volume=oldVolume;audioOwned=false;}
        }
        private void OnStateChanged(RunState state)
        {
            if(store==null)return;
            if(state==RunState.Paused||state==RunState.Lost||state==RunState.Results||state==RunState.Ready||state==RunState.Fan)
            {
                CaptureBestDistance();
                if(store.HasPendingChanges)Flush();
            }
        }
        private void CaptureBestDistance()
        {
            if(store==null||runner==null||runner.Motion==null)return;
            double dist=runner.Motion.FurthestDistance;
            if(dist<=store.BestDistance)return;
            if(store.RecordBestDistance(dist,out bool isNew,false)&&isNew&&dist>=1.0&&dist>PreviousBestDistance)LastRunWasNewRecord=true;
        }
        private void ApplyStocks()
        {
            if(store==null||boosts==null)return;applying=true;try{var p=store.Current;for(int i=0;i<5;i++)boosts.Inventory.SetCount((BoostKind)i,p.stocks[i]);}finally{applying=false;}
        }
        private void ApplyPreferences(){if(store!=null){AudioListener.volume=store.Sound?store.Volume:0;}}
        private bool Result(bool success){if(!success)Message="Kayıt yazılamadı. Alanı ve klasör erişimini kontrol et. "+(store==null?"":store.LastError);else Message="";return success;}
        private bool BankCurrent(bool persist=true)
        {
            if(store==null)return false;if(coins==null||coins.Wallet.RunId==Guid.Empty)return true;
            var p=store.Current;if(p.run!=coins.Wallet.RunId.ToString()||!p.startCommitted)return true;
            return Result(store.BankGold(coins.Wallet.RunId,coins.Wallet.Balance,persist));
        }
        private void BankCoins()
        {
            // During active Running frames, accumulate earned coins in memory to avoid 15-25ms main-thread disk fsync hitches on every coin pickup;
            // atomic disk flush runs immediately on Pause/Lost/Results/Home/Shop/Quit/FocusLoss.
            bool running=session!=null&&session.Session.State==RunState.Running;
            BankCurrent(!running);Changed?.Invoke();
        }
        public bool PrepareNextRun()=>isActiveAndEnabled&&store!=null&&BankCurrent(false)&&Result(store.Flush());
        private void BeginRun(Guid id)
        {
            if(store==null)return;
            PreviousBestDistance=store.BestDistance;LastRunWasNewRecord=false;
            Result(store.BeginRun(id,session.Loadout==null?0:session.Loadout.Mask));Changed?.Invoke();
        }
        public bool CommitStart(Guid id,int mask)
        {
            if(!isActiveAndEnabled||store==null||session==null||boosts==null||session.Session.RunId!=id||session.Session.State!=RunState.Entering||boosts.Inventory.AuthorizedRun!=id)return false;
            var p=store.Current;
            if(p.run!=id.ToString()||p.runMask!=mask)return false;
            if(!p.startCommitted)for(int i=0;i<5;i++)if(boosts.Inventory.Count((BoostKind)i)!=p.stocks[i])return false;
            // No callbacks here: disk commit, volatile debit and Running must finish before UI notifications.
            return Result(store.CommitStart(id,mask));
        }
        private void InventoryChanged()
        {
            if(applying||store==null||boosts==null)return;
            var counts=Enumerable.Range(0,5).Select(i=>boosts.Inventory.Count((BoostKind)i)).ToArray();
            if(!Result(store.SetStocks(counts)))ApplyStocks();Changed?.Invoke();
        }
        public bool SpendContinue(Guid id)=>isActiveAndEnabled&&store!=null&&session!=null&&session.Session.State==RunState.Lost&&session.Session.RunId==id&&BankCurrent()&&Result(store.Continue(id));
        public bool CanTrade=>isActiveAndEnabled&&store!=null&&session!=null&&boosts!=null&&boosts.IsOpen&&!session.MenuBlocked&&session.Session.CanTrade;
        public bool BuyProduct(long operation,StayDry.Shop.ShopProduct product)
        {
            if(!CanTrade||product==null||StayDry.Shop.ShopCatalog.Find(product.Id)!=product||!BankCurrent())return false;
            bool ok=product.Type==StayDry.Shop.ShopProductType.Stock?store.PurchaseBoost(operation,product.Boost,product.Quantity,product.Price):store.PurchaseAppearance(operation,product.AppearanceId,product.Price);
            if(!Result(ok))return false;
            ApplyStocks();Changed?.Invoke();return true;
        }
        public bool SetPreferences(bool sound,float volume,bool haptics){if(store==null||!Result(store.SetPreferences(sound,volume,haptics)))return false;ApplyPreferences();Changed?.Invoke();return true;}
        public bool UnlockAppearance(string id){if(store==null||!Result(store.UnlockAppearance(id)))return false;Changed?.Invoke();return true;}
        public bool SelectAppearance(string id){if(store==null||!Result(store.SelectAppearance(id)))return false;Changed?.Invoke();return true;}
        public bool Flush(){if(store==null)return false;CaptureBestDistance();bool ok=BankCurrent(false);return ok&&Result(store.Flush());}
        private void OnApplicationPause(bool pause){if(pause)Flush();}
        private void OnApplicationFocus(bool focus){if(!focus)Flush();}
        private void OnApplicationQuit()=>Flush();
    }
}
