using System;
using NUnit.Framework;
using StayDry.Health;

namespace StayDry.Tests
{
    public sealed class HealthStateTests
    {
        [Test] public void BaseRunStartsWithOneHundredDryHealth()
        {
            var h=new HealthState();Assert.That(h.Capacity,Is.EqualTo(100));Assert.That(h.Current,Is.EqualTo(100));Assert.That(h.Wetness01,Is.Zero);Assert.That(h.IsDepleted,Is.False);
        }
        [Test] public void RawDamageAndWetnessShareOneValue()
        {
            var h=new HealthState();Assert.That(h.Damage(25),Is.EqualTo(25));Assert.That(h.Current,Is.EqualTo(75));Assert.That(h.Wetness01,Is.EqualTo(.25));
        }
        [Test] public void FractionalDamageIsNotRoundedPerHit()
        {
            var h=new HealthState();h.Damage(5.4);h.Damage(.1);Assert.That(h.Current,Is.EqualTo(94.5).Within(1e-9));Assert.That(h.Wetness01,Is.EqualTo(.055).Within(1e-9));
        }
        [Test] public void OverkillClampsAtZeroAndCannotProduceMoreThanFullyWet()
        {
            var h=new HealthState();Assert.That(h.Damage(1000),Is.EqualTo(100));Assert.That(h.Current,Is.Zero);Assert.That(h.Wetness01,Is.EqualTo(1));Assert.That(h.IsDepleted,Is.True);Assert.That(h.Damage(20),Is.Zero);
        }
        [Test] public void HigherCapacityChangesPercentageNotRawDamage()
        {
            var baseRun=new HealthState();var fullCapacity=new HealthState(200);baseRun.Damage(20);fullCapacity.Damage(20);
            Assert.That(baseRun.Current,Is.EqualTo(80));Assert.That(fullCapacity.Current,Is.EqualTo(180));Assert.That(baseRun.Wetness01,Is.EqualTo(.2).Within(1e-9));Assert.That(fullCapacity.Wetness01,Is.EqualTo(.1).Within(1e-9));
        }
        [Test] public void ResetIsAFreshDryRunNotAnExtraHealOrBonus()
        {
            var h=new HealthState(200);h.Damage(200);h.Reset();Assert.That(h.Capacity,Is.EqualTo(100));Assert.That(h.Current,Is.EqualTo(100));Assert.That(h.Wetness01,Is.Zero);Assert.That(h.IsDepleted,Is.False);
        }
        [Test] public void ZeroDamageIsANoOp()
        {
            var h=new HealthState();Assert.That(h.Damage(0),Is.Zero);Assert.That(h.Current,Is.EqualTo(100));
        }
        [TestCase(-1)] [TestCase(double.NaN)] [TestCase(double.PositiveInfinity)] [TestCase(double.NegativeInfinity)]
        public void InvalidDamageDoesNotHealOrCorruptHealth(double amount)
        {
            var h=new HealthState();Assert.Throws<ArgumentOutOfRangeException>(()=>h.Damage(amount));Assert.That(h.Current,Is.EqualTo(100));
        }
        [TestCase(0)] [TestCase(-1)] [TestCase(double.NaN)] [TestCase(double.PositiveInfinity)]
        public void InvalidCapacityIsRejectedWithoutCorruptingExistingRun(double capacity)
        {
            Assert.Throws<ArgumentOutOfRangeException>(()=>new HealthState(capacity));var h=new HealthState();h.Damage(25);Assert.Throws<ArgumentOutOfRangeException>(()=>h.Reset(capacity));Assert.That(h.Current,Is.EqualTo(75));
        }
    }
}
