using NUnit.Framework;
using StayDry.Umbrella;
namespace StayDry.Tests
{
    public sealed class UmbrellaGestureTests
    {
        [Test] public void OneHeldDragCrossesCenterToOtherSideWithoutCooldown(){var u=new UmbrellaState();u.SetInput(1,true);u.Advance(.4);u.SetInput(0,true);Assert.That(u.Phase,Is.EqualTo(UmbrellaPhase.Overhead));Assert.That(u.CooldownRemaining,Is.Zero);u.SetInput(-1,true);u.Advance(.4);Assert.That(u.EffectiveSide,Is.EqualTo(-1));Assert.That(u.UsedSeconds,Is.EqualTo(.8).Within(1e-8));u.SetInput(0,false);Assert.That(u.CooldownRemaining,Is.EqualTo(1.14).Within(1e-8));}
        [Test] public void CenterPauseCannotResetGestureBudgetOrBypassFiveSeconds(){var u=new UmbrellaState();u.SetInput(1,true);u.Advance(3);u.SetInput(0,true);u.Advance(20);u.SetInput(-1,true);u.Advance(2);Assert.That(u.Phase,Is.EqualTo(UmbrellaPhase.Cooldown));Assert.That(u.UsedSeconds,Is.EqualTo(5));}
    }
}
