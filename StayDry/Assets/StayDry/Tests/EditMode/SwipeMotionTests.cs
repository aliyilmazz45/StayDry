using NUnit.Framework;
using StayDry.Input;
using StayDry.Run;
using StayDry.Runner;
namespace StayDry.Tests
{
    public sealed class SwipeMotionTests
    {
        [Test] public void RampMotionIntegratesActiveTimeAndStopsAtCap()
        {
            var m=new RunnerMotion(new RunnerTuning(),true);m.Advance(210,0,0);Assert.That(m.BaselineDistance,Is.EqualTo(RunSpeedProfiles.Player.Distance(0,210)).Within(1e-7));Assert.That(m.ForwardSpeed,Is.EqualTo(RunSpeedProfiles.Player.Maximum));double atCap=m.BaselineDistance;m.Advance(10,0,0);Assert.That(m.BaselineDistance,Is.EqualTo(atCap+RunSpeedProfiles.Player.Maximum*10).Within(1e-7));
        }
        [Test] public void OneSwipeMovesOneLaneAndHoldDoesNotRepeat()
        {
            var m=new RunnerMotion(new RunnerTuning());Assert.That(m.RequestLaneStep(-1),Is.True);m.Advance(.14,0,0);Assert.That(m.LaneCoordinate,Is.EqualTo(.5).Within(1e-9));m.Advance(10,0,0);Assert.That(m.CurrentLane,Is.Zero);Assert.That(m.RequestLaneStep(-1),Is.False);Assert.That(m.RequestLaneStep(1),Is.True);m.Advance(1,0,0);Assert.That(m.CurrentLane,Is.EqualTo(1));
        }
        [Test] public void TwoQuickSwipesTakeTwoFullAdjacentTransitionsAndResetClearsIntent()
        {
            var m=new RunnerMotion(new RunnerTuning());m.Reset(0);m.RequestLaneStep(1);m.RequestLaneStep(1);m.Advance(.28,0,0);Assert.That(m.CurrentLane,Is.EqualTo(1));m.Advance(.28,0,0);Assert.That(m.CurrentLane,Is.EqualTo(2));
            m.RequestLaneStep(-1);m.CancelLaneRequest();m.Advance(1,0,0);Assert.That(m.CurrentLane,Is.EqualTo(2));
        }
        [Test] public void GestureFiresOnceForCorrectPointerAndIgnoresVerticalOrTap()
        {
            var s=new SwipeGestureState(40);Assert.That(s.Begin(1,100,100),Is.True);Assert.That(s.Begin(2,100,100),Is.False);Assert.That(s.Move(2,200,100,out _),Is.False);Assert.That(s.Move(1,120,100,out _),Is.False);Assert.That(s.Move(1,160,105,out var direction),Is.True);Assert.That(direction,Is.EqualTo(1));Assert.That(s.Move(1,250,100,out _),Is.False);s.End(1);
            s.Begin(2,100,100);Assert.That(s.Move(2,110,250,out _),Is.False);s.End(2);s.Begin(3,100,100);s.Reset();Assert.That(s.Move(3,0,100,out _),Is.False);
        }
        [Test] public void LeftSwipeAndFreshGestureCanMoveAgain()
        {
            var s=new SwipeGestureState(40);s.Begin(-1,200,100);Assert.That(s.Move(-1,150,100,out var d),Is.True);Assert.That(d,Is.EqualTo(-1));s.End(-1);s.Begin(-1,200,100);Assert.That(s.Move(-1,150,100,out d),Is.True);
        }
    }
}
