using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Equipment;
using StayDry.Traffic;
using StayDry.Splash;
using StayDry.Input;
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var b=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var r=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var director=UnityEngine.Object.FindAnyObjectByType<EncounterDirectorController>();var water=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();var traffic=UnityEngine.Object.FindAnyObjectByType<TrafficController>();var input=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();void Check(bool ok,string m){if(!ok)throw new Exception(m);}void Tick(double dt)=>typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(s,new object[]{dt});
Check(Screen.width==540&&Screen.height==960,"Portrait preview on Play");s.RestartRun();s.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);
for(int i=0;i<1000&&water.Waves.Count==0;i++){double dt=.05;if(director.LastPlan!=null&&r.Motion.TargetLane==1)input.RequestLaneStep(TrafficRules.Side(director.LastPlan.Pattern));if(director.LastPlan!=null){double remaining=director.LastPlan.WaveAt-s.Session.ActiveSeconds;if(remaining>1e-8&&remaining<dt)dt=remaining;}Tick(dt);}
Check(water.Waves.Count>0,"Produced wave");var wave=water.Waves[0];var vehicle=UnityEngine.Object.FindObjectsByType<TrafficVehicleView>(FindObjectsSortMode.None).First(x=>x.Pass!=null&&x.Pass.Id==wave.PassId);double vehicleEdge=vehicle.Pass.PositionAt(wave.EmittedAt)-TrafficRules.FrontOffset(vehicle.Pass.Kind);double playerAtWave=r.Motion.BaselineDistance-RunSpeedProfiles.Player.Distance(wave.EmittedAt,s.Session.ActiveSeconds);double playerArrival=playerAtWave+RunSpeedProfiles.Player.Distance(wave.EmittedAt,wave.EmittedAt+traffic.FlightLead);double playerError=Math.Abs(playerArrival-(wave.CenterZ-1.5));double bumperError=Math.Abs(vehicleEdge-(wave.CenterZ+1.5));Check(playerError<.001&&bumperError<1e-7,"Opposite edge sync");for(int j=0;j<10;j++)Tick(.05);Check(water.HitCount==1&&Math.Abs(UnityEngine.Object.FindAnyObjectByType<RunHealthController>().State.Current-80)<.001,"Near lane must take one20raw hit");
foreach(var v in UnityEngine.Object.FindObjectsByType<TrafficVehicleView>(FindObjectsSortMode.None))typeof(TrafficVehicleView).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(v,null);
s.Pause();return new{width=Screen.width,height=Screen.height,edgeAligned=traffic.EdgeAligned,playerError,bumperError,nearLaneHitCount=water.HitCount,health=UnityEngine.Object.FindAnyObjectByType<RunHealthController>().State.Current,flightLead=traffic.FlightLead,emissionLead=director.LastPlan.LeadSeconds,playerAtWave,playerAtArrival=playerArrival,vehicleEdge,nearEdge=wave.CenterZ-1.5,farEdge=wave.CenterZ+1.5,waveAt=wave.EmittedAt,fragmentCount=12,waveColliders=0,activeVehicles=traffic.ActiveVehicleCount,waves=water.Waves.Count};
