using System;
using UnityEngine;
using StayDry.Shop;
using StayDry.Persistence;
using StayDry.Equipment;
using StayDry.Run;
using StayDry.Umbrella;
using StayDry.Presentation;
var p=UnityEngine.Object.FindAnyObjectByType<PlayerProfileController>();var b=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var shop=UnityEngine.Object.FindAnyObjectByType<RunShopController>();var slot=UnityEngine.Object.FindAnyObjectByType<UmbrellaController>().GetComponent<VisualSlot>();var data=p.Store.Current;
void Check(bool ok,string note){if(!ok)throw new Exception(note);}
Check(data.gold==50&&data.gems==3,"Saved currencies");var expected=new[]{3,4,3,4,4};for(int i=0;i<5;i++)Check(data.stocks[i]==expected[i]&&b.Inventory.Count((BoostKind)i)==expected[i],"Saved and runtime stocks");Check(data.appearance=="mint_umbrella"&&slot.CurrentVisual.name.Contains("_Alt"),"Saved choice applied visibly");Check(s.Session.State==RunState.Ready&&s.Session.RunId==Guid.Empty,"Fresh ready state");Check(!p.Store.PurchaseAppearance(data.lastPurchase,"mint_umbrella",60),"Replay does not spend");Check(shop.Open(),"Cold shop open");shop.SetTab(ShopTab.Appearance);
return new{coldLoad=true,gold=data.gold,gems=data.gems,stocks=data.stocks,appearance=data.appearance,openModel=slot.CurrentVisual.name,oldPurchaseRejected=true,loadStatus=p.LoadStatus,state=s.Session.State.ToString()};
