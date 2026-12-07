using System;
using UnityEngine;
using StayDry.Run;
namespace StayDry.Equipment
{
    [DefaultExecutionOrder(-250),DisallowMultipleComponent]
    public sealed class RunBoostController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private StayDry.Shop.RunShopController shop;
        public void BindShop(StayDry.Shop.RunShopController owner){if(shop!=null&&shop!=owner)throw new InvalidOperationException("One shop owner");shop=owner;}
        private bool ShopOpen=>shop!=null&&shop.IsOpen;
        [SerializeField] private StayDry.Persistence.PlayerProfileController profile;
        public string StartFailureReason=>profile!=null&&!string.IsNullOrEmpty(profile.Message)?profile.Message:"Stok değişti. Seçimlerini kontrol et.";
        [SerializeField,Min(0)] private int starterStock=3;
        private BoostInventory inventory;
        private BoostSelection selection;
        private bool resumeOnCancel;
        private void Ensure(){if(inventory==null){inventory=new BoostInventory(starterStock);selection=new BoostSelection(inventory);}}
        public BoostInventory Inventory {get{Ensure();return inventory;}}
        public BoostSelection Selection {get{Ensure();return selection;}}
        public bool IsOpen {get;private set;}
        public bool CanCancel=>IsOpen&&session!=null&&session.Session.State!=RunState.Ready;
        public string Message {get;private set;}="";
        public event Action Changed;
        private void OnEnable()
        {
            if(!Application.isPlaying||session==null)return;
            Ensure();session.BindBoostOwner(this);inventory.Changed+=Notify;session.Session.RunStarted+=OnRunStarted;
            if(session.Session.RunId!=Guid.Empty)inventory.AuthorizeRun(session.Session.RunId,session.Loadout??new RunLoadout(0));
            IsOpen=session.Session.State==RunState.Ready;if(IsOpen)selection.Clear();Notify();
        }
        private void OnDisable(){if(inventory!=null)inventory.Changed-=Notify;if(session!=null)session.Session.RunStarted-=OnRunStarted;IsOpen=false;Notify();}
        private void Notify()=>Changed?.Invoke();
        private void OnRunStarted(Guid id){Inventory.AuthorizeRun(id,session.Loadout??new RunLoadout(0));IsOpen=false;resumeOnCancel=false;Selection.Clear();Message="";Notify();}
        public bool TryCommitStart(Guid run)
        {
            if(!isActiveAndEnabled||session==null||session.Session.State!=RunState.Entering||run!=session.Session.RunId)return false;
            if(profile!=null&&!profile.CommitStart(run,session.Loadout==null?0:session.Loadout.Mask))return false;
            return Inventory.TryCommitStart(run,false);
        }
        internal void PublishStart(Guid run)=>Inventory.PublishStart(run);
        public bool CancelEntry(string reason="")
        {
            if(session==null||!session.Session.CanCancelEntry||session.MenuBlocked)return false;
            if(!Inventory.CancelStart(session.Session.RunId))return false;
            session.CancelEntry();Selection.Clear();IsOpen=true;resumeOnCancel=false;Message=reason;Notify();return true;
        }
        public void CloseForContinue(){if(session==null||session.Session.State!=RunState.Fan)return;IsOpen=false;resumeOnCancel=false;Selection.Clear();Notify();}
        public void CloseForHome(){if(!IsOpen)return;IsOpen=false;resumeOnCancel=false;Selection.Clear();Message="";Notify();}
        public void OpenPreparation()
        {
            if(!isActiveAndEnabled||session==null||session.MenuBlocked||IsOpen)return;
            if(session.Session.CanCancelEntry){CancelEntry();return;}
            resumeOnCancel=session.Session.State==RunState.Running||session.Session.State==RunState.Entering||session.Session.State==RunState.Fan;
            if(resumeOnCancel)session.Pause();Selection.Clear();Message="";IsOpen=true;Notify();
        }
        public bool Toggle(BoostKind kind){if(!IsOpen||!isActiveAndEnabled||ShopOpen||session.MenuBlocked)return false;bool changed=Selection.Toggle(kind);Notify();return changed;}
        public void ClearSelection(){if(!IsOpen||ShopOpen||session.MenuBlocked)return;Selection.Clear();Notify();}
        public bool CancelPreparation(){if(!CanCancel||ShopOpen||session.MenuBlocked)return false;IsOpen=false;Selection.Clear();if(resumeOnCancel)session.Resume();resumeOnCancel=false;Notify();return true;}
        public bool StartSelected()
        {
            if(!isActiveAndEnabled||!IsOpen||ShopOpen||session==null||session.MenuBlocked||!Selection.TryBuild(out var frozen))return false;
            if(profile!=null&&!profile.PrepareNextRun()){Message=profile.Message;Notify();return false;}
            IsOpen=false;resumeOnCancel=false;Selection.Clear();session.RestartWithLoadout(frozen);Notify();return true;
        }
    }
}
