using System;
using UnityEngine;
using StayDry.Run;
using StayDry.Persistence;
using StayDry.Equipment;
var p=UnityEngine.Object.FindAnyObjectByType<PlayerProfileController>();var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var b=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();if(Screen.width!=540||Screen.height!=960)throw new Exception("Automatic portrait restore failed");if(p.Store.Current.gems!=2)throw new Exception("Gem debit did not persist");if(p.Store.Continue(Guid.Parse("313fa387-67ca-44e6-aef2-d70d3d52cf15")))throw new Exception("Old paid run cannot repeat");for(int i=0;i<5;i++)if(b.Inventory.Count((BoostKind)i)!=2)throw new Exception("Stocks reconsumed");if(s.Session.RunId!=Guid.Empty||s.Session.State!=RunState.Ready)throw new Exception("Cold state");return new{width=Screen.width,height=Screen.height,automaticPortraitAfter4K=true,gems=p.Store.Current.gems,gold=p.Store.Current.gold,stocks=p.Store.Current.stocks,oldPaidRunRejected=true,loadStatus=p.LoadStatus,state=s.Session.State.ToString()};
