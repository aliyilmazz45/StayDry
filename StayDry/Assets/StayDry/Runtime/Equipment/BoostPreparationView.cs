using UnityEngine;
namespace StayDry.Equipment
{
    public sealed class BoostPreparationView : MonoBehaviour
    {
        [SerializeField] private RunBoostController controller;
        [SerializeField] private StayDry.Shop.RunShopController shop;
        [SerializeField] private StayDry.Persistence.PlayerProfileController profile;
        [SerializeField] private UnityEngine.UI.Text balance;
        [SerializeField] private GameObject panel;
        [SerializeField] private RectTransform safeArea,card;
        [SerializeField] private UnityEngine.UI.Text summary,status;
        [SerializeField] private UnityEngine.UI.Button startButton,cancelButton;
        [SerializeField] private UnityEngine.UI.Button[] boostButtons;
        [SerializeField] private UnityEngine.UI.Text[] boostLabels;
        private static readonly string[] Names={"Yağmurluk · +50 can","Çizme · +30 can","Şapka · +20 can","Şemsiye · Yan koruma %80","Şemsiye · Bekleme %20 kısa"};
        private Rect lastSafe;
        private int lastW,lastH;
        private void OnEnable(){if(controller!=null)controller.Changed+=Refresh;if(profile!=null)profile.Changed+=Refresh;Refresh();}
        private void OnDisable(){if(controller!=null)controller.Changed-=Refresh;if(profile!=null)profile.Changed-=Refresh;}
        private void Update()
        {
            if(safeArea==null||card==null||Screen.width<=0||Screen.height<=0)return;
            var safe=Screen.safeArea;if(safe==lastSafe&&Screen.width==lastW&&Screen.height==lastH)return;
            lastSafe=safe;lastW=Screen.width;lastH=Screen.height;
            safeArea.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);safeArea.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);safeArea.offsetMin=safeArea.offsetMax=Vector2.zero;
            float scale=Mathf.Min(1,Mathf.Min((safeArea.rect.width-24)/500,(safeArea.rect.height-24)/478));card.localScale=Vector3.one*Mathf.Max(.1f,scale);
        }
        private void Refresh()
        {
            if(panel==null)return;bool open=controller!=null&&controller.isActiveAndEnabled&&controller.IsOpen;panel.SetActive(open);if(!open)return;
            if(balance!=null&&profile!=null&&profile.Store!=null){var saved=profile.Store.Current;balance.text=$"Birikim: {saved.gold} altın · {saved.gems} elmas";}
            for(int i=0;i<boostButtons.Length;i++)
            {
                var kind=(BoostKind)i;bool offered=BoostSelection.IsOffered(kind);if(boostButtons[i]!=null&&boostButtons[i].gameObject.activeSelf!=offered)boostButtons[i].gameObject.SetActive(offered);if(!offered)continue;int stock=controller.Inventory.Count(kind);bool selected=controller.Selection.Selected(kind);
                boostLabels[i].text=$"{Names[i]}\n<size=15>Stok: {stock}  ·  {(selected?"SEÇİLDİ":stock==0?"STOK YOK":"dokun: kullan")}</size>";
                boostButtons[i].interactable=stock>0||selected;boostButtons[i].GetComponent<UnityEngine.UI.Image>().color=selected?new Color(.17f,.71f,.68f):new Color(.14f,.22f,.31f);
            }
            bool valid=controller.Selection.TryBuild(out var run);startButton.interactable=valid;cancelButton.gameObject.SetActive(controller.CanCancel);
            summary.text=valid?$"Başlangıç canı: {run.InitialCapacity:0}":"Seçili boost stokta yok.\nDevam etmek için seçimi kaldır.";
            status.text=!string.IsNullOrEmpty(controller.Message)?controller.Message:valid?"Boostsuz koşu ücretsizdir.\nSeçili stok, koşu başlayınca 1 azalır.":"Stokta olmayan seçimle koşu başlatılamaz.";
        }
        public void SelectRaincoat()=>controller.Toggle(BoostKind.Raincoat);
        public void SelectBoots()=>controller.Toggle(BoostKind.Boots);
        public void SelectHat()=>controller.Toggle(BoostKind.Hat);
        public void ClearSelection()=>controller.ClearSelection();
        public void StartSelected()=>controller.StartSelected();
        public void OpenShop(){if(shop!=null)shop.Open();}
        public void CancelPreparation()=>controller.CancelPreparation();
    }
}
