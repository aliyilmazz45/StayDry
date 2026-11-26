using System;
using UnityEngine;
using StayDry.Persistence;
using StayDry.Equipment;
using StayDry.Run;
using StayDry.Economy;
var p=UnityEngine.Object.FindAnyObjectByType<PlayerProfileController>();var b=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var c=UnityEngine.Object.FindAnyObjectByType<RunCoinController>();
void Check(bool ok,string note){if(!ok)throw new Exception(note);}
var data=p.Store.Current;Check(data.gold==7&&data.gems==2,"Gold and gems cold load");for(int i=0;i<5;i++)Check(data.stocks[i]==2&&b.Inventory.Count((BoostKind)i)==2,"Stock cold load");Check(data.appearance=="qa_blue"&&!data.sound&&!data.haptics&&Math.Abs(data.volume-.4f)<1e-6,"Settings and appearance cold load");Check(AudioListener.volume==0,"Mute applied");Check(c.Wallet.Balance==0&&s.Session.State==RunState.Ready,"Fresh session separate from old ledger");Check(!p.Store.Continue(Guid.Parse(data.run)),"Old continuation cannot repeat after reload");Check(p.Store.CommitStart(Guid.Parse(data.run),data.runMask),"Old start is idempotent");Check(p.Store.Current.stocks[0]==2,"No extra stock charge");p.Flush();
return new{coldLoad=true,gold=data.gold,gems=data.gems,stocks=data.stocks,appearance=data.appearance,volume=data.volume,sound=data.sound,haptics=data.haptics,newRunWallet=c.Wallet.Balance,phase=s.Session.State.ToString(),oldOperationsDoNotRepeat=true,loadStatus=p.LoadStatus};
