using System;
using NUnit.Framework;
using StayDry.Run;
using StayDry.Splash;
namespace StayDry.Tests
{
    public sealed class SpeedAlignmentTests
    {
        [TestCase(0,4.5)][TestCase(8,4.5)][TestCase(94,8.0)][TestCase(180,11.5)][TestCase(10000,11.5)]
        public void PlayerSmoothRampHasRecordedEndpointsAndCap(double time,double expected)=>Assert.That(RunSpeedProfiles.Player.Value(time),Is.EqualTo(expected).Within(1e-10));
        [TestCase(VehicleKind.Motorcycle,14.5,28)][TestCase(VehicleKind.Car,12.5,24.5)][TestCase(VehicleKind.Minibus,11,21.5)]
        public void VehicleProfilesCapSmoothly(VehicleKind kind,double start,double maximum)
        {
            var c=RunSpeedProfiles.Vehicle(kind);Assert.That(c.Value(0),Is.EqualTo(start));Assert.That(c.Value(94),Is.EqualTo((start+maximum)*.5).Within(1e-10));Assert.That(c.Value(180),Is.EqualTo(maximum));Assert.That(c.Value(10000),Is.EqualTo(maximum));Assert.That(c.Value(28),Is.LessThan(start+(maximum-start)*.12),"ramp starts gradually instead of spiking early");
        }
        [Test] public void IntegratedDistanceIsIndependentOfFrameSubdivisionAndInvertsExactly()
        {
            foreach(var c in new[]{RunSpeedProfiles.Player,RunSpeedProfiles.Vehicle(VehicleKind.Motorcycle),RunSpeedProfiles.Vehicle(VehicleKind.Car),RunSpeedProfiles.Vehicle(VehicleKind.Minibus)})
            {
                double sum=0;for(int i=0;i<3800;i++)sum+=c.Distance(i*.05,(i+1)*.05);Assert.That(sum,Is.EqualTo(c.Distance(0,190)).Within(1e-7));
                foreach(double start in new[]{0d,7d,8d,94d,179d,180d,10000d})foreach(double duration in new[]{.05,3.05,10})Assert.That(c.DurationForDistance(start,c.Distance(start,start+duration)),Is.EqualTo(duration).Within(1e-7));
            }
            Assert.That(RunSpeedProfiles.Player.Distance(0,180),Is.EqualTo(4.5*180+7.0*172*.5).Within(1e-8));
        }
        [Test] public void InvalidCurveOrTimeCannotCorruptMovement()
        {
            Assert.Throws<ArgumentOutOfRangeException>(()=>new RunSpeedCurve(0,4));Assert.Throws<ArgumentOutOfRangeException>(()=>new RunSpeedCurve(4,3));Assert.Throws<ArgumentOutOfRangeException>(()=>RunSpeedProfiles.Player.Value(double.NaN));Assert.Throws<ArgumentOutOfRangeException>(()=>RunSpeedProfiles.Player.Distance(2,1));
        }
        [Test] public void ProductionFastWaveHitsMidLaneAtTopPlayerSpeedAndLeavesFarLaneSafe()
        {
            const double emission=200,z=900;
            double v=RunSpeedProfiles.Player.Maximum;
            double lead=1.0/12.0;
            var production=new SplashWave("aligned",VehicleKind.Minibus,-1,z,1.5,emission,12);
            Assert.That(production.TryHit(0,z-1.5-v*lead,0,z-1.5+v*(1-lead),emission,emission+1,.22,out var hit),Is.True);Assert.That(hit.RawDamage,Is.EqualTo(20));
            var safe=new SplashWave("safe",VehicleKind.Minibus,-1,z,1.5,emission,12);
            Assert.That(safe.TryHit(1.1,z-1.5-v*lead,1.1,z-1.5+v*(1-lead),emission,emission+1,.22,out _),Is.False,"outer-lane minibus leaves the far walking lane safe");
        }
    }
}
