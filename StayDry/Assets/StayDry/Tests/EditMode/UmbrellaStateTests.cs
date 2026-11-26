using System;
using NUnit.Framework;
using StayDry.Umbrella;

namespace StayDry.Tests
{
    public sealed class UmbrellaStateTests
    {
        [Test] public void FiveSecondsInSmallStepsForcesReturnWithoutAnExtraFrame()
        {
            var state=new UmbrellaState();state.SetInput(1);for(int i=0;i<100;i++)state.Advance(.05);Assert.That(state.Phase,Is.EqualTo(UmbrellaPhase.Cooldown));Assert.That(state.UsedSeconds,Is.EqualTo(5));Assert.That(state.CooldownRemaining,Is.EqualTo(4.5).Within(1e-9));
        }
        [Test] public void StartsOverheadWithBaseProtection(){var u=new UmbrellaState();Assert.That(u.Phase,Is.EqualTo(UmbrellaPhase.Overhead));Assert.That(u.BlocksRain,Is.True);Assert.That(u.SideProtection,Is.EqualTo(.7));}
        [TestCase(-1,UmbrellaPhase.HeldLeft)] [TestCase(1,UmbrellaPhase.HeldRight)]
        public void SideIsBothVisualAndProtectionAuthority(int side,UmbrellaPhase phase)
        {
            var u=new UmbrellaState();u.SetInput(side);Assert.That(u.Phase,Is.EqualTo(phase));Assert.That(u.EffectiveSide,Is.EqualTo(side));Assert.That(u.BlocksRain,Is.False);
            Assert.That(u.SplashMultiplier(side),Is.EqualTo(.3).Within(1e-9));Assert.That(u.SplashMultiplier(-side),Is.EqualTo(1));
        }
        [TestCase(.25,.8,0)] [TestCase(.5,.9,0)] [TestCase(1,1.3,0)] [TestCase(2,2.1,0)] [TestCase(5,4.5,0)]
        [TestCase(.25,.64,.2)] [TestCase(.5,.72,.2)] [TestCase(1,1.04,.2)] [TestCase(2,1.68,.2)] [TestCase(5,3.6,.2)]
        public void CooldownMatchesSpecification(double used,double expected,double reduction){Assert.That(UmbrellaState.CooldownFor(used,reduction),Is.EqualTo(expected).Within(1e-9));}
        [Test] public void ReleaseChargesActualUseAndCooldownProtectsRain()
        {
            var u=new UmbrellaState();u.SetInput(-1);u.Advance(.5);u.SetInput(0);Assert.That(u.Phase,Is.EqualTo(UmbrellaPhase.Cooldown));Assert.That(u.CooldownRemaining,Is.EqualTo(.9).Within(1e-9));Assert.That(u.EffectiveSide,Is.Zero);Assert.That(u.BlocksRain,Is.True);Assert.That(u.SplashMultiplier(-1),Is.EqualTo(1));
        }
        [Test] public void DirectionSwitchDoesNotRefreshFiveSecondBudget()
        {
            var u=new UmbrellaState();u.SetInput(-1);u.Advance(3);u.SetInput(1);u.Advance(1);Assert.That(u.UsedSeconds,Is.EqualTo(4));Assert.That(u.RemainingHoldSeconds,Is.EqualTo(1));u.Advance(1);Assert.That(u.Phase,Is.EqualTo(UmbrellaPhase.Cooldown));Assert.That(u.CooldownRemaining,Is.EqualTo(4.5));
        }
        [Test] public void ForcedReturnRequiresNeutralAfterCooldownAndDoesNotQueueInput()
        {
            var u=new UmbrellaState();u.SetInput(1);u.Advance(5);u.Advance(4.5);Assert.That(u.Phase,Is.EqualTo(UmbrellaPhase.Overhead));Assert.That(u.RequiresNeutral,Is.True);u.SetInput(-1);Assert.That(u.EffectiveSide,Is.Zero);u.SetInput(0);u.SetInput(-1);Assert.That(u.EffectiveSide,Is.EqualTo(-1));Assert.That(u.UsedSeconds,Is.Zero);
        }
        [Test] public void NeutralDuringCooldownCannotQueueLaterHeldSide()
        {
            var u=new UmbrellaState();u.SetInput(1);u.Advance(.5);u.SetInput(0);u.SetInput(1);u.Advance(.9);u.SetInput(1);Assert.That(u.EffectiveSide,Is.Zero);u.SetInput(0);u.SetInput(1);Assert.That(u.EffectiveSide,Is.EqualTo(1));
        }
        [Test] public void NeutralAtReadyAllowsOnlyNewSideEntry()
        {
            var u=new UmbrellaState();u.SetInput(1);u.Advance(.5);u.SetInput(0);u.Advance(.9);Assert.That(u.EffectiveSide,Is.Zero);Assert.That(u.RequiresNeutral,Is.False);u.SetInput(-1);Assert.That(u.EffectiveSide,Is.EqualTo(-1));
        }
        [Test] public void LargeStepConsumesOvershootWithoutStartingAnotherHold()
        {
            var u=new UmbrellaState();u.SetInput(1);u.Advance(6);Assert.That(u.UsedSeconds,Is.EqualTo(5));Assert.That(u.CooldownRemaining,Is.EqualTo(3.5));u.Advance(10);Assert.That(u.EffectiveSide,Is.Zero);Assert.That(u.RequiresNeutral,Is.True);
        }
        [Test] public void InterruptChargesUseAndRepeatedInterruptDoesNotEraseCooldown()
        {
            var u=new UmbrellaState();u.SetInput(1);u.Advance(2);u.Interrupt();u.Interrupt();Assert.That(u.CooldownRemaining,Is.EqualTo(2.1).Within(1e-9));u.Advance(0);Assert.That(u.CooldownRemaining,Is.EqualTo(2.1).Within(1e-9));
        }
        [Test] public void BoostDataChangesProtectionAndCooldownButNotHoldLimit()
        {
            var u=new UmbrellaState();u.Reset(.8,.2);u.SetInput(-1);u.Advance(5);Assert.That(u.UsedSeconds,Is.EqualTo(5));Assert.That(u.CooldownRemaining,Is.EqualTo(3.6).Within(1e-9));u.Advance(3.6);u.SetInput(0);u.SetInput(-1);Assert.That(u.SplashMultiplier(-1),Is.EqualTo(.2).Within(1e-9));
        }
        [Test] public void ResetClearsCooldownAndNeutralLatch(){var u=new UmbrellaState();u.SetInput(1);u.Advance(5);u.Reset();Assert.That(u.CooldownRemaining,Is.Zero);Assert.That(u.UsedSeconds,Is.Zero);Assert.That(u.RequiresNeutral,Is.False);Assert.That(u.SideProtection,Is.EqualTo(.7));}
        [TestCase(double.NaN)] [TestCase(double.PositiveInfinity)] [TestCase(-1)]
        public void InvalidTimeIsRejected(double value){Assert.Throws<ArgumentOutOfRangeException>(()=>new UmbrellaState().Advance(value));}
        [Test] public void InvalidSideAndModifiersAreRejected()
        {
            var u=new UmbrellaState();Assert.Throws<ArgumentOutOfRangeException>(()=>u.SetInput(2));Assert.Throws<ArgumentOutOfRangeException>(()=>u.SplashMultiplier(0));Assert.Throws<ArgumentOutOfRangeException>(()=>u.Reset(1.1,0));Assert.Throws<ArgumentOutOfRangeException>(()=>u.Reset(.7,double.NaN));Assert.Throws<ArgumentOutOfRangeException>(()=>UmbrellaState.CooldownFor(-1));
        }
    }
}
