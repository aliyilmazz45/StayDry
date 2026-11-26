using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Input;
using StayDry.Umbrella;
using StayDry.Splash;
using StayDry.Presentation;
if(!Application.isPlaying)throw new Exception("Play required");
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var world=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();var health=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var umbrella=UnityEngine.Object.FindAnyObjectByType<UmbrellaController>();
string action=SessionState.GetString("S07.Action","Read");
var puddles=UnityEngine.Object.FindObjectsByType<PuddleController>(FindObjectsSortMode.None);var left=puddles.First(x=>x.Definition.SourceSide==-1);
void CaptureAt(int count,double deadline)
{
    var run=session.Session.RunId;Action<RunStep> capture=null;
    capture=step=>{if(session.Session.RunId!=run){session.AfterStepped-=capture;return;}if(world.HitCount>=count||step.ActiveSeconds>=deadline){session.AfterStepped-=capture;session.Pause();}};
    session.AfterStepped+=capture;
}
void AimAt(int side,double time)
{
    var run=session.Session.RunId;Action<RunStep> aim=null;
    aim=step=>
    {
        if(session.Session.RunId!=run){session.Stepped-=aim;return;}if(step.ActiveSeconds<time)return;
        var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();var data=new PointerEventData(EventSystem.current){pointerId=702,button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,bar.Area.TransformPoint(bar.Area.rect.center+new Vector2(side*83,0)))};
        ExecuteEvents.Execute(bar.gameObject,data,ExecuteEvents.pointerDownHandler);session.Stepped-=aim;
    };
    session.Stepped+=aim;
}
if(action=="Baseline"||action=="Protected"||action=="WrongSide"||action=="Dry")
{
    left.WaterActive=action!="Dry";session.RestartRun();session.CompleteEntry();
    if(action=="Protected")AimAt(-1,7);if(action=="WrongSide")AimAt(1,7);
    CaptureAt(action=="Dry"?99:1,action=="Dry"?9:10);
}
if(action=="SecondProtected"){session.Resume();AimAt(1,19);CaptureAt(2,22);}
if(action=="Swap")
{
    var view=UnityEngine.Object.FindAnyObjectByType<SplashWaveView>();if(view==null)throw new Exception("Expected live paused wave");
    var slot=view.GetComponentInChildren<VisualSlot>();var prefab=(GameObject)new SerializedObject(slot).FindProperty("visualPrefab").objectReferenceValue;
    var id=world.Waves[0].Id;double h=health.State.Current;slot.Replace(prefab);
    var pslot=left.GetComponent<VisualSlot>();pslot.Replace((GameObject)new SerializedObject(pslot).FindProperty("visualPrefab").objectReferenceValue);
    if(world.Waves[0].Id!=id||health.State.Current!=h)throw new Exception("Visual replacement changed wave or health");
}
if(action=="Backtrack")
{
    session.Resume();var move=UnityEngine.Object.FindAnyObjectByType<TouchMovementControl>();var data=new PointerEventData(EventSystem.current){pointerId=701,button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,move.Area.TransformPoint(move.Area.rect.center+new Vector2(0,-54)))};ExecuteEvents.Execute(move.gameObject,data,ExecuteEvents.pointerDownHandler);
    double stop=session.Session.ActiveSeconds+1,minimum=runner.OriginDistance+runner.transform.position.z;Action<RunStep> back=null;
    back=step=>{minimum=Math.Min(minimum,runner.OriginDistance+runner.transform.position.z);SessionState.SetFloat("S07.MinBackZ",(float)minimum);if(step.ActiveSeconds>=stop){session.AfterStepped-=back;session.Pause();}};session.AfterStepped+=back;
}
return new{action,state=session.Session.State.ToString(),time=session.Session.ActiveSeconds,health=health.State.Current,wetness=health.State.Wetness01,emitted=world.EmittedCount,hits=world.HitCount,raw=world.LastRawDamage,applied=world.LastAppliedDamage,x=runner.transform.position.x,z=runner.OriginDistance+runner.transform.position.z,score=runner.Motion.FurthestDistance,minimumBackZ=SessionState.GetFloat("S07.MinBackZ",-1),runMatches=world.RunId==session.Session.RunId,umbrellaSide=umbrella.State.EffectiveSide,waves=world.Waves.Select(w=>new{id=w.Id,kind=w.Kind.ToString(),side=w.SourceSide,consumed=w.Consumed,emitted=w.EmittedAt,end=w.EndTime}).ToArray(),leftWet=left.WaterActive};
