using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.EventSystems;
using StayDry.Shop;
using StayDry.Equipment;
using StayDry.Run;
int phase=SessionState.GetInt("S17.LayoutPhase",0);
var shop=UnityEngine.Object.FindAnyObjectByType<RunShopController>();var boosts=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var entry=UnityEngine.Object.FindAnyObjectByType<RunEntryController>();var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();if(phase==0){if(s.Session.CanCancelEntry)entry.Cancel();boosts.OpenPreparation();if(!shop.IsOpen&&!shop.Open())throw new Exception("Open shop layout");shop.SetTab(ShopTab.Stock);return new{stage="opened",width=Screen.width,height=Screen.height};}
var view=UnityEngine.Object.FindAnyObjectByType<RunShopView>();var so=new SerializedObject(view);void Check(bool ok,string message){if(!ok)throw new Exception(message);}void Layout(){typeof(RunShopView).GetMethod("Update",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(view,null);Canvas.ForceUpdateCanvases();}
string Hit(Vector2 position){var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=position},hits);return hits.Count==0?"NONE":hits[0].gameObject.name;}
Vector2 Center(RectTransform rect){var c=new Vector3[4];rect.GetWorldCorners(c);return(c[0]+c[2])*.5f;}
bool Fits(RectTransform rect){var c=new Vector3[4];rect.GetWorldCorners(c);var safe=Screen.safeArea;return c[0].x>=safe.xMin-1&&c[0].y>=safe.yMin-1&&c[2].x<=safe.xMax+1&&c[2].y<=safe.yMax+1;}
void TextFits(GameObject root){foreach(var t in root.GetComponentsInChildren<UnityEngine.UI.Text>()){if(!t.gameObject.activeInHierarchy)continue;Check(t.preferredHeight<=t.rectTransform.rect.height+1,"Clipped text "+t.name+" "+t.preferredHeight+"/"+t.rectTransform.rect.height);Check(!t.raycastTarget,"Text steals input");}}
Layout();var card=(RectTransform)so.FindProperty("card").objectReferenceValue;
if(phase==1)
{
 Check(Fits(card),"Shop outside safe area");TextFits(card.gameObject);Check(Hit(Center((RectTransform)card.Find("Product0")))=="Product0","Product raycast blocked");var safe=Screen.safeArea;Check(Hit(new Vector2(safe.center.x,safe.yMin+5))!="SwipeArea","Shop exposes swipe input");shop.RequestPurchase("stock_raincoat");return new{stage="stocks",width=Screen.width,height=Screen.height,shopSafe=true,textFits=true,productRaycast=true,shopBlocksGameplay=true};
}
if(phase==2)
{
 var purchaseCard=(RectTransform)so.FindProperty("purchaseCard").objectReferenceValue;Check(Fits(purchaseCard),"Purchase outside safe area");TextFits(purchaseCard.gameObject);var confirm=(UnityEngine.UI.Button)so.FindProperty("confirmButton").objectReferenceValue;Check(Hit(Center((RectTransform)confirm.transform))=="Confirm","Confirm raycast blocked");Check(Hit(Center((RectTransform)card.Find("Product4")))!="Product4","Modal exposes stock behind it");shop.CancelPurchase();shop.SetTab(ShopTab.Appearance);return new{stage="purchase",width=Screen.width,height=Screen.height,purchaseSafe=true,textFits=true,confirmRaycast=true,modalBlocksUnderlyingRows=true};
}
TextFits(card.gameObject);Check(card.Find("Product0").gameObject.activeInHierarchy&&card.Find("Product1").gameObject.activeInHierarchy&&!card.Find("Product2").gameObject.activeInHierarchy,"Appearance rows");return new{stage="appearances",width=Screen.width,height=Screen.height,appearanceRows=2,textFits=true};
