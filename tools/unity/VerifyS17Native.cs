using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using StayDry.Shop;
using StayDry.Persistence;
using StayDry.Equipment;
using StayDry.Presentation;
using StayDry.Run;
using StayDry.Health;
using StayDry.Umbrella;
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var shop=UnityEngine.Object.FindAnyObjectByType<RunShopController>();var p=UnityEngine.Object.FindAnyObjectByType<PlayerProfileController>();var b=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var prep=UnityEngine.Object.FindAnyObjectByType<BoostPreparationView>();var view=UnityEngine.Object.FindAnyObjectByType<RunShopView>();var h=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var um=UnityEngine.Object.FindAnyObjectByType<UmbrellaController>();var slot=um.GetComponent<VisualSlot>();var root=slot.Root;
void Check(bool ok,string note){if(!ok)throw new Exception(note);}
var prepCard=(RectTransform)new SerializedObject(prep).FindProperty("card").objectReferenceValue;var card=(RectTransform)new SerializedObject(view).FindProperty("card").objectReferenceValue;var confirm=(UnityEngine.UI.Button)new SerializedObject(view).FindProperty("confirmButton").objectReferenceValue;
void Click(string name)=>card.Find(name).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
void Product(int i)=>Click("Product"+i);
void Tick(double t)=>typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(s,new object[]{t});
try{
 Check(p.DirectoryPath.Contains("/S17/native-profile")&&p.Store.Current.gold==200,"Isolated QA funding 200");Check(b.IsOpen&&s.Session.State==RunState.Ready,"Cold prep");b.Toggle(BoostKind.Raincoat);b.Toggle(BoostKind.Hat);prepCard.Find("OpenShop").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();Check(shop.IsOpen,"Saved preparation button opens shop");Check(!b.StartSelected()&&s.Session.RunId==Guid.Empty,"No hidden start");
 Product(2);long stale=shop.PendingOperation;view.Cancel();Product(0);Check(!shop.ConfirmPurchase(stale),"Old cancelled quote rejected");view.Cancel();Check(p.Store.Current.gold==200,"Cancel no charge");
 for(int i=0;i<5;i++){Product(i);var product=shop.PendingProduct;Check(product!=null&&product.Type==ShopProductType.Stock,"Stock offer");long before=p.Store.Current.gold,op=shop.PendingOperation;confirm.onClick.Invoke();confirm.onClick.Invoke();Check(!shop.ConfirmPurchase(op),"Duplicate operation rejected");Check(p.Store.Current.gold==before-product.Price,"One debit per confirmed purchase");Check(p.Store.Current.stocks[i]==4&&b.Inventory.Count((BoostKind)i)==4,"One synced stock grant");}
 Check(p.Store.Current.gold==110,"Full stock set90");Click("AppearanceTab");var startMatrix=slot.transform.localToWorldMatrix;int colliders=um.GetComponentsInChildren<Collider>(true).Length;
 Product(1);Check(shop.PendingProduct.Id=="look_mint","Mint offer");confirm.onClick.Invoke();Check(p.Store.Current.gold==50&&p.Store.Current.appearance=="default","Unlock separate from select");Product(1);Check(p.Store.Current.appearance=="mint_umbrella"&&slot.CurrentVisual.name.Contains("_Alt"),"Mint visible");Check(slot.Root==root&&slot.transform.localToWorldMatrix==startMatrix&&um.GetComponentsInChildren<Collider>(true).Length==colliders,"Stable roots and collision");Product(0);Check(p.Store.Current.appearance=="default"&&!slot.CurrentVisual.name.Contains("_Alt"),"Default free select");Product(1);Check(p.Store.Current.gold==50,"Owned reselect free");
 Click("Back");Check(!shop.IsOpen&&b.IsOpen&&b.Selection.Mask==5,"Return keeps selection");prepCard.Find("StartRun").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();Check(s.Session.State==RunState.Entering,"Still uses entry");Check(p.Store.Current.stocks[0]==4,"No early consumption");Tick(1.8);Check(s.Session.State==RunState.Running,"Active handoff");Check(h.State.Capacity==170&&h.State.Current==170,"Only selected gear changes stats");Check(Math.Abs(um.State.SideProtection-.7)<1e-8,"Cosmetic does not improve protection");var counts=new[]{3,4,3,4,4};for(int i=0;i<5;i++)Check(p.Store.Current.stocks[i]==counts[i]&&b.Inventory.Count((BoostKind)i)==counts[i],"Purchased stock consumed exactly once");Check(slot.CurrentVisual.name.Contains("_Alt"),"Appearance persists into run");
 var id=s.Session.RunId;b.OpenPreparation();prep.OpenShop();Tick(20);Check(shop.IsOpen&&s.Session.State==RunState.Paused&&s.Session.RunId==id&&s.Session.ActiveSeconds==0,"Shopping same paused run, no clock");Click("AppearanceTab");Check(p.Flush(),"Saved final profile");Canvas.ForceUpdateCanvases();
 return new{qaInitialGold=200,stockSetCost=90,mintCost=60,gold=p.Store.Current.gold,stocks=p.Store.Current.stocks,appearance=p.Store.Current.appearance,lastOperation=p.Store.Current.lastPurchase,duplicatesRejected=true,cancelFree=true,staleQuoteRejected=true,preparationSelectionPreserved=true,paidStockConsumedOnce=true,capacity=h.State.Capacity,sideProtection=um.State.SideProtection,stableVisualRoot=true,samePausedRun=true,activeSeconds=s.Session.ActiveSeconds,openModel=slot.CurrentVisual.name,profilePath=p.DirectoryPath};
}finally{s.Pause();}
