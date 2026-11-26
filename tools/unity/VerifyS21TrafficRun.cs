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
using StayDry.Economy;
if(!Application.isPlaying)throw new Exception("Play required");
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var source=UnityEngine.Object.FindAnyObjectByType<EncounterDirectorController>();var traffic=UnityEngine.Object.FindAnyObjectByType<TrafficController>();var water=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();var world=UnityEngine.Object.FindAnyObjectByType<EndlessWorldController>();var camera=UnityEngine.Object.FindAnyObjectByType<RunnerCamera>();var input=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var health=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var warning=UnityEngine.Object.FindAnyObjectByType<EncounterWarningView>();
var fx=UnityEngine.Object.FindAnyObjectByType<StayDry.Presentation.RunFeedbackController>();int maxVisuals=0,maxParticles=0;var systems=fx.GetComponentsInChildren<ParticleSystem>(true);
var coins=UnityEngine.Object.FindAnyObjectByType<RunCoinController>();int coinAwards=0;long previousGold=0;int maxCoins=0;
Action onGold=()=>{long added=coins.Wallet.Balance-previousGold;previousGold=coins.Wallet.Balance;if(added<=0)return;coinAwards+=(int)added;double now=session.Session.ActiveSeconds;bool intro=coins.CurrentSequence.Id==1&&now<5.2;bool quiet=source.Director.QuietStart<=now&&now<source.Director.QuietEnd;if(!intro&&(!quiet||traffic.ActiveVehicleCount!=0||water.Waves.Count!=0))throw new Exception("Unsafe coin award");};coins.Changed+=onGold;
var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);var cameraLate=typeof(RunnerCamera).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic);var refresh=typeof(EncounterWarningView).GetMethod("Refresh",BindingFlags.Instance|BindingFlags.NonPublic);
void Check(bool valid,string message){if(!valid)throw new Exception(message);}
source.enabled=true;session.RestartRun();session.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);camera.Snap();Canvas.ForceUpdateCanvases();
var decisions=new Dictionary<string,int>();var plans=new Dictionary<long,EncounterPlan>();var emittedByPlan=new Dictionary<long,int>();var uniquePuddles=new HashSet<string>();var patterns=new Dictionary<string,int>();int waves=0,quietSamples=0,swipes=0,groundChecks=0,maxPuddles=0;double maxPlayerError=0,maxVehicleError=0,maxTimingError=0,maxRenderedOverlapError=0;
Action<SplashWave> onWave=wave=>
{
    waves++;var p=source.LastPlan;if(!emittedByPlan.ContainsKey(p.Index))emittedByPlan.Add(p.Index,0);emittedByPlan[p.Index]++;Check(uniquePuddles.Add(wave.PuddleId),"Puddle replayed");
    maxPlayerError=Math.Max(maxPlayerError,Math.Abs(wave.CenterZ-1.5-RunSpeedProfiles.Player.Distance(0,wave.EmittedAt+traffic.FlightLead)));maxTimingError=Math.Max(maxTimingError,Math.Abs(wave.EmittedAt-p.WaveAt));
    var view=UnityEngine.Object.FindObjectsByType<TrafficVehicleView>(FindObjectsSortMode.None).First(v=>v.Pass!=null&&v.Pass.Id==wave.PassId);maxVehicleError=Math.Max(maxVehicleError,Math.Abs(view.Pass.PositionAt(wave.EmittedAt)-TrafficRules.FrontOffset(view.Pass.Kind)-wave.CenterZ-1.5));
    double physicalAtEmission=runner.OriginDistance+runner.transform.position.z-RunSpeedProfiles.Player.Distance(wave.EmittedAt,session.Session.ActiveSeconds);maxRenderedOverlapError=Math.Max(maxRenderedOverlapError,Math.Abs(physicalAtEmission-(wave.CenterZ-1.5-RunSpeedProfiles.Player.Distance(wave.EmittedAt,wave.EmittedAt+traffic.FlightLead))));
};water.WaveEmitted+=onWave;
try
{
    for(int i=0;i<24000;i++)
    {
        var p=source.LastPlan;int lane=p==null?1:TrafficRules.Side(p.Pattern)<0?2:TrafficRules.Side(p.Pattern)>0?0:1;
        var line=coins.CurrentSequence;if(line!=null&&session.Session.ActiveSeconds>=line.Start-1.3&&session.Session.ActiveSeconds<=line.End+.3)lane=line.Lane;maxCoins=Math.Max(maxCoins,coins.ActiveCoins);
        if(runner.Motion.TargetLane<lane){if(input.RequestLaneStep(1))swipes++;}else if(runner.Motion.TargetLane>lane){if(input.RequestLaneStep(-1))swipes++;}
        float aim=0;if(p!=null&&TrafficRules.Kind(p.Pattern)==VehicleKind.Minibus){double age=session.Session.ActiveSeconds-p.WaveAt;if(age>=.15&&age<.65)aim=TrafficRules.Side(p.Pattern);}
        double due=source.Director.NextAttemptAt;input.SetKeyboardInput(Vector2.zero,aim);runner.SetMoveInput(Vector2.zero);tick.Invoke(session,new object[]{.05});if(session.Session.ActiveSeconds+1e-9>=due){string reason=source.LastDecision.StartsWith("Accepted:")?"Accepted":source.LastDecision;if(!decisions.ContainsKey(reason))decisions.Add(reason,0);decisions[reason]++;}cameraLate.Invoke(camera,null);refresh.Invoke(warning,null);
        Check(session.Session.State==RunState.Running,"Run stopped: H="+health.State.Current+" "+source.LastDecision);Check(runner.Motion.Offset==0,"Longitudinal input leaked");
        p=source.LastPlan;if(p!=null&&!plans.ContainsKey(p.Index)){plans.Add(p.Index,p);string key=p.Pattern.ToString();if(!patterns.ContainsKey(key))patterns.Add(key,0);patterns[key]++;}
        if(source.Director.IsQuiet(session.Session.ActiveSeconds)){Check(traffic.ActiveVehicleCount==0&&water.Waves.Count==0,"Dirty quiet window");quietSamples++;}
        maxPuddles=Math.Max(maxPuddles,world.ActivePuddles);maxVisuals=Math.Max(maxVisuals,water.ActiveVisualCount);maxParticles=Math.Max(maxParticles,systems.Sum(ps=>ps.particleCount));Check(systems.Length==6&&fx.GetComponentsInChildren<AudioSource>(true).Length==10&&maxParticles<=224,"Feedback budget unbounded");
        if(i%100==0){Check(Physics.RaycastAll(runner.transform.position+Vector3.up*2,Vector3.down,4).Any(h=>h.collider!=runner.GetComponent<CharacterController>()&&Math.Abs(h.point.y)<.05),"Ground gap");groundChecks++;}
    }
    int completed=0;foreach(var p in plans.Values)if(p.WaveAt<session.Session.ActiveSeconds-1e-5){completed++;Check(emittedByPlan.TryGetValue(p.Index,out var count)&&count==(p.Pattern==TrafficPattern.MotorcyclePair?2:1),"Encounter missing puddle pass: "+p.Index);}
    Check(completed>=204,"S21 reservation-gated frequency gain below25%: "+completed+" vs S20 163");Check(plans.Values.All(p=>TrafficRules.Kind(p.Pattern)!=VehicleKind.Minibus||p.WaveAt>=45),"Early minibus");Check(maxPlayerError<.0001&&maxVehicleError<.0001&&maxTimingError<.0001&&maxRenderedOverlapError<.001,"Alignment diverged");Check(runner.Motion.ForwardSpeed==4.5&&runner.Motion.Distance>5000,"Ramp not applied");Check(traffic.RememberedRuntimeTokens==0&&source.RetainedDecisionCount<=64,"Unbounded history");
    Check(health.MissingExposureSamples==0,"Missing weather sample");session.Pause();camera.Snap();return new{config=EncounterDirector.ConfigVersion,decisions,baselineCompleted=163,gainPercent=(completed/163.0-1)*100,maxVisuals,maxParticles,particleSystems=6,audioSources=10,gold=coins.Wallet.Balance,coinAwards,maxCoins,createdCoins=coins.CreatedCoins,claimedMask=coins.Wallet.ClaimedMask,method="24000x.05 common-clock real CharacterController; discrete lane requests and base umbrella, health enabled",time=session.Session.ActiveSeconds,distance=runner.Motion.Distance,speed=runner.Motion.ForwardSpeed,rain=health.RainApplied,recovered=health.Recovered,missingExposure=health.MissingExposureSamples,health=health.State.Current,hits=water.HitCount,plans=plans.Count,completed,waves,uniquePuddles=uniquePuddles.Count,maxPlayerError,maxVehicleError,maxTimingError,maxRenderedOverlapError,quietSamples,swipes,groundChecks,rebases=world.RebaseCount,maxPuddles,patterns,created=new{road=world.CreatedRoads,environment=world.CreatedEnvironment,puddle=world.CreatedPuddles,vehicle=traffic.PooledVehicleObjects,wave=water.PooledWaveObjects},events=plans.Values.Select(p=>new{p.Index,pattern=p.Pattern.ToString(),p.WaveAt,p.CrossingZ,p.StartZ,p.WaterEndAt,p.LeaseEndAt}).ToArray()};
}
finally{coins.Changed-=onGold;water.WaveEmitted-=onWave;session.Pause();}

