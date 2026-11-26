using System;
using UnityEngine;
using UnityEditor;
using StayDry.Shop;
using StayDry.Equipment;
using StayDry.Persistence;
using StayDry.Run;
var p=UnityEngine.Object.FindAnyObjectByType<PlayerProfileController>();var shop=UnityEngine.Object.FindAnyObjectByType<RunShopController>();var b=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var view=UnityEngine.Object.FindAnyObjectByType<RunShopView>();
if(!p.DirectoryPath.Contains("native-zero-profile")||p.Store.Current.gold!=0||b.Inventory.Count(BoostKind.Hat)!=0)throw new Exception("QA zero profile required");if(!shop.Open()||!shop.RequestPurchase("stock_hat"))throw new Exception("Open zero offer");long op=shop.PendingOperation;if(shop.ConfirmPurchase(op))throw new Exception("Cannot afford");if(p.Store.Current.gold!=0||p.Store.Current.lastPurchase!=0||b.Inventory.Count(BoostKind.Hat)!=0)throw new Exception("Rejected purchase changed state");var confirm=(UnityEngine.UI.Button)new SerializedObject(view).FindProperty("confirmButton").objectReferenceValue;if(confirm.interactable)throw new Exception("Unaffordable confirmation must be disabled");return new{zeroGold=true,zeroStocks=true,purchaseRejected=true,confirmationDisabled=true,gold=p.Store.Current.gold,stock=b.Inventory.Count(BoostKind.Hat),operation=p.Store.Current.lastPurchase};
