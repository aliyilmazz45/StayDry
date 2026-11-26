using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Traffic;
using StayDry.Splash;
using StayDry.Presentation;
if(!Application.isPlaying)throw new Exception("Play required");
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var traffic=UnityEngine.Object.FindAnyObjectByType<TrafficController>();var sequence=UnityEngine.Object.FindAnyObjectByType<TrafficSequencePreview>();var splash=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();var health=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();
string action=SessionState.GetString("S08.Action","Read");bool? accepted=null;
void StopWhen(Func<RunStep,bool> condition,double deadline)
{
    var id=session.Session.RunId;Action<RunStep> stop=null;stop=step=>{if(id!=session.Session.RunId){session.AfterStepped-=stop;return;}if(condition(step)||step.ActiveSeconds>=deadline){session.AfterStepped-=stop;session.Pause();}};session.AfterStepped+=stop;
}
void NewRun(bool normal)
{
    sequence.enabled=normal;session.RestartRun();session.CompleteEntry();
}
if(action=="Default"){NewRun(true);StopWhen(s=>s.ActiveSeconds>=6.5,7);}
if(action=="DefaultFinish"){session.Resume();StopWhen(s=>s.ActiveSeconds>=30&&traffic.ActiveVehicleCount==0,31.5);}
if(action=="Bus"||action=="Car"||action=="Pair")
{
    NewRun(false);accepted=traffic.TrySpawnPattern(action=="Bus"?TrafficPattern.MinibusLeft:action=="Car"?TrafficPattern.CarLeft:TrafficPattern.MotorcyclePair,24);
    if(accepted!=true)throw new Exception("Manual pattern rejected");StopWhen(s=>s.ActiveSeconds>=2.5,3);
}
if(action=="WaveOnly"){session.Resume();StopWhen(s=>traffic.ActiveVehicleCount==0&&traffic.State.Roads==RoadMask.Both&&splash.Waves.Count>0,5.2);}
if(action=="TryOther"||action=="TryCar"||action=="AcceptRight")
{
    session.Resume();accepted=traffic.TrySpawnPattern(action=="TryCar"?TrafficPattern.CarLeft:TrafficPattern.MotorcycleRight,24);session.Pause();
}
if(action=="Free"){session.Resume();StopWhen(s=>traffic.ActiveVehicleCount==0&&traffic.State.Roads==RoadMask.None,6);}
if(action=="FinishPair"){session.Resume();StopWhen(s=>s.ActiveSeconds>=4.7&&traffic.ActiveVehicleCount==0&&traffic.State.Roads==RoadMask.None,5.2);}
if(action.StartsWith("Profile:"))
{
    NewRun(false);var pattern=(TrafficPattern)Enum.Parse(typeof(TrafficPattern),action.Substring(8));accepted=traffic.TrySpawnPattern(pattern,24);session.Pause();
}
if(action=="Swap"||action=="Restore")
{
    var view=UnityEngine.Object.FindObjectsByType<TrafficVehicleView>(FindObjectsSortMode.None).First(v=>v.Pass!=null);var slot=view.Visual;
    var id=view.Pass.Id;var kind=view.Pass.Kind;var roads=traffic.State.Roads;double hp=health.State.Current;
    if(action=="Swap")
    {
        var prefab=(GameObject)new SerializedObject(slot).FindProperty("visualPrefab").objectReferenceValue;SessionState.SetString("S08.OriginalModel",AssetDatabase.GetAssetPath(prefab));
        slot.Replace(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDryArt_v01/Prefabs/VH01_Car.prefab"));
    }
    else slot.Replace(AssetDatabase.LoadAssetAtPath<GameObject>(SessionState.GetString("S08.OriginalModel","")));
    if(view.Pass.Id!=id||view.Pass.Kind!=kind||traffic.State.Roads!=roads||health.State.Current!=hp)throw new Exception("Model swap changed traffic or health");
}
if(action=="Core")NewRun(false);
var camera=Camera.main;
var views=UnityEngine.Object.FindObjectsByType<TrafficVehicleView>(FindObjectsSortMode.None).Where(v=>v.Pass!=null).Select(v=>
{
    var renderers=v.GetComponentsInChildren<Renderer>();Bounds b=new Bounds(v.transform.position,Vector3.zero);if(renderers.Length>0){b=renderers[0].bounds;foreach(var r in renderers.Skip(1))b.Encapsulate(r.bounds);}
    var vp=camera==null?Vector3.zero:camera.WorldToViewportPoint(b.center);float pixels=camera==null?0:Mathf.Abs(camera.WorldToScreenPoint(b.center+Vector3.up*b.extents.y).y-camera.WorldToScreenPoint(b.center-Vector3.up*b.extents.y).y);
    return new{id=v.Pass.Id,group=v.Pass.GroupId,kind=v.Pass.Kind.ToString(),side=v.Pass.Side,z=v.transform.position.z+traffic.OriginDistance,ends=v.Pass.EndAt,model=v.Visual.CurrentVisual.name,renderers=renderers.Length,inCamera=vp.z>0&&vp.x>=0&&vp.x<=1&&vp.y>=0&&vp.y<=1,screenHeightPixels=pixels};
}).ToArray();
return new{action,requestAccepted=accepted,state=session.Session.State.ToString(),time=session.Session.ActiveSeconds,reservationTime=traffic.State.Now,roads=traffic.State.Roads.ToString(),leases=traffic.State.Count,vehicles=traffic.ActiveVehicleCount,spawned=traffic.SpawnedGroups,rejected=traffic.RejectedRequests,sequenceEnabled=sequence.enabled,sequenceAttempted=sequence.AttemptedCount,health=health.State.Current,wetness=health.State.Wetness01,x=runner.transform.position.x,z=runner.OriginDistance+runner.transform.position.z,run=session.Session.RunId.ToString(),trafficRunMatches=traffic.RunId==session.Session.RunId,views,waves=splash.Waves.Select(w=>new{id=w.Id,pass=w.PassId,kind=w.Kind.ToString(),side=w.SourceSide,z=w.CenterZ,end=w.EndTime,consumed=w.Consumed}).ToArray(),emitted=splash.EmittedCount,hits=splash.HitCount,applied=splash.LastAppliedDamage};
