using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using StayDry.Run;
using StayDry.Presentation;
using StayDry.Health;
using StayDry.Input;
using StayDry.Runner;
using StayDry.Splash;
using StayDry.Traffic;
using StayDry.Persistence;
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var f=UnityEngine.Object.FindAnyObjectByType<RunFeedbackController>();var h=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var r=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var input=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var water=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();var dir=UnityEngine.Object.FindAnyObjectByType<EncounterDirectorController>();var profile=UnityEngine.Object.FindAnyObjectByType<PlayerProfileController>();var so=new SerializedObject(f);ParticleSystem PS(string n)=>(ParticleSystem)so.FindProperty(n).objectReferenceValue;AudioSource A(string n)=>(AudioSource)so.FindProperty(n).objectReferenceValue;void Check(bool c,string msg){if(!c)throw new Exception(msg);}void Tick(double dt)=>typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(s,new object[]{dt});
dir.enabled=false;s.RestartRun();s.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);for(int i=0;i<8;i++)Tick(.05);int rain=PS("rain").particleCount;Check(rain>0,"Rain emitted");Check(!PS("rain").isPlaying,"Rain must not use engine frame simulation");Check(A("rainAudio").isPlaying,"Rain audio playing");double t=PS("rain").time,clock=f.RainSeconds;s.Pause();Tick(2);Check(Math.Abs(PS("rain").time-t)<.00001&&f.RainSeconds==clock&&!A("rainAudio").isPlaying,"Pause freeze");s.Resume();Check(A("rainAudio").isPlaying,"Audio resume");input.SetKeyboardInput(Vector2.zero,0);Tick(.01);input.SetKeyboardInput(Vector2.zero,-1);for(int i=0;i<10;i++)Tick(.05);Check(h.State.Current<100&&h.State.Current>99,"One raw per second rain");input.SetKeyboardInput(Vector2.zero,0);for(int i=0;i<160;i++)Tick(.05);Check(f.DryBursts>0,"Dry feedback");
profile.SetPreferences(false,.7f,true);Check(AudioListener.volume==0,"Mute must affect all through profile");profile.SetPreferences(true,.4f,true);Check(Math.Abs(AudioListener.volume-.4)<.00001,"Single profile gain");profile.SetPreferences(true,1,true);
// Real contact, from next normal generated motor, close lane and correct umbrella.
dir.enabled=true;s.RestartRun();s.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);int oldShield=f.ShieldBursts;for(int i=0;i<600&&water.HitCount==0;i++){var plan=dir.LastPlan;if(plan!=null){if(r.Motion.TargetLane==1)input.RequestLaneStep(TrafficRules.Side(plan.Pattern));double age=s.Session.ActiveSeconds-plan.WaveAt;input.SetKeyboardInput(Vector2.zero,age>-.15&&age<.6?TrafficRules.Side(plan.Pattern):0);}Tick(.025);}Check(water.HitCount==1&&Math.Abs(water.LastAppliedDamage-6)<.001,"Protected motor70percent expected6 plus rain");Check(f.ShieldBursts>oldShield&&PS("shield").particleCount>0,"Actual shield particles");s.Pause();return new{rainParticles=rain,manualRain=true,rainPauseFrozen=true,audioPauseResume=true,singleProfileMuteGain=true,rainRate=1,shieldParticles=PS("shield").particleCount,f.ShieldBursts,f.ImpactBursts,f.CoinBursts,f.DryBursts,f.CueCount,health=h.State.Current,hitCount=water.HitCount,sourceCount=f.GetComponentsInChildren<AudioSource>(true).Length,particleSystemCount=f.GetComponentsInChildren<ParticleSystem>(true).Length};
