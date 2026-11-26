using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Input;
using StayDry.Traffic;
using StayDry.Splash;
using StayDry.Health;
using StayDry.Equipment;
using StayDry.Presentation;
if(!Application.isPlaying)throw new Exception("Play required");
int mode=SessionState.GetInt("S14.Defense",0); //0none,1correct,2wrong
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var r=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var d=UnityEngine.Object.FindAnyObjectByType<EncounterDirectorController>();var input=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();var health=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var water=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();var camera=UnityEngine.Object.FindAnyObjectByType<RunnerCamera>();var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);
var boost=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();boost.OpenPreparation();boost.ClearSelection();for(int j=0;j<5;j++)boost.Toggle((BoostKind)j);if(!boost.StartSelected())throw new Exception("Boosted defense start rejected");input.SetKeyboardInput(Vector2.zero,0);Canvas.ForceUpdateCanvases();PointerEventData finger=null;bool raised=false;double hitAt=-1;
try
{
    for(int i=0;i<5000;i++)
    {
        var p=d.LastPlan;int lane=p==null?1:TrafficRules.Side(p.Pattern)<0?2:TrafficRules.Side(p.Pattern)>0?0:1;
        if(r.Motion.TargetLane<lane)input.RequestLaneStep(1);else if(r.Motion.TargetLane>lane)input.RequestLaneStep(-1);
        if(p!=null&&TrafficRules.Kind(p.Pattern)==VehicleKind.Minibus&&!raised&&mode!=0&&s.Session.ActiveSeconds>=p.WaveAt+.15-1e-8)
        {
            int side=TrafficRules.Side(p.Pattern)*(mode==2?-1:1);finger=new PointerEventData(EventSystem.current){pointerId=902,button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,bar.Area.TransformPoint(new Vector2(side*80,0)))};ExecuteEvents.Execute(bar.gameObject,finger,ExecuteEvents.pointerDownHandler);raised=true;
        }
        r.SetMoveInput(Vector2.zero);tick.Invoke(s,new object[]{.05});
        if(water.HitCount>0&&hitAt<0)hitAt=s.Session.ActiveSeconds;
        if(hitAt>=0&&(mode==0||s.Session.ActiveSeconds>=p.WaveAt+.65-1e-8))
        {
            if(p==null||TrafficRules.Kind(p.Pattern)!=VehicleKind.Minibus)throw new Exception("Unexpected earlier damage");double expected=mode==1?2:10;if(Math.Abs(water.LastAppliedDamage-expected)>.0001)throw new Exception("Minibus far defense mismatch "+water.LastAppliedDamage);
            double expectedRain=mode==0?0:3;double expectedHealth=200-expected-expectedRain;if(Math.Abs(health.State.Current-expectedHealth)>.0001||health.MissingExposureSamples!=0)throw new Exception("Combined rain/wave mismatch "+health.State.Current);s.Pause();camera.Snap();return new{mode,pattern=p.Pattern.ToString(),s.Session.ActiveSeconds,p.WaveAt,p.CrossingZ,playerZ=r.OriginDistance+r.transform.position.z,raw=water.LastRawDamage,applied=water.LastAppliedDamage,rain=health.RainApplied,recovery=health.Recovered,missingExposure=health.MissingExposureSamples,health=health.State.Current,lane=r.Motion.CurrentLane,barFingerUsed=raised,speed=r.Motion.ForwardSpeed};
        }
    }
    throw new Exception("No generated minibus hit");
}
finally{if(finger!=null)ExecuteEvents.Execute(bar.gameObject,finger,ExecuteEvents.pointerUpHandler);s.Pause();}
