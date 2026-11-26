using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Input;
using StayDry.Health;
using StayDry.Umbrella;
using StayDry.Splash;
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var health=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var umbrella=UnityEngine.Object.FindAnyObjectByType<UmbrellaController>();var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();var water=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);
void Step(int count){for(int i=0;i<count;i++)tick.Invoke(session,new object[]{.05});}
void Check(bool ok,string message){if(!ok)throw new Exception(message);}
session.RestartRun();session.CompleteEntry();health.ApplyDamage(25);Check(health.State.Current==75&&health.State.Wetness01==.25,"Health/wetness regression");health.ApplyDamage(75);Check(session.Session.State==RunState.Lost,"Loss transition");double time=session.Session.ActiveSeconds,distance=runner.Motion.Distance;Step(100);Check(time==session.Session.ActiveSeconds&&distance==runner.Motion.Distance,"Lost advanced clock/motion");session.ShowResults();Check(session.Session.State==RunState.Results,"Results transition");
session.RestartRun();session.CompleteEntry();var run=session.Session.RunId;var body=runner.GetComponent<CharacterController>();var target=runner.CameraTarget;var pivot=runner.UmbrellaPivot;var prefab=new SerializedObject(runner.Visual).FindProperty("visualPrefab").objectReferenceValue as GameObject;runner.Visual.Replace(prefab);Check(run==session.Session.RunId&&body==runner.GetComponent<CharacterController>()&&target==runner.CameraTarget&&pivot==runner.UmbrellaPivot,"Visual swap changed gameplay root");
Canvas.ForceUpdateCanvases();var pointer=new PointerEventData(EventSystem.current){pointerId=954,button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,bar.Area.TransformPoint(new Vector2(80,0)))};
try
{
    ExecuteEvents.Execute(bar.gameObject,pointer,ExecuteEvents.pointerDownHandler);Step(100);Check(umbrella.State.Phase==UmbrellaPhase.Cooldown&&umbrella.VisualAxis==0,"Forced five second return: phase="+umbrella.State.Phase+" used="+umbrella.State.UsedSeconds.ToString("R")+" visual="+umbrella.VisualAxis);
    session.Pause();double frozen=session.Session.ActiveSeconds,cooldown=umbrella.State.CooldownRemaining;Step(30);Check(session.Session.ActiveSeconds==frozen&&umbrella.State.CooldownRemaining==cooldown,"Pause consumed cooldown");
    session.Resume();Step(100);Check(umbrella.VisualAxis==0&&umbrella.State.EffectiveSide==0,"Stale held intent restarted umbrella");
    session.RestartRun();Check(session.Session.RunId!=run&&health.State.Current==100&&health.State.Wetness01==0&&runner.Motion.Distance==0&&runner.OriginDistance==0&&umbrella.State.CooldownRemaining==0&&water.Waves.Count==0,"New run failed reset");
    return new{healthAndWetness=true,lostStopsClockAndMotion=true,resultsAndRestart=true,visualSwapPreservesBodyAndAnchors=true,umbrellaFiveSecondForcedReturn=true,pauseFreezesCooldown=true,noStaleReactivation=true,newRunClearsHealthOriginWaterAndUmbrella=true};
}
finally{ExecuteEvents.Execute(bar.gameObject,pointer,ExecuteEvents.pointerUpHandler);session.Pause();}
