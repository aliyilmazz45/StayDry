using System;
using NUnit.Framework;
using StayDry.Health;
namespace StayDry.Tests
{
    public sealed class WeatherTimelineTests
    {
        [TestCase(100)][TestCase(200)] public void RainUsesRawOnePerSecondAtBothCapacities(double capacity)
        {
            var h=new HealthState(capacity);var w=new WeatherTimeline(h);w.Advance(.5,true);Assert.That(h.Current,Is.EqualTo(capacity-.5));Assert.That(w.RainApplied,Is.EqualTo(.5));Assert.That(h.Wetness01,Is.EqualTo(.5/capacity).Within(1e-12));
        }
        [TestCase(100)][TestCase(200)] public void DryingRestoresOneRawEverySixSeconds(double capacity)
        {
            var h=new HealthState(capacity);var w=new WeatherTimeline(h);w.Damage(20);w.Advance(6,false);Assert.That(h.Current,Is.EqualTo(capacity-19));w.Advance(7,false);Assert.That(h.Current,Is.EqualTo(capacity-19));w.Advance(120,false);Assert.That(h.Current,Is.EqualTo(capacity));
        }
        [Test] public void NewPositiveDamageRestartsDelayWhileZeroDamageDoesNot()
        {
            var h=new HealthState();var w=new WeatherTimeline(h);w.Damage(20);w.Advance(5,false);w.Damage(10);Assert.That(w.LastWetAt,Is.EqualTo(5));w.Advance(10,false);w.Damage(0);w.Advance(12,false);Assert.That(h.Current,Is.EqualTo(71));
        }
        [Test] public void RainEndsCleanClockAtLastWetInstantAndSplitFramesAgree()
        {
            var a=new HealthState();var wa=new WeatherTimeline(a);wa.Advance(5,true);wa.Advance(20,false);
            var b=new HealthState();var wb=new WeatherTimeline(b);for(int i=1;i<=100;i++)wb.Advance(i*.05,true);for(int i=101;i<=400;i++)wb.Advance(i*.05,false);
            Assert.That(a.Current,Is.EqualTo(97));Assert.That(b.Current,Is.EqualTo(a.Current).Within(1e-8));Assert.That(wa.LastWetAt,Is.EqualTo(5));Assert.That(wa.Restored,Is.EqualTo(2));
        }
        [Test] public void LethalRainCannotBeUndoneByLaterDryingOrDirectHeal()
        {
            var h=new HealthState();var w=new WeatherTimeline(h);w.Damage(99);w.Advance(5,true);w.Advance(100,false);Assert.That(h.Current,Is.Zero);Assert.That(h.Heal(100),Is.Zero);Assert.That(h.Current,Is.Zero);
        }
        [Test] public void MissingLifecycleIntervalHasNoCatchupOrFreeHealing()
        {
            var h=new HealthState();var w=new WeatherTimeline(h);w.Damage(20);w.SynchronizeWithoutCatchup(100);Assert.That(h.Current,Is.EqualTo(80));w.Advance(106,false);Assert.That(h.Current,Is.EqualTo(81));w.Advance(107,false);Assert.That(h.Current,Is.EqualTo(81));
        }
        [Test] public void InvalidAmountsTimesAndReverseIntervalsAreRejected()
        {
            var h=new HealthState();var w=new WeatherTimeline(h);Assert.Throws<ArgumentOutOfRangeException>(()=>w.Advance(double.NaN,false));Assert.Throws<ArgumentOutOfRangeException>(()=>w.Damage(-1));Assert.Throws<ArgumentOutOfRangeException>(()=>h.Heal(-1));w.Advance(1,false);Assert.Throws<ArgumentOutOfRangeException>(()=>w.Advance(0,false));
        }
    }
}
