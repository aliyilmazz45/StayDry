using System;
using NUnit.Framework;
using StayDry.Run;
using StayDry.Splash;
namespace StayDry.Tests
{
    public sealed class SpeedAlignmentTests
    {
        [TestCase(0,3)][TestCase(15,3)][TestCase(97.5,3.75)][TestCase(180,4.5)][TestCase(10000,4.5)]
        public void PlayerSmoothRampHasRecordedEndpointsAndCap(double time,double expected)=>Assert.That(RunSpeedProfiles.Player.Value(time),Is.EqualTo(expected).Within(1e-10));
        [TestCase(VehicleKind.Motorcycle,14,18)][TestCase(VehicleKind.Car,12,16)][TestCase(VehicleKind.Minibus,10,14)]
        public void VehicleProfilesCapSmoothly(VehicleKind kind,double start,double maximum)
        {
            var c=RunSpeedProfiles.Vehicle(kind);Assert.That(c.Value(0),Is.EqualTo(start));Assert.That(c.Value(97.5),Is.EqualTo((start+maximum)/2));Assert.That(c.Value(180),Is.EqualTo(maximum));Assert.That(c.Value(10000),Is.EqualTo(maximum));Assert.That(c.Value(15+.0001)-c.Value(15),Is.LessThan(.000001));Assert.That(c.Value(180)-c.Value(180-.0001),Is.LessThan(.000001));
        }
        [Test] public void IntegratedDistanceIsIndependentOfFrameSubdivisionAndInvertsExactly()
        {
            foreach(var c in new[]{RunSpeedProfiles.Player,RunSpeedProfiles.Vehicle(VehicleKind.Motorcycle),RunSpeedProfiles.Vehicle(VehicleKind.Car),RunSpeedProfiles.Vehicle(VehicleKind.Minibus)})
            {
                double sum=0;for(int i=0;i<4000;i++)sum+=c.Distance(i*.05,(i+1)*.05);Assert.That(sum,Is.EqualTo(c.Distance(0,200)).Within(1e-7));
                foreach(double start in new[]{0d,14d,15d,90d,179d,180d,10000d})foreach(double duration in new[]{.05,4,10})Assert.That(c.DurationForDistance(start,c.Distance(start,start+duration)),Is.EqualTo(duration).Within(1e-7));
            }
            Assert.That(RunSpeedProfiles.Player.Distance(0,180),Is.EqualTo(45+165*3.75));
        }
        [Test] public void InvalidCurveOrTimeCannotCorruptMovement()
        {
            Assert.Throws<ArgumentOutOfRangeException>(()=>new RunSpeedCurve(0,4));Assert.Throws<ArgumentOutOfRangeException>(()=>new RunSpeedCurve(4,3));Assert.Throws<ArgumentOutOfRangeException>(()=>RunSpeedProfiles.Player.Value(double.NaN));Assert.Throws<ArgumentOutOfRangeException>(()=>RunSpeedProfiles.Player.Distance(2,1));
        }
        [Test] public void CurrentSlowWaveLetsFarLaneMinibusMissButAlignedProductionWaveHits()
        {
            const double emission=200,z=900;
            var slow=new SplashWave("slow",VehicleKind.Minibus,-1,z,1.5,emission,4);
            Assert.That(slow.TryHit(1.1,z,1.1,z+4.5,emission,emission+1,.22,out _),Is.False,"reproduces old accidental longitudinal escape");
            var production=new SplashWave("aligned",VehicleKind.Minibus,-1,z,1.5,emission,8);
            Assert.That(production.TryHit(1.1,z,1.1,z+4.5,emission,emission+1,.22,out var hit),Is.True);Assert.That(hit.RawDamage,Is.EqualTo(10));
        }
    }
}
