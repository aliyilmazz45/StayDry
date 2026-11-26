using System;
using System.Linq;
using UnityEngine;
using StayDry.Run;
using StayDry.Equipment;
using StayDry.Persistence;
namespace StayDry.Shop
{
    public enum ShopTab { Stock,Appearance }
    [DisallowMultipleComponent]
    public sealed class RunShopController:MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunBoostController boosts;
        [SerializeField] private PlayerProfileController profile;
        private bool busy;
        private long lastIssued;
        public bool IsOpen {get;private set;}
        public ShopTab Tab {get;private set;}
        public ShopProduct PendingProduct {get;private set;}
        public long PendingOperation {get;private set;}
        public string Message {get;private set;}="";
        public event Action Changed;
        public PlayerProfileController Profile=>profile;
        private bool Allowed=>isActiveAndEnabled&&session!=null&&boosts!=null&&boosts.IsOpen&&profile!=null&&profile.CanTrade;
        private bool Trading=>IsOpen&&Allowed&&!busy;
        private void OnEnable()
        {
            if(boosts!=null){boosts.BindShop(this);boosts.Changed+=ValidateOpen;}if(session!=null)session.Session.StateChanged+=Phase;if(profile!=null)profile.Changed+=Notify;
        }
        private void OnDisable(){if(boosts!=null)boosts.Changed-=ValidateOpen;if(session!=null)session.Session.StateChanged-=Phase;if(profile!=null)profile.Changed-=Notify;Close();}
        private void Notify()=>Changed?.Invoke();
        private void Phase(RunState state)=>ValidateOpen();
        private void ValidateOpen(){if(IsOpen&&!Allowed)Close();else Notify();}
        public bool Open(){if(!Allowed||busy)return false;if(IsOpen)return true;IsOpen=true;Tab=ShopTab.Stock;Message="";ClearQuote();Notify();return true;}
        private void ClearQuote(){PendingProduct=null;PendingOperation=0;}
        public void Close(){if(busy)return;IsOpen=false;ClearQuote();Message="";Notify();}
        public void SetTab(ShopTab tab){if(!Trading||(tab!=ShopTab.Stock&&tab!=ShopTab.Appearance))return;Tab=tab;ClearQuote();Message="";Notify();}
        public bool RequestPurchase(string id)
        {
            if(!Trading)return false;var product=ShopCatalog.Find(id);if(product==null||product.Price<=0)return false;
            var p=profile.Store.Current;if(product.Type==ShopProductType.Appearance&&p.unlocked.Contains(product.AppearanceId))return false;
            long previous=Math.Max(lastIssued,p.lastPurchase);
            if(previous==long.MaxValue){Message="İşlem sınırına ulaşıldı.";Notify();return false;}
            PendingProduct=product;PendingOperation=lastIssued=previous+1;Message="";Notify();return true;
        }
        public void CancelPurchase(){if(busy)return;ClearQuote();Message="";Notify();}
        public bool ConfirmPurchase(long operation)
        {
            if(!Trading||PendingProduct==null||operation<=0||operation!=PendingOperation)return false;
            var product=PendingProduct;var p=profile.Store.Current;
            if(p.gold<product.Price){Message="Yetersiz altın. Koşuda altın toplayabilirsin.";Notify();return false;}
            if(product.Type==ShopProductType.Stock&&p.stocks[(int)product.Boost]>=1000000){Message="Bu ürünün stoğu dolu.";Notify();return false;}
            busy=true;bool ok;
            try{ok=profile.BuyProduct(operation,product);if(ok){ClearQuote();Message=product.Type==ShopProductType.Stock?"1 adet stok eklendi. Hazırlıkta Kullan ile seçebilirsin.":"Görünüm açıldı. Kullanmak için Seç'e bas.";}else Message=string.IsNullOrEmpty(profile.Message)?"İşlem yapılamadı; stok ve altın değişmedi.":profile.Message;}
            finally{busy=false;}
            if(!Allowed)Close();else Notify();return ok;
        }
        public bool SelectAppearance(string id)
        {
            if(!Trading||!ShopCatalog.Products.Any(x=>x.Type==ShopProductType.Appearance&&x.AppearanceId==id))return false;
            busy=true;bool ok;try{ok=profile.SelectAppearance(id);if(ok){ClearQuote();Message="Görünüm seçildi. Can ve koruma aynı.";}else Message=profile.Message;}finally{busy=false;}
            if(!Allowed)Close();else Notify();return ok;
        }
    }
}
