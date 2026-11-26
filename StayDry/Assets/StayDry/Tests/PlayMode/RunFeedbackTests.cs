using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Run;
namespace StayDry.Tests
{
 public class RunFeedbackTests
 {
  GameObject root;RunSessionController session;Component feedback;ParticleSystem rain,wind;AudioSource rainAudio;
  static void Wire(object o,string f,object v)=>o.GetType().GetField(f,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,v);
  void Setup(){root=new GameObject("FeedbackTest");root.SetActive(false);session=root.AddComponent<RunSessionController>();var type=typeof(RunSessionController).Assembly.GetType("StayDry.Presentation.RunFeedbackController");Assert.That(type,Is.Not.Null,"S20 feedback bridge must be present");feedback=root.AddComponent(type);var go=new GameObject("Rain");go.transform.SetParent(root.transform);rain=go.AddComponent<ParticleSystem>();var main=rain.main;main.playOnAwake=false;Wire(feedback,"session",session);Wire(feedback,"rain",rain);var wg=new GameObject("Wind");wg.transform.SetParent(root.transform);wind=wg.AddComponent<ParticleSystem>();var wm=wind.main;wm.playOnAwake=false;wm.startLifetime=5;Wire(feedback,"fanWind",wind);rainAudio=go.AddComponent<AudioSource>();rainAudio.clip=AudioClip.Create("TestRain",44100,1,44100,false);rainAudio.loop=true;rainAudio.playOnAwake=false;Wire(feedback,"rainAudio",rainAudio);root.SetActive(true);session.RestartRun();session.CompleteEntry();}
  double Number(string name)=>Convert.ToDouble(feedback.GetType().GetProperty(name).GetValue(feedback));
  void Tick(double dt)=>typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{dt});
  [TearDown]public void Clean(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
  [UnityTest]public IEnumerator RainUsesSharedClockAndFreezesOnPause(){Setup();Tick(.2);double before=Number("RainSeconds");Assert.That(before,Is.EqualTo(.2).Within(.001));session.Pause();Tick(2);Assert.That(Number("RainSeconds"),Is.EqualTo(before));Assert.That(rain.isPlaying,Is.False,"Manual particles may not advance on engine time");yield return null;}
  [UnityTest]public IEnumerator RainLoopPausesAndResumesWithoutDuplicateSource(){Setup();Tick(.1);Assert.That(rainAudio.isPlaying,Is.True);session.Pause();Assert.That(rainAudio.isPlaying,Is.False);session.Resume();Assert.That(rainAudio.isPlaying,Is.True);Assert.That(root.GetComponentsInChildren<AudioSource>().Length,Is.EqualTo(1));yield return null;}
  [UnityTest]public IEnumerator RestartResetsRainWithoutCatchupFromPreviousRun(){Setup();Tick(.4);session.RestartRun();Assert.That(Number("RainSeconds"),Is.Zero);session.CompleteEntry();Tick(.05);Assert.That(Number("RainSeconds"),Is.EqualTo(.05).Within(.001));yield return null;}
  [UnityTest]public IEnumerator FanPresentationUsesPhaseTimeAndStopsOnDisable(){Setup();session.Lose();session.BeginFan();Tick(.5);Assert.That(Number("FanSeconds"),Is.EqualTo(.5).Within(.001));session.Pause();Tick(3);Assert.That(Number("FanSeconds"),Is.EqualTo(.5).Within(.001));((Behaviour)feedback).enabled=false;Assert.That(rainAudio.isPlaying,Is.False);yield return null;}
  [UnityTest]public IEnumerator ManualRainActuallyEmitsWithoutEngineTime(){Setup();Tick(.3);Assert.That(rain.particleCount,Is.GreaterThan(0),"Manual simulation must begin emission as well as advance time");yield return null;}
  [UnityTest]public IEnumerator LethalCappedDebitIsAnUnprotectedImpact(){Setup();var wave=new StayDry.Splash.SplashWave("lethal",StayDry.Splash.VehicleKind.Motorcycle,-1,0,1.5,0,8);var hit=new StayDry.Splash.WaveHit(0,-1.1,0,20);feedback.GetType().GetMethod("Contact",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(feedback,new object[]{wave,hit,5d,1d});Assert.That(Number("ImpactBursts"),Is.EqualTo(1),"H5 loses5 of raw20, it was not a shield block");Assert.That(Number("ShieldBursts"),Is.Zero);yield return null;}
  [UnityTest]public IEnumerator FanCompletionDoesNotLeaveFrozenWind(){Setup();session.Lose();session.BeginFan();wind.Emit(4);wind.Pause();Assert.That(wind.particleCount,Is.GreaterThan(0));session.CompleteFan();Assert.That(wind.particleCount,Is.Zero,"Recovery cannot strand paused fan particles");yield return null;}
 }
}
