using System;
using NUnit.Framework;
using StayDry.Run;
using StayDry.Splash;
using StayDry.Traffic;
namespace StayDry.Tests
{
    public sealed class RampedEncounterTests
    {
        [TestCase(0)][TestCase(14)][TestCase(70)][TestCase(179)][TestCase(200)]
        public void AnalyticPassReachesPuddleAtRequestedTimeEvenDuringAcceleration(double now)
        {
            foreach(VehicleKind kind in Enum.GetValues(typeof(VehicleKind)))
            {
                var curve=RunSpeedProfiles.Vehicle(kind);double target=1000,entry=target+1.5,start=entry+curve.Distance(now,now+4);var pass=new TrafficPass("p","g",kind,-1,now,start,target-6,curve.Value(now),curve);
                Assert.That(pass.PositionAt(now+4),Is.EqualTo(entry).Within(1e-7));Assert.That(pass.TimeAtPosition(entry),Is.EqualTo(now+4).Within(1e-7));Assert.That(pass.PositionAt(pass.EndAt),Is.EqualTo(target-6).Within(1e-7));
            }
        }
        [Test] public void ProducerPredictsBothFuturePositionsAndWaveLifetime()
        {
            var d=new EncounterDirector(20261122);double now=80,baseline=RunSpeedProfiles.Player.Distance(0,now);var k=new EncounterKinematics{RampedSpeeds=true,PlayerSpeed=RunSpeedProfiles.Player.Value(now),MaximumForwardSpeed=RunSpeedProfiles.Player.Maximum,MinimumOffset=0,MaximumOffset=0,WaveSpeed=12,LaneChangeSeconds=.16};
            while(!d.TryPlan(now,baseline,k,out var ignored)){now=d.NextAttemptAt;baseline=RunSpeedProfiles.Player.Distance(0,now);}
            Assert.That(d.TryPlan(now,baseline,k,out var p),Is.True);Assert.That(p.CrossingZ,Is.EqualTo(RunSpeedProfiles.Player.Distance(0,p.WaveAt)).Within(1e-7));Assert.That(p.VehicleCurve,Is.Not.Null);Assert.That(p.WaveSpeed,Is.EqualTo(12));Assert.That(p.WaterEndAt-p.WaveAt,Is.EqualTo((SplashRules.WalkwayReach(TrafficRules.Kind(p.Pattern))+.6)/12).Within(1e-8));
        }
        [Test] public void PuddleUsesExactPassTimeAndConfiguredWaveSpeed()
        {
            var puddle=new Puddle("q",-1,100);Assert.That(puddle.TryEmit("p",VehicleKind.Car,-1,110,90,90,91,out var wave,12,z=>90.3),Is.True);Assert.That(wave.EmittedAt,Is.EqualTo(90.3));Assert.That(wave.Speed,Is.EqualTo(12));
        }
        [TestCase(0)][TestCase(15)][TestCase(90)][TestCase(150)][TestCase(1000)]
        public void EveryAffectedLaneIsHitIfNoDefenseAtEachSpeedPhase(double arrival)
        {
            const double waveSpeed=12;
            double lead=1.0/waveSpeed;
            double emission=Math.Max(0,arrival-lead);
            double nearEdge=RunSpeedProfiles.Player.Distance(0,arrival);
            double center=nearEdge+1.5;
            foreach(VehicleKind kind in Enum.GetValues(typeof(VehicleKind)))foreach(int side in new[]{-1,1})for(int lane=0;lane<3;lane++)
            {
                double x=(lane-1)*1.1,expected=SplashRules.Damage(kind,side,x,.22);var wave=new SplashWave("w",kind,side,center,1.5,emission,waveSpeed);
                double fromZ=RunSpeedProfiles.Player.Distance(0,emission),toZ=RunSpeedProfiles.Player.Distance(0,emission+1);
                bool hit=wave.TryHit(x,fromZ,x,toZ,emission,emission+1,.22,out var contact);Assert.That(hit,Is.EqualTo(expected>0),$"{arrival} {kind} side{side} lane{lane}");if(hit)Assert.That(contact.RawDamage,Is.EqualTo(expected));
            }
        }
    }
}
