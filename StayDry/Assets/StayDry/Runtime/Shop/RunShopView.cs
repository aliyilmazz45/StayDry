using System.Linq;
using UnityEngine;
namespace StayDry.Shop
{
    public sealed class RunShopView:MonoBehaviour
    {
        [SerializeField] private RunShopController controller;
        [SerializeField] private GameObject panel,purchasePanel;
        [SerializeField] private RectTransform safeArea,card,purchaseCard;
        [SerializeField] private UnityEngine.UI.Text balance,status,purchaseBody,purchaseStatus;
        [SerializeField] private UnityEngine.UI.Button stockTab,appearanceTab,confirmButton;
        [SerializeField] private UnityEngine.UI.Button[] rows;
        [SerializeField] private UnityEngine.UI.Text[] labels;
        private Rect lastSafe;
        private int lastW,lastH;
        private void OnEnable(){if(controller!=null)controller.Changed+=Refresh;Refresh();}
        private void OnDisable(){if(controller!=null)controller.Changed-=Refresh;}
        private void Update()
        {
            if(safeArea==null||card==null||Screen.width<=0||Screen.height<=0)return;
            var safe=Screen.safeArea;if(safe==lastSafe&&Screen.width==lastW&&Screen.height==lastH)return;
            lastSafe=safe;lastW=Screen.width;lastH=Screen.height;
            safeArea.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);safeArea.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);safeArea.offsetMin=safeArea.offsetMax=Vector2.zero;
            float scale=Mathf.Max(.1f,Mathf.Min(1,Mathf.Min((safeArea.rect.width-24)/500,(safeArea.rect.height-24)/790)));card.localScale=Vector3.one*scale;if(purchaseCard!=null)purchaseCard.localScale=Vector3.one*scale;
        }
        private ShopProduct[] Visible()=>ShopCatalog.Products.Where(x=>x.Type==(controller.Tab==ShopTab.Stock?ShopProductType.Stock:ShopProductType.Appearance)).ToArray();
        private void Refresh()
        {
            if(panel==null)return;bool open=controller!=null&&controller.isActiveAndEnabled&&controller.IsOpen;panel.SetActive(open);if(!open)return;
            var profile=controller.Profile;if(profile==null||profile.Store==null)return;var p=profile.Store.Current;
            balance.text=$"Birikim: {p.gold} altın · {p.gems} elmas";var products=Visible();
            for(int i=0;i<rows.Length;i++)
            {
                rows[i].gameObject.SetActive(i<products.Length);if(i>=products.Length)continue;var product=products[i];
                bool owned=product.Type==ShopProductType.Appearance&&p.unlocked.Contains(product.AppearanceId);bool selected=owned&&p.appearance==product.AppearanceId;
                labels[i].text=product.Type==ShopProductType.Stock?$"{product.Title}\n1 adet · {product.Price} altın · Stok: {p.stocks[(int)product.Boost]}":$"{product.Title}\n{(selected?"SEÇİLİ":owned?"Sende var · Seç":product.Price+" altın · Kalıcı görünüm")}";
                rows[i].interactable=!selected&&profile.CanTrade;rows[i].GetComponent<UnityEngine.UI.Image>().color=selected?new Color(.12f,.52f,.5f):new Color(.1f,.29f,.35f);
            }
            stockTab.interactable=controller.Tab!=ShopTab.Stock;appearanceTab.interactable=controller.Tab!=ShopTab.Appearance;
            status.text=string.IsNullOrEmpty(controller.Message)?"Stok tek koşuluk; görünüm kalıcı.\nAçılan görünümü ayrıca Seç ile kullan.":controller.Message;
            var pending=controller.PendingProduct;purchasePanel.SetActive(pending!=null);if(pending==null)return;
            purchaseBody.text=$"{pending.Title}\n{pending.Quantity} adet · Toplam {pending.Price} altın\n{pending.Effect}";
            purchaseStatus.text=!string.IsNullOrEmpty(controller.Message)?controller.Message:p.gold<pending.Price?$"Yetersiz altın. {pending.Price-p.gold} altın daha gerekiyor.":"Onaylayınca altın düşer. Vazgeçmek ücretsizdir.";
            confirmButton.interactable=profile.CanTrade&&p.gold>=pending.Price;
        }
        private void Choose(int index)
        {
            if(controller==null||!controller.IsOpen)return;var products=Visible();if(index<0||index>=products.Length)return;var product=products[index];
            bool owned=product.Type==ShopProductType.Appearance&&controller.Profile.Store.Current.unlocked.Contains(product.AppearanceId);
            if(owned)controller.SelectAppearance(product.AppearanceId);else controller.RequestPurchase(product.Id);
        }
        public void Choose0()=>Choose(0);public void Choose1()=>Choose(1);public void Choose2()=>Choose(2);public void Choose3()=>Choose(3);public void Choose4()=>Choose(4);
        public void ShowStocks()=>controller.SetTab(ShopTab.Stock);public void ShowAppearances()=>controller.SetTab(ShopTab.Appearance);
        public void Confirm(){if(controller!=null)controller.ConfirmPurchase(controller.PendingOperation);}
        public void Cancel()=>controller.CancelPurchase();public void Back()=>controller.Close();
    }
}
