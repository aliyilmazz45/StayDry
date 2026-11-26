using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Presentation;
using StayDry.World;
using StayDry.Traffic;
using StayDry.Splash;
using StayDry.Health;
if(!Application.isPlaying)throw new Exception("Play required");
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();
var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();
var stream=UnityEngine.Object.FindAnyObjectByType<EndlessWorldController>();
var traffic=UnityEngine.Object.FindAnyObjectByType<TrafficController>();
var splash=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();
var camera=UnityEngine.Object.FindAnyObjectByType<RunnerCamera>();
var health=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();
var keyboard=UnityEngine.Object.FindAnyObjectByType<RunnerKeyboardInput>();
var source=UnityEngine.Object.FindAnyObjectByType<TrafficSequencePreview>();
source.enabled=false;
var keyboardSo=new SerializedObject(keyboard);keyboardSo.FindProperty("previewDistanceLimit").floatValue=0;keyboardSo.ApplyModifiedPropertiesWithoutUndo();
var advance=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);
var cameraLate=typeof(RunnerCamera).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic);
var waveField=typeof(SplashWaveView).GetField("wave",BindingFlags.Instance|BindingFlags.NonPublic);
var puddleSeen=new Dictionary<int,HashSet<string>>();var vehicleSeen=new Dictionary<int,HashSet<string>>();var waveSeen=new Dictionary<int,HashSet<string>>();
void Seen(Dictionary<int,HashSet<string>> map,int instance,string id){if(!map.TryGetValue(instance,out var ids)){ids=new HashSet<string>();map.Add(instance,ids);}ids.Add(id);}
void Require(bool value,string message){if(!value)throw new Exception(message);}
session.RestartRun();session.CompleteEntry();camera.Snap();
double nextRequest=0,maxDistanceError=0,maxCameraJump=0;int requests=0,accepted=0,groundChecks=0,rebaseWithTraffic=0,rebaseWithWave=0;
int maxRoad=0,maxEnv=0,maxPuddle=0,maxPasses=0,maxWaves=0;string firstPass=null;var startId=session.Session.RunId;
try
{
    for(int i=0;i<20000;i++)
    {
        if(session.Session.ActiveSeconds>=nextRequest)
        {
            var puddle=UnityEngine.Object.FindObjectsByType<PuddleController>(FindObjectsSortMode.None).Where(p=>splash.IsRegistered(p)&&p.Definition.SourceSide==-1&&p.Definition.CenterZ>=runner.Motion.Distance+36).OrderBy(p=>p.Definition.CenterZ).First();
            var pattern=requests%3==0?TrafficPattern.MotorcyclePair:requests%3==1?TrafficPattern.CarLeft:TrafficPattern.MinibusRight;
            if(traffic.TrySpawnPattern(pattern,puddle.Definition.CenterZ))accepted++;requests++;nextRequest+=9;
        }
        int rebases=stream.RebaseCount;var cameraRelative=camera.transform.position-runner.CameraTarget.position;
        advance.Invoke(session,new object[]{.05});
        Require(session.Session.State==RunState.Running,"Unexpected stop at step "+i);
        if(stream.RebaseCount!=rebases)
        {
            if(traffic.ActiveVehicleCount>0)rebaseWithTraffic++;if(splash.Waves.Count>0)rebaseWithWave++;
            maxCameraJump=Math.Max(maxCameraJump,(camera.transform.position-runner.CameraTarget.position-cameraRelative).magnitude);
        }
        cameraLate.Invoke(camera,null);
        maxDistanceError=Math.Max(maxDistanceError,Math.Abs(runner.OriginDistance+runner.transform.position.z-runner.Motion.Distance));
        Require(maxDistanceError<.002,"Logical/rendered distance diverged");
        maxRoad=Math.Max(maxRoad,stream.ActiveRoads);maxEnv=Math.Max(maxEnv,stream.ActiveEnvironment);maxPuddle=Math.Max(maxPuddle,stream.ActivePuddles);maxPasses=Math.Max(maxPasses,splash.RegisteredPassCount);maxWaves=Math.Max(maxWaves,splash.Waves.Count);
        if(i%20==0)
        {
            var hits=Physics.RaycastAll(runner.transform.position+Vector3.up*2,Vector3.down,4).Where(h=>h.collider!=runner.GetComponent<CharacterController>()).ToArray();Require(hits.Length>0,"Missing streamed ground");Require(hits.Any(h=>Math.Abs(h.point.y)<.05),"Unexpected ground height: "+string.Join(",",hits.Select(h=>h.collider.name+":"+h.point.y)));groundChecks++;
            foreach(var pair in stream.RoadSlots){var segment=pair.Value.GetComponent<StreetSegment>();Require(Math.Abs(segment.Entry.position.z-(pair.Key*4-runner.OriginDistance))<.002,"Road seam mismatch");}
            foreach(var p in UnityEngine.Object.FindObjectsByType<PuddleController>(FindObjectsSortMode.None))if(splash.IsRegistered(p))Seen(puddleSeen,p.GetInstanceID(),p.Definition.Id);
            foreach(var v in UnityEngine.Object.FindObjectsByType<TrafficVehicleView>(FindObjectsSortMode.None))if(v.Pass!=null){Seen(vehicleSeen,v.GetInstanceID(),v.Pass.Id);if(firstPass==null)firstPass=v.Pass.Id;}
            foreach(var v in UnityEngine.Object.FindObjectsByType<SplashWaveView>(FindObjectsSortMode.None)){var w=(SplashWave)waveField.GetValue(v);if(w!=null)Seen(waveSeen,v.GetInstanceID(),w.Id);}
        }
    }
    Require(accepted==requests,"Rejected QA source requests");Require(stream.RebaseCount>=10,"No repeated rebase");Require(stream.CreatedRoads<=64&&stream.CreatedEnvironment<=24&&stream.CreatedPuddles<=24,"Unbounded terrain objects");
    Require(traffic.PooledVehicleObjects<=6&&splash.PooledWaveObjects<=32&&traffic.RememberedRuntimeTokens==0,"Unbounded traffic/wave/history");
    Require(health.State.Current==100,"Unexpected far-field QA damage");
    bool replay=splash.SubmitVehicleSweep(startId,firstPass,VehicleKind.Car,-1,10000,-10000,session.Session.ActiveSeconds-.01,session.Session.ActiveSeconds);
    Require(!replay,"Closed pass replay accepted");
    session.Pause();camera.Snap();
    return new{method="20000 common-clock steps of .05 seconds, real CharacterController + streamed colliders",distance=runner.Motion.Distance,score=runner.Motion.FurthestDistance,seconds=session.Session.ActiveSeconds,renderZ=runner.transform.position.z,origin=runner.OriginDistance,rebases=stream.RebaseCount,rebaseWithTraffic,rebaseWithWave,maxDistanceError,maxCameraJump,groundChecks,requests,accepted,health=health.State.Current,created=new{road=stream.CreatedRoads,environment=stream.CreatedEnvironment,puddle=stream.CreatedPuddles,vehicle=traffic.PooledVehicleObjects,wave=splash.PooledWaveObjects},maximum=new{road=maxRoad,environment=maxEnv,puddle=maxPuddle,passes=maxPasses,waves=maxWaves},reused=new{puddle=puddleSeen.Count(p=>p.Value.Count>1),vehicle=vehicleSeen.Count(p=>p.Value.Count>1),wave=waveSeen.Count(p=>p.Value.Count>1)},rememberedTokens=traffic.RememberedRuntimeTokens,closedReplayRejected=!replay,oldStreetActive=GameObject.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).First(t=>t.name=="StreetRoot").gameObject.activeSelf};
}
finally{session.Pause();}
