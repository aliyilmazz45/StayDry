using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Run;
using StayDry.Equipment;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Splash;
namespace StayDry.Tests
{
    public sealed class EntryRuntimeTests
    {
        private GameObject root;private RunSessionController session;private RunBoostController boosts;private RunEntryController entry;private RunnerController runner;private RunHealthController health;private Transform visual;
        private static void Wire(object o,string f,object v)=>o.GetType().GetField(f,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,v);
        private T Create<T>(Action<T> setup) where T:Component{var go=new GameObject(typeof(T).Name);go.transform.SetParent(root.transform);go.SetActive(false);var c=go.AddComponent<T>();setup(c);go.SetActive(true);return c;}
        private Transform Child(string name){var g=new GameObject(name);g.transform.SetParent(root.transform);return g.transform;}
        private void Setup(bool porch=false,Component[] visualOwners=null){root=new GameObject("S15Test");session=Create<RunSessionController>(x=>{});session.enabled=false;runner=Create<RunnerController>(x=>{});runner.SetSession(session);health=Create<RunHealthController>(x=>Wire(x,"session",session));boosts=Create<RunBoostController>(x=>Wire(x,"session",session));visual=Child("Visual");entry=Create<RunEntryController>(x=>{Wire(x,"session",session);Wire(x,"boosts",boosts);Wire(x,"runner",runner);Wire(x,"visualRoot",visual);Wire(x,"umbrellaPivot",Child("Pivot"));Wire(x,"openCanopyRoot",Child("Open"));Wire(x,"doorHinge",Child("Door"));Wire(x,"closedUmbrella",Child("Closed").gameObject);Wire(x,"stage",Child("Stage").gameObject);Wire(x,"stageInReady",porch);Wire(x,"runVisualOwners",visualOwners);});}
        private void Tick(double dt)=>typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{dt});
        private void Start(){boosts.Toggle(BoostKind.Raincoat);Assert.That(boosts.StartSelected(),Is.True);}
        [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator EntryHasNoGameplayAndDebitsOnlyAtActiveBoundary(){Setup();Start();Assert.That(session.Session.State,Is.EqualTo(RunState.Entering));Tick(.9);Assert.That(runner.Motion.Distance,Is.Zero);Assert.That(health.ApplyDamage(30),Is.Zero);Assert.That(session.Session.ActiveSeconds,Is.Zero);Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(3));Assert.That(visual.localPosition.z,Is.LessThan(0));Tick(.9);Assert.That(session.Session.State,Is.EqualTo(RunState.Running));Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(2));Assert.That(session.Session.ActiveSeconds,Is.Zero);Assert.That(visual.localPosition,Is.EqualTo(Vector3.zero));yield return null;}
        [UnityTest] public IEnumerator CancelBeforeBoundaryReturnsToPreparationWithoutCharge(){Setup();Start();Tick(.7);Assert.That(entry.Cancel(),Is.True);Tick(10);Assert.That(session.Session.State,Is.EqualTo(RunState.Ready));Assert.That(boosts.IsOpen,Is.True);Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(3));Assert.That(entry.Skip(),Is.False);Assert.That(visual.localPosition,Is.EqualTo(Vector3.zero));yield return null;}
        [UnityTest] public IEnumerator SkipAndRepeatedCompleteSpendOnce(){Setup();Start();Assert.That(entry.Skip(),Is.True);var id=session.Session.RunId;entry.Skip();session.CompleteEntry();Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(2));Assert.That(session.Session.RunId,Is.EqualTo(id));session.Lose();session.BeginFan();Tick(5);Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(2));yield return null;}
        [UnityTest] public IEnumerator PausePreservesEntryPoseAndDoesNotCharge(){Setup();Start();Tick(.7);var p=visual.localPosition;entry.TogglePause();Assert.That(session.Session.State,Is.EqualTo(RunState.Paused));Tick(20);Assert.That(session.Session.ActiveSeconds,Is.Zero);Assert.That(visual.localPosition,Is.EqualTo(p));Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(3));Assert.That(entry.Skip(),Is.False);entry.TogglePause();Tick(1.1);Assert.That(session.Session.State,Is.EqualTo(RunState.Running));yield return null;}
        [UnityTest] public IEnumerator StockChangedDuringEntryRejectsWholeStart(){Setup();boosts.Toggle(BoostKind.Hat);Start();boosts.Inventory.SetCount(BoostKind.Hat,0);Tick(2);Assert.That(session.Session.State,Is.EqualTo(RunState.Ready));Assert.That(boosts.IsOpen,Is.True);Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(3));Assert.That(boosts.Inventory.Count(BoostKind.Hat),Is.Zero);yield return null;}
        [UnityTest] public IEnumerator DisableAndSameRunReenableDoNotSpendOrReplayIntro(){Setup();Start();Tick(.7);entry.enabled=false;Tick(20);Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(3));entry.enabled=true;session.Resume();Tick(1.1);Assert.That(session.Session.State,Is.EqualTo(RunState.Running));Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(2));yield return null;}
        [UnityTest] public IEnumerator StockNotificationCannotCancelBeforeActivation(){Setup();Start();boosts.Inventory.Changed+=()=>entry.Cancel();entry.Skip();Assert.That(session.Session.State,Is.EqualTo(RunState.Running));Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(2));yield return null;}
        [UnityTest] public IEnumerator DestroyedPlayerVisualIsSafeWhenEntryOwnerDisables(){Setup();Start();Tick(.7);UnityEngine.Object.DestroyImmediate(visual.gameObject);entry.enabled=false;LogAssert.NoUnexpectedReceived();yield return null;}
        [UnityTest] public IEnumerator PausedPorchHidesRunRenderersAndCancelRestoresThem()
        {
            var owners=new Component[1];
            Setup(true,owners);
            var wave=Child("Wave").gameObject.AddComponent<MeshRenderer>();
            var alreadyHidden=Child("HiddenEffect").gameObject.AddComponent<MeshRenderer>();
            alreadyHidden.transform.SetParent(wave.transform);
            alreadyHidden.forceRenderingOff=true;
            var splash=Create<SplashWorldController>(x=>{});
            Wire(entry,"splash",splash);
            wave.transform.SetParent(splash.transform);
            var puddle=Child("Puddle").gameObject.AddComponent<PuddleController>();
            puddle.Configure("preview-puddle",-1,24,splash);
            splash.RegisterPuddle(puddle);
            var puddleRenderer=puddle.gameObject.AddComponent<MeshRenderer>();
            var particles=Child("PausedSpray").gameObject.AddComponent<ParticleSystem>();
            particles.transform.SetParent(wave.transform);
            particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            particles.Emit(5);
            particles.Pause();
            var particleRenderer=particles.GetComponent<ParticleSystemRenderer>();
            int particleCount=particles.particleCount;
            owners[0]=wave;
            Start();
            Tick(1.8);
            Tick(1);
            session.Pause();
            var runId=session.Session.RunId;
            var activeSeconds=session.Session.ActiveSeconds;
            boosts.OpenPreparation();
            Assert.That(wave.forceRenderingOff,Is.True);
            Assert.That(puddleRenderer.forceRenderingOff,Is.True);
            Assert.That(particleRenderer.forceRenderingOff,Is.True);
            Assert.That(wave.enabled&&wave.gameObject.activeInHierarchy,Is.True);
            Assert.That(visual.localPosition.z,Is.LessThan(0));
            Tick(2);
            Assert.That(boosts.CancelPreparation(),Is.True);
            Assert.That(wave.forceRenderingOff,Is.False);
            Assert.That(puddleRenderer.forceRenderingOff,Is.False);
            Assert.That(particleRenderer.forceRenderingOff,Is.False);
            Assert.That(particles.particleCount,Is.EqualTo(particleCount));
            Assert.That(splash.RegisteredPuddleCount,Is.EqualTo(1));
            Assert.That(alreadyHidden.forceRenderingOff,Is.True);
            Assert.That(session.Session.State,Is.EqualTo(RunState.Paused));
            Assert.That(session.Session.RunId,Is.EqualTo(runId));
            Assert.That(session.Session.ActiveSeconds,Is.EqualTo(activeSeconds));
            Assert.That(visual.localPosition,Is.EqualTo(Vector3.zero));
            yield return null;
        }
    }
}
