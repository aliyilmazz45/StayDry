using System;
using System.Collections.Generic;
using NUnit.Framework;
using StayDry.Traffic;
using StayDry.Splash;
namespace StayDry.Tests
{
    public sealed class TrafficTests
    {
        public static IEnumerable<TestCaseData> Combinations()
        {
            foreach(TrafficPattern a in Enum.GetValues(typeof(TrafficPattern)))foreach(TrafficPattern b in Enum.GetValues(typeof(TrafficPattern)))
                yield return new TestCaseData(a,b,(a==TrafficPattern.MotorcycleLeft&&b==TrafficPattern.MotorcycleRight)||(a==TrafficPattern.MotorcycleRight&&b==TrafficPattern.MotorcycleLeft));
        }
        [TestCaseSource(nameof(Combinations))] public void AllOrderedPatternPairsObeyRoadRules(TrafficPattern first,TrafficPattern second,bool expected)
        {
            var r=new TrafficReservations();Assert.That(r.TryReserve("first",first),Is.True);Assert.That(r.TryReserve("second",second),Is.EqualTo(expected));
        }
        [Test] public void PairReservationIsAtomicWhenOneRoadIsBusy()
        {
            var r=new TrafficReservations();r.TryReserve("right",TrafficPattern.MotorcycleRight);Assert.That(r.TryReserve("pair",TrafficPattern.MotorcyclePair),Is.False);Assert.That(r.Roads,Is.EqualTo(RoadMask.Right));Assert.That(r.TryReserve("left",TrafficPattern.MotorcycleLeft),Is.True);
        }
        [Test] public void CarRemainsBothRoadsReservedAfterVehicleLeavesUntilWaveEnds()
        {
            var r=new TrafficReservations();r.TryReserve("car",TrafficPattern.CarLeft);r.ObserveWaveEnd("car",8.7);r.VehicleExited("car",-1);r.Advance(8.6);Assert.That(r.Roads,Is.EqualTo(RoadMask.Both));Assert.That(r.TryReserve("other",TrafficPattern.MotorcycleRight),Is.False);r.Advance(8.7);Assert.That(r.Roads,Is.EqualTo(RoadMask.Both));r.Advance(8.71);Assert.That(r.Roads,Is.EqualTo(RoadMask.None));
        }
        [Test] public void WaveEndingBeforeVehicleDoesNotReleaseTheRoad()
        {
            var r=new TrafficReservations();r.TryReserve("bus",TrafficPattern.MinibusRight);r.ObserveWaveEnd("bus",3);r.Advance(4);Assert.That(r.Contains("bus"),Is.True);r.VehicleExited("bus",1);r.Advance(4);Assert.That(r.Count,Is.Zero);
        }
        [Test] public void PairNeedsBothVehicleExitsAndLatestWaveEnd()
        {
            var r=new TrafficReservations();r.TryReserve("pair",TrafficPattern.MotorcyclePair);r.ObserveWaveEnd("pair",4);r.ObserveWaveEnd("pair",5);r.ObserveWaveEnd("pair",3);r.VehicleExited("pair",-1);r.Advance(6);Assert.That(r.Contains("pair"),Is.True);r.VehicleExited("pair",1);r.Advance(6);Assert.That(r.Count,Is.Zero);
        }
        [Test] public void WrongAndDuplicateExitsCannotOpenALease()
        {
            var r=new TrafficReservations();r.TryReserve("car",TrafficPattern.CarLeft);Assert.That(r.VehicleExited("car",1),Is.False);Assert.That(r.VehicleExited("missing",-1),Is.False);r.Advance(100);Assert.That(r.Count,Is.EqualTo(1));Assert.That(r.VehicleExited("car",-1),Is.True);Assert.That(r.VehicleExited("car",-1),Is.False);
        }
        [Test] public void RejectedRequestsAreNotQueuedAndTokensCannotBeReused()
        {
            var r=new TrafficReservations();r.TryReserve("a",TrafficPattern.CarLeft);Assert.That(r.TryReserve("b",TrafficPattern.CarRight),Is.False);r.VehicleExited("a",-1);r.Advance(1);Assert.That(r.Count,Is.Zero);Assert.That(r.TryReserve("a",TrafficPattern.CarLeft),Is.False);Assert.That(r.TryReserve("b",TrafficPattern.CarRight),Is.True);
        }
        [Test] public void DryPassReleasesOnExitAndNewRunClearsAllState()
        {
            var r=new TrafficReservations();r.TryReserve("a",TrafficPattern.MotorcycleLeft);r.VehicleExited("a",-1);r.Advance(0);Assert.That(r.Count,Is.Zero);r.TryReserve("b",TrafficPattern.CarRight);r.Reset();Assert.That(r.Roads,Is.EqualTo(RoadMask.None));Assert.That(r.Now,Is.Zero);Assert.That(r.TryReserve("a",TrafficPattern.MotorcycleLeft),Is.True);
        }
        [Test] public void InvalidOrBackwardClockDoesNotCorruptReservations()
        {
            var r=new TrafficReservations();r.Advance(2);Assert.Throws<ArgumentOutOfRangeException>(()=>r.Advance(1));Assert.Throws<ArgumentOutOfRangeException>(()=>r.Advance(double.NaN));Assert.Throws<ArgumentOutOfRangeException>(()=>r.TryReserve("a",(TrafficPattern)99));Assert.Throws<ArgumentException>(()=>r.TryReserve("",TrafficPattern.CarLeft));
        }
        [Test] public void FastPassKeepsFullSweepAcrossOneLargeFrame()
        {
            var p=new TrafficPass("p","g",VehicleKind.Car,-1,2,100,-20,100);Assert.That(p.EndAt,Is.EqualTo(3.2));Assert.That(p.Segment(0,10,out var a,out var b,out var from,out var to),Is.True);Assert.That(a,Is.EqualTo(100));Assert.That(b,Is.EqualTo(-20));Assert.That(from,Is.EqualTo(2));Assert.That(to,Is.EqualTo(3.2));
        }
        [Test] public void PositionClampsAndNonOverlappingFramesDoNotMove()
        {
            var p=new TrafficPass("p","g",VehicleKind.Motorcycle,1,2,20,-8,14);Assert.That(p.PositionAt(0),Is.EqualTo(20));Assert.That(p.PositionAt(3),Is.EqualTo(6));Assert.That(p.PositionAt(8),Is.EqualTo(-8));Assert.That(p.Segment(0,1,out _,out _,out _,out _),Is.False);Assert.That(p.Segment(5,6,out _,out _,out _,out _),Is.False);
        }
        [Test] public void InvalidPassDataIsRejected(){Assert.Throws<ArgumentOutOfRangeException>(()=>new TrafficPass("p","g",VehicleKind.Car,-1,0,20,30,12));Assert.Throws<ArgumentOutOfRangeException>(()=>new TrafficPass("p","g",VehicleKind.Car,-1,0,20,0,0));}
    }
}
