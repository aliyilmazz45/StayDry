using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Input;
using StayDry.Presentation;
using StayDry.World;
using StayDry.Traffic;
using StayDry.Splash;
using StayDry.Health;
if(!Application.isPlaying)throw new Exception("Play required");
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var source=UnityEngine.Object.FindAnyObjectByType<EncounterDirectorController>();var traffic=UnityEngine.Object.FindAnyObjectByType<TrafficController>();var water=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();var world=UnityEngine.Object.FindAnyObjectByType<EndlessWorldController>();var warning=UnityEngine.Object.FindAnyObjectByType<EncounterWarningView>();var camera=UnityEngine.Object.FindAnyObjectByType<RunnerCamera>();var input=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var health=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();
var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);var cameraLate=typeof(RunnerCamera).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic);var refresh=typeof(EncounterWarningView).GetMethod("Refresh",BindingFlags.Instance|BindingFlags.NonPublic);
void Check(bool valid,string message){if(!valid)throw new Exception(message);}
Canvas.ForceUpdateCanvases();Check(warning.CanPresent,"Warning not inside safe readable area");
session.RestartRun();session.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);camera.Snap();
var events=new List<object>();var patterns=new Dictionary<string,int>();var first=new List<string>();long previousIndex=0;int quietSamples=0,groundChecks=0,waves=0,maxActivePuddles=0,maxPasses=0;double maxEmissionError=0;
Action<SplashWave> emitted=wave=>{waves++;maxEmissionError=Math.Max(maxEmissionError,Math.Abs(wave.EmittedAt-source.LastPlan.WaveAt));};water.WaveEmitted+=emitted;
try
{
    for(int i=0;i<24000;i++)
    {
        var p=source.LastPlan;double desired=1;float umbrella=0;
        if(p!=null)
        {
            int side=TrafficRules.Side(p.Pattern);desired=side<0?2:side>0?0:1;
            double age=session.Session.ActiveSeconds-p.WaveAt;
            if(TrafficRules.Kind(p.Pattern)==VehicleKind.Minibus&&age>=.35&&age<.85)umbrella=side;
        }
        float horizontal=(float)Math.Sign(desired-runner.Motion.LaneCoordinate);if(Math.Abs(desired-runner.Motion.LaneCoordinate)<.02)horizontal=0;
        input.SetKeyboardInput(new Vector2(horizontal,0),umbrella);runner.SetMoveInput(new Vector2(horizontal,0));
        tick.Invoke(session,new object[]{.05});cameraLate.Invoke(camera,null);refresh.Invoke(warning,null);
        Check(session.Session.State==RunState.Running,"Run stopped: "+source.LastDecision+", H="+health.State.Current);
        Check(warning.CanPresent,"Warning presentation lost");
        p=source.LastPlan;
        if(p!=null&&p.Index!=previousIndex)
        {
            previousIndex=p.Index;string key=p.Pattern.ToString();if(!patterns.ContainsKey(key))patterns.Add(key,0);patterns[key]++;if(first.Count<2)first.Add(key);
            var proof=EncounterSafety.Prove(p,runner.Motion.BaselineDistance,new EncounterKinematics());Check(proof.Valid,proof.Reason);
            events.Add(new{p.Index,pattern=key,p.SpawnAt,p.WaveAt,p.CrossingZ,p.WaterEndAt,p.LeaseEndAt,p.QuietStart,warningSeconds=proof.WarningSeconds});
        }
        if(source.Director.IsQuiet(session.Session.ActiveSeconds)){Check(traffic.ActiveVehicleCount==0&&water.Waves.Count==0,"Quiet window contaminated");quietSamples++;}
        maxActivePuddles=Math.Max(maxActivePuddles,world.ActivePuddles);maxPasses=Math.Max(maxPasses,water.RegisteredPassCount);
        if(i%100==0){Check(Physics.RaycastAll(runner.transform.position+Vector3.up*2,Vector3.down,4).Any(hit=>hit.collider!=runner.GetComponent<CharacterController>()&&Math.Abs(hit.point.y)<.05),"Ground missing");groundChecks++;}
    }
    Check(source.Director.AcceptedCount>100,"No ongoing traffic");Check(quietSamples>3000,"No recurring quiet time");Check(source.RetainedDecisionCount<=64&&source.Director.RetainedHistoryCount<=3,"Unbounded decision history");Check(traffic.RememberedRuntimeTokens==0,"Unbounded pass history");Check(maxEmissionError<.0001,"Wave emission prediction diverged");
    session.Pause();camera.Snap();
    return new{method="24000x.05 common-clock steps; ideal lane/umbrella input via existing owners; health enabled",seconds=session.Session.ActiveSeconds,distance=runner.Motion.Distance,health=health.State.Current,wetness=health.State.Wetness01,accepted=source.Director.AcceptedCount,first,patterns,waves,quietSamples,groundChecks,maxEmissionError,rebases=world.RebaseCount,maxActivePuddles,maxPasses,retainedDecisions=source.RetainedDecisionCount,history=source.Director.RetainedHistoryCount,created=new{road=world.CreatedRoads,environment=world.CreatedEnvironment,puddle=world.CreatedPuddles,vehicle=traffic.PooledVehicleObjects,wave=water.PooledWaveObjects},events};
}
finally{water.WaveEmitted-=emitted;session.Pause();}
