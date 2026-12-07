using System;
using UnityEngine;
using UnityEngine.UI;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Umbrella;
using StayDry.Splash;
using StayDry.Economy;
namespace StayDry.Presentation
{
 /// <summary>Bounded cosmetic/audio adapter. No simulation or health writes.</summary>
 [DisallowMultipleComponent,DefaultExecutionOrder(500)]
 public sealed class RunFeedbackController:MonoBehaviour
 {
  [SerializeField]private RunSessionController session;
  [SerializeField]private RunnerController runner;
  [SerializeField]private RunHealthController health;
  [SerializeField]private UmbrellaController umbrella;
  [SerializeField]private SplashWorldController splash;
  [SerializeField]private RunCoinController coins;
  [SerializeField]private Transform umbrellaTarget;
  [SerializeField]private StayDry.Persistence.PlayerProfileController profile;
  [SerializeField]private ParticleSystem rain,impact,shield,drying,fanWind,coinSparkle;
  [SerializeField]private AudioSource rainAudio,fanAudio;
  [SerializeField]private AudioSource[] voices;
  // Rain,pass car,pass motor,pass minibus,splash,umbrella,coin,fan loop,fan complete,footstep,UI.
  [SerializeField]private AudioClip[] clips;
  [SerializeField]private Button[] clickButtons;
  private ParticleSystem[] systems;private Guid observedRun;private RunState effective;
  private long oldGold;private double oldHealth,nextDryAt,lastFoot,lastOrigin;private int oldSide;private double oldCooldown;
  private readonly ParticleSystem.Particle[] particleBuffer=new ParticleSystem.Particle[128];
  public double RainSeconds{get;private set;}public double FanSeconds{get;private set;}
  public int CueCount{get;private set;}public int SplashBursts{get;private set;}public int ImpactBursts{get;private set;}public int ShieldBursts{get;private set;}public int CoinBursts{get;private set;}public int DryBursts{get;private set;}
  private Vector3 PlayerPosition=>runner==null?transform.position:runner.transform.position;
  private void OnEnable()
  {
   if(session==null)return;systems=new[]{rain,impact,shield,drying,fanWind,coinSparkle};foreach(var ps in systems)if(ps!=null){var m=ps.main;m.playOnAwake=false;ps.Pause(true);}
   session.CompletedStep+=Step;session.Session.StateChanged+=Phase;session.Session.RunStarted+=NewRun;
   if(splash!=null){splash.WaveEmitted+=Wave;splash.ContactResolved+=Contact;}if(coins!=null)coins.Changed+=Gold;if(health!=null)health.Changed+=Health;
   if(clickButtons!=null)foreach(var b in clickButtons)if(b!=null)b.onClick.AddListener(Click);
   if(observedRun!=session.Session.RunId)NewRun(session.Session.RunId);oldGold=coins==null?0:coins.Wallet.Balance;oldHealth=health==null?0:health.State.Current;oldSide=umbrella==null?0:umbrella.State.EffectiveSide;oldCooldown=umbrella==null?0:umbrella.State.CooldownRemaining;lastOrigin=runner==null?0:runner.OriginDistance;effective=session.Session.EffectiveState;Phase(session.Session.State);
  }
  private void OnDisable()
  {
   if(session!=null){session.CompletedStep-=Step;session.Session.StateChanged-=Phase;session.Session.RunStarted-=NewRun;}if(splash!=null){splash.WaveEmitted-=Wave;splash.ContactResolved-=Contact;}if(coins!=null)coins.Changed-=Gold;if(health!=null)health.Changed-=Health;
   if(clickButtons!=null)foreach(var b in clickButtons)if(b!=null)b.onClick.RemoveListener(Click);Clear();
  }
  private void Clear(){if(systems!=null)foreach(var ps in systems)if(ps!=null)ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);if(rainAudio!=null)rainAudio.Stop();if(fanAudio!=null)fanAudio.Stop();if(voices!=null)foreach(var v in voices)if(v!=null)v.Stop();}
  private void NewRun(Guid id){observedRun=id;Clear();RainSeconds=FanSeconds=0;oldGold=0;oldHealth=health==null?0:health.State.Current;nextDryAt=lastFoot=0;oldSide=0;oldCooldown=0;lastOrigin=runner==null?0:runner.OriginDistance;}
  private void Phase(RunState state)
  {
   var now=session.Session.EffectiveState;
   if(state==RunState.Ready){Clear();effective=RunState.Ready;return;}
   if(state==RunState.Paused){if(rainAudio!=null)rainAudio.Pause();if(fanAudio!=null)fanAudio.Pause();if(voices!=null)foreach(var v in voices)if(v!=null)v.Pause();return;}
   if(voices!=null)foreach(var v in voices)if(v!=null)v.UnPause();
   if(now==RunState.Fan&&effective!=RunState.Fan){foreach(var ps in systems)if(ps!=null)ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);FanSeconds=0;if(voices!=null)foreach(var v in voices)if(v!=null)v.Stop();}
   if(now!=RunState.Fan&&effective==RunState.Fan&&fanWind!=null)fanWind.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
   if(now==RunState.Running&&effective==RunState.Fan){Burst(drying,18,PlayerPosition+Vector3.up,Color.cyan);Cue(8,.65f,0);}
   else if(now==RunState.Running&&effective==RunState.Entering)Cue(5,.45f,0);
   Loop(rainAudio,now==RunState.Running);Loop(fanAudio,now==RunState.Fan);effective=now;
  }
  private static void Loop(AudioSource source,bool active){if(source==null||source.clip==null)return;if(!active){source.Stop();return;}source.UnPause();if(!source.isPlaying)source.Play();}
  private void Click()=>Cue(10,.45f,0);
  private void Cue(int index,float volume,float pan)
  {
   if(session==null||session.Session.State==RunState.Paused||clips==null||index>=clips.Length||clips[index]==null||voices==null||voices.Length==0)return;
   AudioSource source=null;foreach(var v in voices)if(v!=null&&!v.isPlaying){source=v;break;}if(source==null)return;
   source.clip=clips[index];source.volume=volume;source.panStereo=Mathf.Clamp(pan,-.65f,.65f);source.pitch=index==6?1+(CueCount%3-1)*.04f:1;source.Play();CueCount++;
  }
  private void Burst(ParticleSystem ps,int count,Vector3 position,Color color){if(ps==null)return;ps.transform.position=position;var emit=new ParticleSystem.EmitParams{startColor=color};ps.Emit(emit,count);ps.Pause(true);}
  private void Wave(SplashWave wave){if(observedRun!=session.Session.RunId||session.Session.State!=RunState.Running)return;SplashBursts++;Cue(wave.Kind==VehicleKind.Car?1:wave.Kind==VehicleKind.Motorcycle?2:3,.5f,wave.SourceSide*.6f);Cue(4,.45f,wave.SourceSide*.6f);}
  private void Contact(SplashWave wave,WaveHit hit,double applied,double multiplier)
  {
   if(observedRun!=session.Session.RunId)return;
   #if UNITY_ANDROID || UNITY_IOS
   if(Application.isMobilePlatform&&profile!=null&&profile.Store!=null&&profile.Store.Current.haptics)Handheld.Vibrate();
   #endif
   bool protectedHit=multiplier<1-.001||(applied==0&&health!=null&&health.ProtectionRemaining>0);var pos=protectedHit&&umbrellaTarget!=null?umbrellaTarget.position:PlayerPosition+Vector3.up;
   if(protectedHit){ShieldBursts++;Burst(shield,14,pos,new Color(.38f,1,.95f,.9f));}else{ImpactBursts++;Burst(impact,18,pos,new Color(.18f,.8f,1,.85f));}Cue(4,protectedHit?.22f:.75f,wave.SourceSide*.3f);
  }
  private void Gold(){if(coins==null||session.Session.State!=RunState.Running||coins.Wallet.RunId!=observedRun)return;long gold=coins.Wallet.Balance;if(gold>oldGold){CoinBursts++;Burst(coinSparkle,8,PlayerPosition+Vector3.up*.6f,new Color(1,.76f,.15f,1));Cue(6,.45f,0);}oldGold=gold;}
  private void Health(){if(health==null)return;double h=health.State.Current;if(session.Session.State==RunState.Running&&h>oldHealth+.000001&&session.Session.ActiveSeconds>=nextDryAt){nextDryAt=session.Session.ActiveSeconds+1;DryBursts++;Burst(drying,4,PlayerPosition+Vector3.up,new Color(.45f,1,.8f,.65f));}oldHealth=h;}
  private void Step(RunStep step)
  {
   if(observedRun!=step.RunId)return;bool running=session.Session.State==RunState.Running&&step.State==RunState.Running;bool fan=session.Session.State==RunState.Fan&&step.State==RunState.Fan;double dt=running?step.ActiveDeltaSeconds:fan?step.PhaseDeltaSeconds:0;if(dt<=0)return;
   double origin=runner==null?0:runner.OriginDistance;float shift=(float)(lastOrigin-origin);lastOrigin=origin;if(shift!=0)foreach(var ps in systems)if(ps!=null){int n=ps.GetParticles(particleBuffer);for(int i=0;i<n;i++){var p=particleBuffer[i];p.position+=Vector3.forward*shift;particleBuffer[i]=p;}ps.SetParticles(particleBuffer,n);}
   if(running){RainSeconds+=dt;if(rain!=null){rain.transform.position=PlayerPosition+new Vector3(0,7,7);Simulate(rain,dt);}if(umbrella!=null){int side=umbrella.State.EffectiveSide;double cd=umbrella.State.CooldownRemaining;if(side!=oldSide||cd>oldCooldown+.05){Cue(5,.22f,side*.3f);if(side==0)Burst(shield,5,umbrellaTarget==null?PlayerPosition+Vector3.up*1.5f:umbrellaTarget.position,new Color(.5f,1,1,.55f));}oldSide=side;oldCooldown=cd;}if(runner!=null){double cadence=runner.Motion.UsesSpeedRamp?Math.Max(.18,.28-.09*Math.Max(0,Math.Min(1,(runner.Motion.ForwardSpeed-RunSpeedProfiles.Player.Start)/Math.Max(.01,RunSpeedProfiles.Player.Maximum-RunSpeedProfiles.Player.Start)))):1.15/Math.Max(1,runner.Motion.ForwardSpeed);if(RainSeconds-lastFoot>=cadence){lastFoot=RainSeconds;Cue(9,.11f,0);}}}
   if(fan){double before=FanSeconds;FanSeconds+=dt;if(fanWind!=null){var head=FanRig.HeadFor(PlayerPosition);fanWind.transform.SetPositionAndRotation(head,Quaternion.LookRotation(PlayerPosition+Vector3.up*.7f-head));Simulate(fanWind,dt);}int k=(int)(FanSeconds/.12),emitted=k-(int)(before/.12);for(int i=0;i<emitted&&i<4;i++)BlowDrop(k-i);}
   foreach(var ps in systems)if(ps!=null&&ps!=rain&&ps!=fanWind)Simulate(ps,dt);
  }
  /// <summary>2026-11-26b: water blown off the runner, away from the fan in front (cosmetic, deterministic per index).</summary>
  private void BlowDrop(int k){if(drying==null)return;var p=PlayerPosition;var emit=new ParticleSystem.EmitParams{position=p+new Vector3(Mathf.Sin(k*2.3f)*.28f,.65f+Mathf.Repeat(k*.37f,1)*.95f,-.12f),velocity=new Vector3(Mathf.Sin(k*1.7f)*.55f,.45f+Mathf.Repeat(k*.61f,1)*.5f,-2.6f),startColor=new Color(.62f,.85f,1,.8f),applyShapeToPosition=false};drying.Emit(emit,1);drying.Pause(true);}
  private static void Simulate(ParticleSystem ps,double dt){if(ps.main.loop&&ps.isStopped){ps.Play(false);ps.Pause(false);}ps.Simulate((float)dt,false,false,false);ps.Pause(false);}
 }
}
