using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Input;
using StayDry.Run;
using StayDry.Umbrella;
using StayDry.Presentation;

namespace StayDry.Tests
{
    public sealed class UmbrellaControllerTests
    {
        private GameObject root;
        private RunSessionController session;
        private RunInputRouter input;
        private UmbrellaController umbrella;
        private static void Wire(object target,string field,object value)=>target.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(target,value);
        private void Setup()
        {
            root=new GameObject("S06Test");var s=new GameObject("Session");s.transform.SetParent(root.transform);session=s.AddComponent<RunSessionController>();
            var i=new GameObject("Input");i.transform.SetParent(root.transform);i.SetActive(false);input=i.AddComponent<RunInputRouter>();Wire(input,"session",session);i.SetActive(true);
            var u=new GameObject("Umbrella");u.transform.SetParent(root.transform);u.SetActive(false);umbrella=u.AddComponent<UmbrellaController>();Wire(umbrella,"session",session);Wire(umbrella,"input",input);u.SetActive(true);
            session.BeginRun();session.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);
        }
        private void Aim(int side)
        {
            input.State.Capture(InputChannel.Umbrella,77);input.State.AimPointer(77,side);
        }
        // Deterministic injected shared step exercises the same subscriber as live frames.
        private void Step(double dt)=>typeof(UmbrellaController).GetMethod("OnStep",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(umbrella,new object[]{new RunStep(session.Session.RunId,session.Session.State,dt,dt,session.Session.ActiveSeconds)});
        [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator RealSharedFramesAdvanceHoldAndPauseFreezesChargedCooldown()
        {
            Setup();Aim(1);for(int n=0;n<4;n++)yield return null;
            Assert.That(umbrella.State.EffectiveSide,Is.EqualTo(1));Assert.That(umbrella.State.UsedSeconds,Is.GreaterThan(0));Assert.That(umbrella.State.UsedSeconds,Is.LessThan(5));
            session.Pause();Assert.That(umbrella.State.EffectiveSide,Is.Zero);double remaining=umbrella.State.CooldownRemaining;Assert.That(remaining,Is.GreaterThanOrEqualTo(.8));
            for(int n=0;n<4;n++)yield return null;Assert.That(umbrella.State.CooldownRemaining,Is.EqualTo(remaining));
            session.Resume();for(int n=0;n<4;n++)yield return null;Assert.That(umbrella.State.CooldownRemaining,Is.LessThan(remaining));
        }
        [UnityTest] public IEnumerator ForcedReturnAndHeldPointerCannotRestartUntilFreshNeutral()
        {
            Setup();Aim(-1);Step(3);Aim(1);Step(2);Assert.That(umbrella.State.UsedSeconds,Is.EqualTo(5));Assert.That(umbrella.State.Phase,Is.EqualTo(UmbrellaPhase.Cooldown));
            Step(4.5);Step(.1);Assert.That(umbrella.State.EffectiveSide,Is.Zero);Assert.That(umbrella.State.RequiresNeutral,Is.True);
            Aim(0);Step(.01);Aim(-1);Step(.01);Assert.That(umbrella.State.EffectiveSide,Is.EqualTo(-1));Assert.That(umbrella.State.UsedSeconds,Is.EqualTo(.01).Within(.0001));yield return null;
        }
        [UnityTest] public IEnumerator InputResetAndDisableDoNotEraseCooldownButNewRunDoes()
        {
            Setup();Aim(1);Step(2);input.ResetInputs();Assert.That(umbrella.State.EffectiveSide,Is.Zero);Assert.That(umbrella.State.CooldownRemaining,Is.EqualTo(2.1).Within(.0001));
            double remaining=umbrella.State.CooldownRemaining;umbrella.enabled=false;for(int n=0;n<3;n++)yield return null;umbrella.enabled=true;Assert.That(umbrella.State.CooldownRemaining,Is.EqualTo(remaining));
            var id=umbrella.RunId;session.RestartRun();Assert.That(umbrella.RunId,Is.Not.EqualTo(id));Assert.That(umbrella.State.CooldownRemaining,Is.Zero);Assert.That(umbrella.State.UsedSeconds,Is.Zero);
        }
        [UnityTest] public IEnumerator DisabledControllerCatchesMissedNewRunAndLostDoesNotTick()
        {
            Setup();Aim(-1);Step(1);umbrella.enabled=false;session.RestartRun();session.CompleteEntry();umbrella.enabled=true;
            Assert.That(umbrella.RunId,Is.EqualTo(session.Session.RunId));Assert.That(umbrella.State.UsedSeconds,Is.Zero);Assert.That(umbrella.State.CooldownRemaining,Is.Zero);
            Aim(1);Step(1);session.Lose();double remaining=umbrella.State.CooldownRemaining;Step(10);Assert.That(umbrella.State.CooldownRemaining,Is.EqualTo(remaining));Assert.That(umbrella.State.EffectiveSide,Is.Zero);yield return null;
        }
        [UnityTest] public IEnumerator DisabledInputEndsHoldButActiveClockStillPaysCooldown()
        {
            Setup();Aim(1);Step(.5);input.enabled=false;
            Assert.That(umbrella.State.EffectiveSide,Is.Zero);Assert.That(umbrella.State.CooldownRemaining,Is.EqualTo(.9).Within(.0001));
            Step(.4);Assert.That(umbrella.State.CooldownRemaining,Is.EqualTo(.5).Within(.0001));yield return null;
        }
        [UnityTest] public IEnumerator ContinuousTiltTracksAxisButForcedReturnOverridesHeldBar()
        {
            Setup();var pivot=new GameObject("TiltPivot").transform;pivot.SetParent(root.transform);var view=root.AddComponent<UmbrellaAimView>();Wire(view,"umbrella",umbrella);Wire(view,"tiltPivot",pivot);
            Aim(0);input.State.AimPointer(77,.2);Step(0);view.SendMessage("LateUpdate");Assert.That(Mathf.DeltaAngle(0,pivot.localEulerAngles.z),Is.EqualTo(-10).Within(.01));Assert.That(umbrella.State.EffectiveSide,Is.Zero);
            Aim(1);input.State.AimPointer(77,.4);Step(.01);view.SendMessage("LateUpdate");
            Assert.That(Mathf.DeltaAngle(0,pivot.localEulerAngles.z),Is.EqualTo(-20).Within(.01));Assert.That(umbrella.State.SplashMultiplier(1),Is.EqualTo(.3).Within(.0001));
            input.State.AimPointer(77,1);Step(.01);view.SendMessage("LateUpdate");Assert.That(Mathf.DeltaAngle(0,pivot.localEulerAngles.z),Is.EqualTo(-50).Within(.01));
            Step(5);view.SendMessage("LateUpdate");Assert.That(Mathf.DeltaAngle(0,pivot.localEulerAngles.z),Is.Zero.Within(.01));
            Step(5);view.SendMessage("LateUpdate");Assert.That(umbrella.State.RequiresNeutral,Is.True);Assert.That(Mathf.DeltaAngle(0,pivot.localEulerAngles.z),Is.Zero.Within(.01));yield return null;
        }
        [UnityTest] public IEnumerator SubframeSplashBeforeForcedReturnKeepsProtection()
        {
            Setup();Aim(-1);typeof(UmbrellaController).GetMethod("OnStep",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(umbrella,new object[]{new RunStep(session.Session.RunId,RunState.Running,6,6,6)});
            Assert.That(umbrella.State.EffectiveSide,Is.Zero);Assert.That(umbrella.SplashMultiplierAt(4.9,-1),Is.EqualTo(.3).Within(.001));Assert.That(umbrella.SplashMultiplierAt(5.1,-1),Is.EqualTo(1));yield return null;
        }
        [UnityTest] public IEnumerator FixedOverheadIgnoresTiltInputAndBlocksRainWithoutSideShield()
        {
            Setup();Wire(umbrella,"fixedOverhead",true);
            Aim(1);Step(.5);
            Assert.That(umbrella.State.EffectiveSide,Is.Zero);
            Assert.That(umbrella.State.BlocksRain,Is.True);
            Assert.That(umbrella.VisualAxis,Is.Zero);
            Assert.That(umbrella.SplashMultiplierAt(.25,1),Is.EqualTo(1));
            Assert.That(umbrella.SplashMultiplierAt(.25,-1),Is.EqualTo(1));
            Assert.That(umbrella.TryGetSideExposure(0,.5,out var start,out var end),Is.True);
            Assert.That(end-start,Is.Zero);
            yield return null;
        }
    }
}
