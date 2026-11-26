using System;
using System.Reflection;
using UnityEngine;
using StayDry.Run;
using StayDry.Equipment;
using StayDry.Input;
using StayDry.Umbrella;
using StayDry.Health;
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var b=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var input=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var um=UnityEngine.Object.FindAnyObjectByType<UmbrellaController>();var h=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);
b.OpenPreparation();b.ClearSelection();for(int i=0;i<5;i++)b.Toggle((BoostKind)i);if(!b.StartSelected())throw new Exception("Boost start failed");
try{input.SetKeyboardInput(Vector2.zero,0);tick.Invoke(s,new object[]{.01});input.SetKeyboardInput(Vector2.zero,1);tick.Invoke(s,new object[]{5.0});if(um.State.Phase!=UmbrellaPhase.Cooldown||Math.Abs(um.State.CooldownRemaining-3.6)>1e-6||Math.Abs(h.State.Current-170)>1e-6)throw new Exception("Boosted five-second weather/cooldown mismatch");return new{capacity=h.State.Capacity,health=h.State.Current,rain=h.RainApplied,hold=um.State.UsedSeconds,cooldown=um.State.CooldownRemaining,protection=um.State.SideProtection,phase=um.State.Phase.ToString(),stock=b.Inventory.Count(BoostKind.Raincoat)};}finally{s.Pause();}
