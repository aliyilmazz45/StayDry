using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Input;
using StayDry.Umbrella;
using StayDry.Equipment;
using StayDry.Health;
using StayDry.Economy;
using StayDry.Traffic;
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var boost=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var entry=UnityEngine.Object.FindAnyObjectByType<RunEntryController>();var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var health=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var coins=UnityEngine.Object.FindAnyObjectByType<RunCoinController>();var router=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();var um=UnityEngine.Object.FindAnyObjectByType<UmbrellaController>();var director=UnityEngine.Object.FindAnyObjectByType<EncounterDirectorController>();
var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);void Tick(double dt)=>tick.Invoke(s,new object[]{dt});void Check(bool value,string note){if(!value)throw new Exception(note);}void Near(double value,double expected,string note)=>Check(Math.Abs(value-expected)<1e-5,note+" "+value);
void All(){boost.ClearSelection();for(int i=0;i<5;i++)boost.Toggle((BoostKind)i);}
void Count(int value){for(int i=0;i<5;i++)Check(boost.Inventory.Count((BoostKind)i)==value,"Atomic stock count");}
void Start(){Check(boost.StartSelected(),"Start selected");Check(s.Session.State==RunState.Entering,"Must enter first");}
try{
 Check(boost.IsOpen,"Cold preparation");All();Start();Count(3);var cancelled=s.Session.RunId;Tick(.7);Near(s.Session.ActiveSeconds,0,"No active entry time");Near(runner.Motion.FurthestDistance,0,"No entry score");Near(health.ApplyDamage(10),0,"No entry damage");Check(coins.Wallet.Balance==0&&director.LastPlan==null,"No entry money/traffic");Check(runner.Visual.Root.localPosition.z<0,"Exit visual moving");var pos=runner.Visual.Root.localPosition;entry.TogglePause();Tick(10);Check(runner.Visual.Root.localPosition==pos,"Pause pose");Check(!entry.Skip(),"Paused skip rejected");Check(entry.Cancel(),"Cancel entry");Count(3);Check(boost.IsOpen&&s.Session.State==RunState.Ready,"Cancel returns preparation");Check(!boost.Inventory.TryCommitStart(cancelled),"Cancelled transaction rejected");
 All();Start();Tick(1.8);Check(s.Session.State==RunState.Running,"Timed active handoff");Count(2);Near(health.State.Current,200,"Full health");Near(s.Session.ActiveSeconds,0,"No overshoot active time");Check(runner.Visual.Root.localPosition==Vector3.zero,"Visual home");var run=s.Session.RunId;entry.Skip();s.CompleteEntry();Count(2);Check(s.Session.RunId==run,"No double start");
 boost.OpenPreparation();All();Start();boost.Inventory.SetCount(BoostKind.Hat,0);Tick(2);Check(s.Session.State==RunState.Ready&&boost.IsOpen,"Stale stock returns prep");for(int i=0;i<5;i++)Check(boost.Inventory.Count((BoostKind)i)==(i==2?0:2),"No partial charge");boost.Inventory.SetCount(BoostKind.Hat,2);
 boost.ClearSelection();Start();Check(entry.Skip(),"Free skip");Count(2);Near(health.State.Current,100,"Free base health");router.SetKeyboardInput(Vector2.zero,0);Tick(.01);
 Canvas.ForceUpdateCanvases();var finger=new PointerEventData(EventSystem.current){pointerId=1501,button=PointerEventData.InputButton.Left};void Drag(float x){finger.position=RectTransformUtility.WorldToScreenPoint(null,bar.Area.TransformPoint(new Vector2(x,0)));ExecuteEvents.Execute(bar.gameObject,finger,ExecuteEvents.dragHandler);}
 finger.position=RectTransformUtility.WorldToScreenPoint(null,bar.Area.TransformPoint(new Vector2(80,0)));ExecuteEvents.Execute(bar.gameObject,finger,ExecuteEvents.pointerDownHandler);Tick(.2);Check(um.State.EffectiveSide==1,"Right side");Drag(0);Tick(.1);Check(um.State.Phase==UmbrellaPhase.Overhead&&um.State.CooldownRemaining==0,"Center does not terminate held drag");Drag(-80);Tick(.2);Check(um.State.EffectiveSide==-1&&um.VisualAxis<0,"Direct drag to left");Near(um.State.UsedSeconds,.4,"Shared gesture budget");Near(health.RainApplied,.4,"Rain only real side exposure");ExecuteEvents.Execute(bar.gameObject,finger,ExecuteEvents.pointerUpHandler);Tick(.01);Check(um.State.Phase==UmbrellaPhase.Cooldown,"Release starts cooldown");Count(2);
 for(int n=0;n<105;n++){var seq=coins.CurrentSequence;if(seq!=null){if(runner.Motion.TargetLane<seq.Lane)router.RequestLaneStep(1);if(runner.Motion.TargetLane>seq.Lane)router.RequestLaneStep(-1);}Tick(.05);}
 Check(coins.Wallet.Balance==7,"Seven real coin pickups");
 var profile=UnityEngine.Object.FindAnyObjectByType<StayDry.Persistence.PlayerProfileController>();Check(profile.Store.Current.gold==7,"Seven banked coins");Check(profile.Flush(),"Disk flush");Check(profile.Store.Current.gold==7,"Flush cannot duplicate credit");
 Check(profile.SetPreferences(false,.4f,false),"Persist preferences");Check(profile.UnlockAppearance("qa_blue"),"Unlock data");Check(profile.SelectAppearance("qa_blue"),"Select data");Check(profile.Store.Continue(s.Session.RunId),"Data-only continuation debit");Check(!profile.Store.Continue(s.Session.RunId),"No duplicate continuation");
 s.Pause();return new{bankedGold=profile.Store.Current.gold,gems=profile.Store.Current.gems,appearance=profile.Store.Current.appearance,settingsVolume=profile.Store.Current.volume,savePath=profile.DirectoryPath,entrySeconds=1.8,entryClock=0,entryScore=0,entryDamage=0,entryGold=0,timedHandoff=true,stockBefore=3,stockAfter=2,cancelNoCharge=true,duplicateNoCharge=true,staleStockAtomic=true,freeSkip=true,fullHealth=200,baseHealth=100,pausedPose=true,gestureRightCenterLeft=true,gestureUsed=.4,rain=health.RainApplied,healthAfterGesture=health.State.Current,gestureCooldown=um.State.CooldownRemaining};
}finally{s.Pause();}
