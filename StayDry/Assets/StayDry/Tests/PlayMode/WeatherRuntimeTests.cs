using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Input;
using StayDry.Umbrella;
using StayDry.Health;
using StayDry.Splash;
namespace StayDry.Tests
{
    public sealed class WeatherRuntimeTests
    {
        private GameObject root;
        private RunSessionController session;
        private RunInputRouter input;
        private RunHealthController health;
        private UmbrellaController umbrella;
        private SplashWorldController splash;
        private static void Wire(object o,string field,object value)=>o.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,value);
        private T Create<T>(string name,Action<T> configure) where T:Component
        {
            var go=new GameObject(name);go.transform.SetParent(root.transform);go.SetActive(false);var c=go.AddComponent<T>();configure(c);go.SetActive(true);return c;
        }
        private void Setup()
        {
            root=new GameObject("S12Test");session=Create<RunSessionController>("Clock",x=>{});session.enabled=false;
            var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.SetParent(root.transform);floor.transform.position=new Vector3(0,-.2f,100);floor.transform.localScale=new Vector3(20,.4f,400);
            var runner=Create<RunnerController>("Runner",x=>{var c=x.GetComponent<CharacterController>();c.radius=.22f;c.height=1.9f;c.center=new Vector3(0,.95f,0);});runner.SetSession(session);
            input=Create<RunInputRouter>("Input",x=>{Wire(x,"session",session);Wire(x,"runner",runner);});umbrella=Create<UmbrellaController>("Umbrella",x=>{Wire(x,"session",session);Wire(x,"input",input);});
            health=Create<RunHealthController>("Health",x=>{Wire(x,"session",session);Wire(x,"weatherEnabled",true);Wire(x,"umbrella",umbrella);});
            splash=Create<SplashWorldController>("Splash",x=>{Wire(x,"session",session);Wire(x,"runner",runner);Wire(x,"health",health);Wire(x,"umbrella",umbrella);Wire(x,"puddles",Array.Empty<PuddleController>());});session.BeginRun();session.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);
        }
        private void Tick(double seconds)=>typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{seconds});
        [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator HalfSecondRainThenSixCleanSecondsAndOneRawRecovery()
        {
            Setup();health.ApplyDamage(10);input.SetKeyboardInput(Vector2.zero,1);Tick(.5);Assert.That(health.State.Current,Is.EqualTo(89.5).Within(1e-8));Assert.That(health.RainApplied,Is.EqualTo(.5));input.SetKeyboardInput(Vector2.zero,0);Tick(6);Assert.That(health.State.Current,Is.EqualTo(90.5).Within(1e-8));Tick(1);Assert.That(health.State.Current,Is.EqualTo(90.5).Within(1e-8));yield return null;
        }
        [UnityTest] public IEnumerator ForcedFiveSecondReturnSplitsLargeFrameExposureExactly()
        {
            Setup();input.SetKeyboardInput(Vector2.zero,1);Tick(10);Assert.That(umbrella.State.EffectiveSide,Is.Zero);Assert.That(health.State.Current,Is.EqualTo(95).Within(1e-8));Assert.That(health.RainApplied,Is.EqualTo(5));Tick(2);Assert.That(health.State.Current,Is.EqualTo(96).Within(1e-8));yield return null;
        }
        [UnityTest] public IEnumerator LethalRainStopsRunAndLaterWeatherCannotReviveIt()
        {
            Setup();health.ApplyDamage(99);input.SetKeyboardInput(Vector2.zero,1);Tick(20);Assert.That(health.State.Current,Is.Zero);Assert.That(session.Session.State,Is.EqualTo(RunState.Lost));double time=session.Session.ActiveSeconds;Tick(100);Assert.That(session.Session.ActiveSeconds,Is.EqualTo(time));Assert.That(health.State.Current,Is.Zero);yield return null;
        }
        [UnityTest] public IEnumerator PauseDisableAndMissedNewRunDoNotGrantCatchup()
        {
            Setup();health.ApplyDamage(20);session.Pause();Tick(20);Assert.That(health.State.Current,Is.EqualTo(80));session.Resume();health.enabled=false;Tick(20);health.enabled=true;Assert.That(health.State.Current,Is.EqualTo(80));Tick(6);Assert.That(health.State.Current,Is.EqualTo(81));Tick(1);Assert.That(health.State.Current,Is.EqualTo(81));
            health.enabled=false;session.RestartRun();health.enabled=true;Assert.That(health.State.Current,Is.EqualTo(100));Assert.That(health.RainApplied,Is.Zero);Assert.That(health.Recovered,Is.Zero);yield return null;
        }
        [UnityTest] public IEnumerator TwoReversedWavesResolveInTimeOrderAndBothApply()
        {
            Setup();var waves=(List<SplashWave>)typeof(SplashWorldController).GetField("waves",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(splash);waves.Add(new SplashWave("later",VehicleKind.Car,-1,1.5,1.5,.5,8));waves.Add(new SplashWave("earlier",VehicleKind.Car,-1,1.5,1.5,.1,8));Tick(1);Assert.That(health.State.Current,Is.EqualTo(80).Within(1e-7));Assert.That(splash.HitCount,Is.EqualTo(2));Assert.That(health.LastWetAt,Is.EqualTo(.67875).Within(.00001));yield return null;
        }
        [UnityTest] public IEnumerator DamageAtIntermediateTimeSplitsDryingAndRestartsDelay()
        {
            Setup();health.ApplyDamage(20);Tick(7);Assert.That(health.State.Current,Is.EqualTo(81).Within(1e-8));health.ApplyDamage(10);Tick(6);Assert.That(health.State.Current,Is.EqualTo(72).Within(1e-8));Tick(1);Assert.That(health.State.Current,Is.EqualTo(72).Within(1e-8));yield return null;
        }
        [UnityTest] public IEnumerator ReenabledHealthFinishesBeforeCompletedStepProducer()
        {
            Setup();health.enabled=false;RunState observed=RunState.Running;
            session.CompletedStep+=step=>observed=session.Session.State;
            health.enabled=true;health.ApplyDamage(99);input.SetKeyboardInput(Vector2.zero,1);Tick(1);
            Assert.That(observed,Is.EqualTo(RunState.Lost));yield return null;
        }
    }
}
