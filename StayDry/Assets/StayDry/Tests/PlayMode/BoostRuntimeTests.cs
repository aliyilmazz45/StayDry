using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Equipment;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Input;
using StayDry.Umbrella;
using StayDry.Health;
namespace StayDry.Tests
{
    public sealed class BoostRuntimeTests
    {
        private GameObject root;private RunSessionController session;private RunBoostController boosts;private RunHealthController health;private UmbrellaController umbrella;private RunInputRouter input;
        private static void Wire(object o,string f,object v)=>o.GetType().GetField(f,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,v);
        private T Create<T>(Action<T> configure) where T:Component{var go=new GameObject(typeof(T).Name);go.transform.SetParent(root.transform);go.SetActive(false);var c=go.AddComponent<T>();configure(c);go.SetActive(true);return c;}
        private void Setup(){root=new GameObject("BoostTest");session=Create<RunSessionController>(x=>{});session.enabled=false;var runner=Create<RunnerController>(x=>{});runner.SetSession(session);input=Create<RunInputRouter>(x=>{Wire(x,"session",session);Wire(x,"runner",runner);});umbrella=Create<UmbrellaController>(x=>{Wire(x,"session",session);Wire(x,"input",input);});health=Create<RunHealthController>(x=>Wire(x,"session",session));boosts=Create<RunBoostController>(x=>Wire(x,"session",session));}
        private void Tick(double delta)=>typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{delta});
        private void All(){for(int i=0;i<3;i++)Assert.That(boosts.Toggle((BoostKind)i),Is.True);}
        [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator SelectionWaitsWithoutClockOrStockAndStartsAtTwoHundred(){Setup();boosts.OpenPreparation();All();Tick(30);Assert.That(session.Session.ActiveSeconds,Is.Zero);Assert.That(boosts.StartSelected(),Is.True);Assert.That(health.State.Capacity,Is.EqualTo(200));Assert.That(health.State.Current,Is.EqualTo(200));Assert.That(umbrella.State.SideProtection,Is.EqualTo(.7).Within(1e-8));for(int i=0;i<5;i++)Assert.That(boosts.Inventory.Count((BoostKind)i),Is.EqualTo(3));Assert.That(boosts.Selection.Mask,Is.Zero);Assert.That(boosts.IsOpen,Is.False);Assert.That(session.Session.State,Is.EqualTo(RunState.Entering));session.CompleteEntry();for(int i=0;i<5;i++)Assert.That(boosts.Inventory.Count((BoostKind)i),Is.EqualTo(i<3?2:3));yield return null;}
        [UnityTest] public IEnumerator ZeroStockAndDoubleStartCannotCreateAnotherRun(){Setup();boosts.OpenPreparation();boosts.Inventory.SetCount(BoostKind.Hat,0);Assert.That(boosts.Toggle(BoostKind.Hat),Is.False);Assert.That(boosts.StartSelected(),Is.True);var id=session.Session.RunId;Assert.That(boosts.StartSelected(),Is.False);Assert.That(session.Session.RunId,Is.EqualTo(id));Assert.That(health.State.Capacity,Is.EqualTo(100));yield return null;}
        [UnityTest] public IEnumerator HealthReenableDoesNotRefillBonusAndNextRunHasNoAutomaticSelection(){Setup();boosts.OpenPreparation();All();boosts.StartSelected();session.CompleteEntry();health.ApplyDamage(20);health.enabled=false;health.enabled=true;Assert.That(health.State.Current,Is.EqualTo(180));boosts.OpenPreparation();Assert.That(boosts.Selection.Mask,Is.Zero);boosts.StartSelected();Assert.That(health.State.Capacity,Is.EqualTo(100));Assert.That(umbrella.State.SideProtection,Is.EqualTo(.7).Within(1e-6));yield return null;}
        [UnityTest] public IEnumerator UmbrellaBoostsAreNotOfferedAndUmbrellaKeepsBaseRules(){Setup();boosts.OpenPreparation();Assert.That(boosts.Toggle(BoostKind.UmbrellaProtection),Is.False);Assert.That(boosts.Toggle(BoostKind.UmbrellaCooldown),Is.False);All();boosts.StartSelected();session.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);Tick(.01);input.SetKeyboardInput(Vector2.zero,1);Tick(5);Assert.That(umbrella.State.Phase,Is.EqualTo(UmbrellaPhase.Cooldown));Assert.That(umbrella.State.CooldownRemaining,Is.EqualTo(4.5).Within(1e-8));Assert.That(umbrella.State.SideProtection,Is.EqualTo(.7).Within(1e-8));Assert.That(umbrella.State.SplashMultiplier(1),Is.EqualTo(1));yield return null;}
        [UnityTest] public IEnumerator CancelReturnsToSamePausedRunWithoutApplyingOrSpending(){Setup();session.BeginRun();session.CompleteEntry();health.ApplyDamage(20);var id=session.Session.RunId;boosts.OpenPreparation();Assert.That(session.Session.State,Is.EqualTo(RunState.Paused));boosts.Toggle(BoostKind.Raincoat);Tick(20);Assert.That(boosts.CancelPreparation(),Is.True);Assert.That(session.Session.RunId,Is.EqualTo(id));Assert.That(session.Session.State,Is.EqualTo(RunState.Running));Assert.That(health.State.Current,Is.EqualTo(80));Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(3));yield return null;}
        [UnityTest] public IEnumerator StaleStockBlocksStartUntilDeselected(){Setup();boosts.OpenPreparation();boosts.Toggle(BoostKind.Raincoat);boosts.Inventory.SetCount(BoostKind.Raincoat,0);Assert.That(boosts.StartSelected(),Is.False);Assert.That(session.Session.RunId,Is.EqualTo(Guid.Empty));Assert.That(boosts.Toggle(BoostKind.Raincoat),Is.True);Assert.That(boosts.StartSelected(),Is.True);Assert.That(health.State.Capacity,Is.EqualTo(100));yield return null;}
        [UnityTest] public IEnumerator PauseShortcutCannotResumeWorldBehindPreparation(){Setup();boosts.StartSelected();session.CompleteEntry();boosts.OpenPreparation();var keyboard=Create<RunnerKeyboardInput>(x=>{Wire(x,"session",session);Wire(x,"boosts",boosts);Wire(x,"startOnPlay",false);});keyboard.TogglePause();Tick(10);Assert.That(session.Session.State,Is.EqualTo(RunState.Paused));Assert.That(session.Session.ActiveSeconds,Is.Zero);Assert.That(boosts.IsOpen,Is.True);yield return null;}
    }
}
