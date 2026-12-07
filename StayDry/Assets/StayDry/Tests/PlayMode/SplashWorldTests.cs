using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Input;
using StayDry.Umbrella;
using StayDry.Splash;
namespace StayDry.Tests
{
    public sealed class SplashWorldTests
    {
        private GameObject root;
        private RunSessionController session;
        private RunnerController runner;
        private RunHealthController health;
        private RunInputRouter input;
        private UmbrellaController umbrella;
        private PuddleController puddle;
        private SplashWorldController world;
        private static void Wire(object target,string field,object value)=>target.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(target,value);
        private T Create<T>(string name,Action<T> wire) where T:Component
        {
            var go=new GameObject(name);go.transform.SetParent(root.transform);go.SetActive(false);var c=go.AddComponent<T>();wire(c);go.SetActive(true);return c;
        }
        private void Setup()
        {
            root=new GameObject("S07Test");session=Create<RunSessionController>("Session",x=>{});
            runner=Create<RunnerController>("Player",x=>{var cc=x.GetComponent<CharacterController>();cc.height=1.9f;cc.radius=.22f;cc.center=new Vector3(0,.95f,0);});runner.SetSession(session);
            health=Create<RunHealthController>("Health",x=>Wire(x,"session",session));input=Create<RunInputRouter>("Input",x=>Wire(x,"session",session));
            umbrella=Create<UmbrellaController>("Umbrella",x=>{Wire(x,"session",session);Wire(x,"input",input);});
            puddle=Create<PuddleController>("Puddle",x=>Wire(x,"centerZ",0d));
            world=Create<SplashWorldController>("World",x=>{Wire(x,"session",session);Wire(x,"runner",runner);Wire(x,"health",health);Wire(x,"umbrella",umbrella);Wire(x,"puddles",new[]{puddle});});
            session.BeginRun();session.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);
        }
        private void Resolve(double seconds)
        {
            session.Session.Advance(seconds);var step=new RunStep(session.Session.RunId,session.Session.State,seconds,seconds,session.Session.ActiveSeconds);
            typeof(UmbrellaController).GetMethod("OnStep",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(umbrella,new object[]{step});
            typeof(SplashWorldController).GetMethod("OnAfterStep",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(world,new object[]{step});
        }
        private bool Emit(string id="car")=>world.SubmitVehicleSweep(session.Session.RunId,id,VehicleKind.Car,-1,10,-10,0,.1);
        [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator ActivePuddleAppliesOneHitAndBacktrackingCannotRepeat()
        {
            Setup();session.Session.Advance(.1);Assert.That(Emit(),Is.True);Resolve(.6);Assert.That(health.State.Current,Is.EqualTo(90).Within(.001));Assert.That(world.HitCount,Is.EqualTo(1));Assert.That(Emit(),Is.False);Resolve(.1);Assert.That(health.State.Current,Is.EqualTo(90).Within(.001));yield return null;
        }
        [UnityTest] public IEnumerator CorrectSideUsesUmbrellaAndWrongSideDoesNot()
        {
            Setup();input.State.Capture(InputChannel.Umbrella,7);input.State.AimPointer(7,-1);session.Session.Advance(.1);Emit();Resolve(.6);Assert.That(health.State.Current,Is.EqualTo(97).Within(.001));
            session.RestartRun();session.CompleteEntry();input.State.Capture(InputChannel.Umbrella,7);input.State.AimPointer(7,1);session.Session.Advance(.1);Emit();Resolve(.6);Assert.That(health.State.Current,Is.EqualTo(90).Within(.001));yield return null;
        }
        [UnityTest] public IEnumerator DryPauseStaleRunAndDisableCannotEmitOrApply()
        {
            Setup();session.Session.Advance(.1);puddle.WaterActive=false;Assert.That(Emit(),Is.False);puddle.WaterActive=true;
            Assert.That(world.SubmitVehicleSweep(Guid.NewGuid(),"stale",VehicleKind.Car,-1,10,-10,0,.1),Is.False);session.Pause();Assert.That(Emit(),Is.False);session.Resume();Assert.That(Emit(),Is.True);
            session.Pause();Resolve(.6);Assert.That(health.State.Current,Is.EqualTo(100));session.Resume();world.enabled=false;Assert.That(Emit("disabled"),Is.False);world.enabled=true;Resolve(.6);Assert.That(health.State.Current,Is.EqualTo(90).Within(.001));yield return null;
        }
        [UnityTest] public IEnumerator RestartClearsLiveWavesAndRunCountersIncludingMissedNewRun()
        {
            Setup();session.Session.Advance(.1);Emit();Assert.That(world.Waves.Count,Is.EqualTo(1));world.enabled=false;session.RestartRun();session.CompleteEntry();world.enabled=true;Assert.That(world.RunId,Is.EqualTo(session.Session.RunId));Assert.That(world.Waves.Count,Is.Zero);Assert.That(world.EmittedCount,Is.Zero);Assert.That(world.HitCount,Is.Zero);yield return null;
        }
        [UnityTest] public IEnumerator LethalContactPublishesPreLossProtectionAndCappedDebit()
        {
            Setup();health.ApplyDamage(98);input.State.Capture(InputChannel.Umbrella,7);input.State.AimPointer(7,-1);
            double mitigation=-1,debit=-1;bool contactVisibleOnLoss=false;
            world.ContactResolved+=(wave,hit,applied,multiplier)=>{mitigation=multiplier;debit=applied;};
            session.Session.StateChanged+=state=>{if(state==RunState.Lost)contactVisibleOnLoss=debit>0;};
            session.Session.Advance(.1);Emit();Resolve(.6);
            Assert.That(session.Session.State,Is.EqualTo(RunState.Lost));Assert.That(contactVisibleOnLoss,Is.True);
            Assert.That(debit,Is.EqualTo(2));Assert.That(mitigation,Is.EqualTo(.3).Within(.001));yield return null;
        }
        [UnityTest] public IEnumerator CosmeticTailDoesNotKeepContactWaveAliveAndReturnsToPool()
        {
            Setup();var prefab=new GameObject("WavePrefab");prefab.transform.SetParent(root.transform);prefab.SetActive(false);prefab.AddComponent<SplashWaveView>();Wire(world,"wavePrefab",prefab);session.Session.Advance(.1);Emit();Resolve(.8);Assert.That(world.Waves.Count,Is.Zero);Assert.That(world.ActiveVisualCount,Is.EqualTo(1));Resolve(.8);Assert.That(world.ActiveVisualCount,Is.Zero);Assert.That(world.PooledWaveObjects,Is.EqualTo(1));yield return null;
        }
    }
}
