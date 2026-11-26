using System;
using NUnit.Framework;
using StayDry.Runner;

namespace StayDry.Tests
{
    public sealed class RunnerMotionTests
    {
        [Test] public void ForwardBaselineUsesSecondsNotFrameCount()
        {
            var a=new RunnerMotion(new RunnerTuning()); var b=new RunnerMotion(new RunnerTuning());
            a.Advance(1,0,0); for(int i=0;i<100;i++)b.Advance(.01,0,0);
            Assert.That(a.Distance,Is.EqualTo(3).Within(1e-9));Assert.That(a.Distance,Is.EqualTo(b.Distance).Within(1e-9));
        }
        [Test] public void CrossingTwoLanesRequiresTwoFullTransitions()
        {
            var s=new RunnerMotion(new RunnerTuning());s.Reset(0);
            s.Advance(.14,1,0);Assert.That(s.LaneCoordinate,Is.EqualTo(.5).Within(1e-9));
            s.Advance(.14,1,0);Assert.That(s.CurrentLane,Is.EqualTo(1));
            s.Advance(.14,1,0);Assert.That(s.LaneCoordinate,Is.EqualTo(1.5).Within(1e-9));
            s.Advance(.14,1,0);Assert.That(s.CurrentLane,Is.EqualTo(2));
        }
        [Test] public void ReleasingOrReversingDoesNotTeleportMidTransition()
        {
            var s=new RunnerMotion(new RunnerTuning());s.Advance(.07,-1,0);
            Assert.That(s.LaneCoordinate,Is.EqualTo(.75).Within(1e-9));
            s.Advance(.07,1,0);Assert.That(s.LaneCoordinate,Is.EqualTo(.5).Within(1e-9));
            s.Advance(.14,0,0);Assert.That(s.CurrentLane,Is.Zero);
            s.Advance(.28,1,0);Assert.That(s.CurrentLane,Is.EqualTo(1));
        }
        [TestCase(-1,0)] [TestCase(1,2)] public void HeldInputNeverLeavesThreeLanes(int direction,int expected)
        {
            var s=new RunnerMotion(new RunnerTuning());s.Advance(10,direction,0);
            Assert.That(s.CurrentLane,Is.EqualTo(expected));Assert.That(s.TargetLane,Is.EqualTo(expected));
            Assert.That(Math.Abs(s.X),Is.EqualTo(1.1).Within(1e-9));
        }
        [Test] public void BackstepIsRealButBoundedAndThenAutoRunContinues()
        {
            var s=new RunnerMotion(new RunnerTuning());s.Advance(1,0,0);double start=s.Distance;
            s.Advance(.1,0,-1);Assert.That(s.Distance,Is.LessThan(start));
            s.Advance(1,0,-1);Assert.That(s.Offset,Is.EqualTo(-1.5));double atLimit=s.Distance;
            s.Advance(1,0,-1);Assert.That(s.Offset,Is.EqualTo(-1.5));Assert.That(s.Distance-atLimit,Is.EqualTo(3).Within(1e-9));
        }
        [Test] public void ForwardAndNeutralOffsetsUseTheirOwnLimitsAndRates()
        {
            var s=new RunnerMotion(new RunnerTuning());s.Advance(2,0,1);Assert.That(s.Offset,Is.EqualTo(1));
            s.Advance(.25,0,0);Assert.That(s.Offset,Is.EqualTo(.5).Within(1e-9));
            s.Advance(1,0,0);Assert.That(s.Offset,Is.Zero);
        }
        [Test] public void ScoreIsFurthestPositionNotAccumulatedBackAndForthTravel()
        {
            var s=new RunnerMotion(new RunnerTuning());s.Advance(1,0,0);s.Advance(.1,0,-1);
            Assert.That(s.FurthestDistance,Is.EqualTo(3));
            s.Advance(.05,0,0);Assert.That(s.Distance,Is.LessThan(3));Assert.That(s.FurthestDistance,Is.EqualTo(3));
            s.Advance(1,0,0);Assert.That(s.FurthestDistance,Is.EqualTo(s.Distance));
        }
        [Test] public void ZeroDeltaFreezesTransitionOffsetAndDistance()
        {
            var s=new RunnerMotion(new RunnerTuning());s.Advance(.14,1,1);var x=s.X;var z=s.Distance;var o=s.Offset;
            s.Advance(0,-1,-1);Assert.That(s.X,Is.EqualTo(x));Assert.That(s.Distance,Is.EqualTo(z));Assert.That(s.Offset,Is.EqualTo(o));
        }
        [Test] public void RestartResetsMotionAndFurthestScore()
        {
            var s=new RunnerMotion(new RunnerTuning());s.Advance(3,1,-1);s.Reset();
            Assert.That(s.CurrentLane,Is.EqualTo(1));Assert.That(s.TargetLane,Is.EqualTo(1));Assert.That(s.Distance,Is.Zero);Assert.That(s.Offset,Is.Zero);Assert.That(s.FurthestDistance,Is.Zero);
        }
        [TestCase(-1)] [TestCase(double.NaN)] [TestCase(double.PositiveInfinity)]
        public void InvalidDeltaCannotCorruptMotion(double delta)
        {
            var s=new RunnerMotion(new RunnerTuning());Assert.Throws<ArgumentOutOfRangeException>(()=>s.Advance(delta,0,0));
        }
        [Test] public void InvalidTuningAndLaneAreRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(()=>new RunnerMotion(new RunnerTuning{LaneChangeSeconds=0}));
            var s=new RunnerMotion(new RunnerTuning());Assert.Throws<ArgumentOutOfRangeException>(()=>s.Reset(3));
        }
    }
}
