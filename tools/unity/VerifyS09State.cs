using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using StayDry.Run;
using StayDry.Runner;
using StayDry.World;
using StayDry.Presentation;
using StayDry.Traffic;
using StayDry.Splash;
using StayDry.Health;
if(!Application.isPlaying)throw new Exception("Play required");
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var r=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var w=UnityEngine.Object.FindAnyObjectByType<EndlessWorldController>();var t=UnityEngine.Object.FindAnyObjectByType<TrafficController>();var water=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();var h=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();
UnityEngine.Object.FindAnyObjectByType<TrafficSequencePreview>().enabled=false;
var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);
void Step(int count,Vector2 input){for(int i=0;i<count;i++){r.SetMoveInput(input);tick.Invoke(s,new object[]{.05});}}
void Check(bool valid,string message){if(!valid)throw new Exception(message);}
GameObject Source(VisualSlot slot)=>new SerializedObject(slot).FindProperty("visualPrefab").objectReferenceValue as GameObject;
try
{
    // Continuation of the 3 km run: pause cannot move/recycle time-dependent content.
    s.Pause();double pausedDistance=r.Motion.Distance,pausedTime=s.Session.ActiveSeconds,score=r.Motion.FurthestDistance;var run=s.Session.RunId;
    Step(20,Vector2.down);Check(r.Motion.Distance==pausedDistance&&s.Session.ActiveSeconds==pausedTime,"Pause advanced shared state");
    s.Resume();double min=pausedDistance;for(int i=0;i<3;i++){Step(1,Vector2.down);min=Math.Min(min,r.Motion.Distance);Check(r.Motion.FurthestDistance>=score,"Backstep reduced score");}
    Check(min<pausedDistance,"No physical bounded backstep");Step(30,Vector2.down);Check(Math.Abs(r.Motion.Offset+1.5)<.0001,"Backstep envelope changed");Check(s.Session.RunId==run,"Backstep changed run ID");
    // Presentation swap keeps stable collider, road ends, score and owner.
    var collider=r.GetComponent<CharacterController>();var target=r.CameraTarget;var pivot=r.UmbrellaPivot;score=r.Motion.FurthestDistance;r.Visual.Replace(Source(r.Visual));
    Check(collider==r.GetComponent<CharacterController>()&&target==r.CameraTarget&&pivot==r.UmbrellaPivot&&score==r.Motion.FurthestDistance,"Player visual owns gameplay anchors");
    var road=w.RoadSlots.First().Value;var segment=road.GetComponent<StreetSegment>();var entry=segment.Entry;var exit=segment.Exit;var roadCollider=road.GetComponentInChildren<Collider>();var roadVisual=road.GetComponent<VisualSlot>();Check(roadVisual!=null,"Missing street visual slot");roadVisual.Replace(Source(roadVisual));Check(entry==segment.Entry&&exit==segment.Exit&&roadCollider==road.GetComponentInChildren<Collider>(),"Street swap changed anchors/collider");
    s.RestartRun();s.CompleteEntry();Check(s.Session.RunId!=run&&r.OriginDistance==0&&r.Motion.FurthestDistance==0&&w.RebaseCount==0,"New run failed origin/identity reset");Check(water.EmittedCount==0&&water.HitCount==0&&water.RegisteredPassCount==0&&t.ActiveVehicleCount==0,"New run retained traffic/waves");
    Check(UnityEngine.Object.FindObjectsByType<PuddleController>(FindObjectsSortMode.None).Where(p=>water.IsRegistered(p)).All(p=>p.Definition.Id.StartsWith(s.Session.RunId.ToString("N"))),"New run retained puddle identity");
    Step(80,Vector2.zero);Check(t.TrySpawnPattern(TrafficPattern.CarLeft,24),"Car fixture not accepted");
    var car=UnityEngine.Object.FindAnyObjectByType<TrafficVehicleView>();var pass=car.Pass;car.Visual.Replace(Source(car.Visual));Check(object.ReferenceEquals(car.Pass,pass),"Vehicle swap replaced pass");
    Step(90,Vector2.zero);Check(water.HitCount==1&&h.State.Current==90,"First pooled car wave did not hit exactly once");int before=water.HitCount;double beforeHealth=h.State.Current;Step(2,Vector2.down);Step(20,Vector2.zero);Check(water.HitCount==before&&h.State.Current==beforeHealth,"Backtracking duplicated pooled wave damage");
    s.Pause();return new{pauseFrozen=true,backstepMinimum=min,backstepStart=pausedDistance,offsetLimit=-1.5,scorePreserved=true,playerAndRoadVisualSwap=true,vehicleVisualSwap=true,newRunReset=true,puddleIdsNewRun=true,carHits=water.HitCount,health=h.State.Current,noRepeatDamage=true,poolsAfterRestart=new{road=w.CreatedRoads,environment=w.CreatedEnvironment,puddle=w.CreatedPuddles,vehicle=t.PooledVehicleObjects,wave=water.PooledWaveObjects}};
}
finally{s.Pause();}
