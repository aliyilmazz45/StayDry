using System;
using NUnit.Framework;
using StayDry.Run;
using StayDry.Traffic;
using StayDry.Splash;
namespace StayDry.Tests
{
 public sealed class WaterFlightTests
 {
  [Test] public void VehicleEmitsBeforePlayerEntryByWaterFlightAllowance()
  {
   var k=new EncounterKinematics{RampedSpeeds=true,WaveSpeed=8,EdgeAligned=true,CompensateWaterFlight=true,MaximumForwardSpeed=4.5,MinimumOffset=0,MaximumOffset=0};var d=new EncounterDirector(20261122);double now=d.NextAttemptAt;Assert.That(d.TryPlan(now,0,k,out var p),Is.True);Assert.That(k.FlightLead,Is.EqualTo(.2));Assert.That(p.LeadSeconds,Is.EqualTo(EncounterDirector.LeadBase-.2).Within(1e-12));Assert.That(p.CrossingZ-1.5,Is.EqualTo(k.PredictPlayerDistance(now,EncounterDirector.LeadBase)).Within(1e-9));Assert.That(p.WaveAt+.2,Is.EqualTo(now+EncounterDirector.LeadBase).Within(1e-9));Assert.That(p.LeadSeconds,Is.GreaterThanOrEqualTo(2.2));
  }
  [TestCase(VehicleKind.Motorcycle,3)][TestCase(VehicleKind.Motorcycle,4.5)][TestCase(VehicleKind.Car,3)][TestCase(VehicleKind.Car,4.5)][TestCase(VehicleKind.Minibus,3)][TestCase(VehicleKind.Minibus,4.5)]
  public void EarlierEmissionStillHitsEveryAffectedLaneAtBothPlayerSpeeds(VehicleKind kind,double speed)
  {
   foreach(double x in new[]{-1.1,0,1.1}){var wave=new SplashWave("flight",kind,-1,0,1.5,0,8);bool hit=wave.TryHit(x,-1.5-speed*.2,x,-1.5+speed*.8,0,1,.22,out var contact);double expected=SplashRules.Damage(kind,-1,x,.22);Assert.That(hit,Is.EqualTo(expected>0),kind+" lane "+x+" v "+speed);if(hit)Assert.That(contact.RawDamage,Is.EqualTo(expected));}
  }
 }
}
