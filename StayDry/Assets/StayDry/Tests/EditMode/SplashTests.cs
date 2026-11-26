using System;
using NUnit.Framework;
using StayDry.Splash;
namespace StayDry.Tests
{
    public sealed class SplashTests
    {
        [TestCase(VehicleKind.Motorcycle,-1,-1.1,20)] [TestCase(VehicleKind.Motorcycle,-1,0,0)] [TestCase(VehicleKind.Motorcycle,-1,1.1,0)]
        [TestCase(VehicleKind.Motorcycle,1,-1.1,0)] [TestCase(VehicleKind.Motorcycle,1,0,0)] [TestCase(VehicleKind.Motorcycle,1,1.1,20)]
        [TestCase(VehicleKind.Car,-1,-1.1,20)] [TestCase(VehicleKind.Car,-1,0,10)] [TestCase(VehicleKind.Car,-1,1.1,0)]
        [TestCase(VehicleKind.Car,1,-1.1,0)] [TestCase(VehicleKind.Car,1,0,10)] [TestCase(VehicleKind.Car,1,1.1,20)]
        [TestCase(VehicleKind.Minibus,-1,-1.1,30)] [TestCase(VehicleKind.Minibus,-1,0,20)] [TestCase(VehicleKind.Minibus,-1,1.1,10)]
        [TestCase(VehicleKind.Minibus,1,-1.1,10)] [TestCase(VehicleKind.Minibus,1,0,20)] [TestCase(VehicleKind.Minibus,1,1.1,30)]
        public void ExactVehicleTableAtLaneCenters(VehicleKind kind,int side,double x,double damage){Assert.That(SplashRules.Damage(kind,side,x,.22),Is.EqualTo(damage));}
        [Test] public void CapsuleAtLaneBorderTakesOneConservativeAmountNotSumOrGap(){Assert.That(SplashRules.Damage(VehicleKind.Car,-1,-.55,.22),Is.EqualTo(20));Assert.That(SplashRules.Damage(VehicleKind.Car,-1,.55,.22),Is.EqualTo(10));Assert.That(SplashRules.Damage(VehicleKind.Car,1,.55,.22),Is.EqualTo(20));}
        [Test] public void SweptVehicleCrossingCreatesOneTimedWaveAndRepeatIsRejected(){var p=new Puddle("p",-1,20);Assert.That(p.TryEmit("car1",VehicleKind.Car,-1,40,0,0,2,out var w),Is.True);Assert.That(w.EmittedAt,Is.EqualTo(.925).Within(1e-9));Assert.That(p.TryEmit("car1",VehicleKind.Car,-1,0,40,2,4,out _),Is.False);}
        [Test] public void DryWrongRoadStationaryAndOutsideCannotEmit(){var p=new Puddle("p",-1,20);p.Active=false;Assert.That(p.TryEmit("a",VehicleKind.Car,-1,40,0,0,2,out _),Is.False);p.Active=true;Assert.That(p.TryEmit("a",VehicleKind.Car,1,40,0,0,2,out _),Is.False);Assert.That(p.TryEmit("a",VehicleKind.Car,-1,20,20,0,2,out _),Is.False);Assert.That(p.TryEmit("a",VehicleKind.Car,-1,40,30,0,2,out _),Is.False);}
        [Test] public void NewPassAndResetCanEmitWithoutReusingOldWaveObject(){var p=new Puddle("p",-1,20);p.TryEmit("a",VehicleKind.Car,-1,40,0,0,2,out var a);Assert.That(p.TryEmit("b",VehicleKind.Car,-1,40,0,2,4,out var b),Is.True);Assert.That(a,Is.Not.SameAs(b));Assert.That(a.Id,Is.Not.EqualTo(b.Id));p.Reset();Assert.That(p.TryEmit("a",VehicleKind.Car,-1,40,0,0,2,out _),Is.True);}
        [Test] public void WaveCrossingBetweenFramesHitsEvenWhenBothEndpointsMiss(){var w=new SplashWave("w",VehicleKind.Car,-1,20,1.5,0);Assert.That(w.TryHit(0,15,0,25,0,1,.22,out var hit),Is.True);Assert.That(hit.RawDamage,Is.EqualTo(10));Assert.That(hit.Time,Is.InRange(.3,.7));Assert.That(w.Consumed,Is.True);}
        [Test] public void WaveCannotHitTwiceOnBacktrackingOrManyParticleCalls(){var w=new SplashWave("w",VehicleKind.Minibus,-1,20,1.5,0);Assert.That(w.TryHit(0,20,0,20,0,.6,.22,out _),Is.True);for(int i=0;i<50;i++)Assert.That(w.TryHit(0,22,0,18,.6,.9,.22,out _),Is.False);}
        [Test] public void LaneTransitionIsEvaluatedAtActualContact(){var w=new SplashWave("w",VehicleKind.Minibus,-1,20,1.5,0);Assert.That(w.TryHit(-1.1,20,1.1,20,0,.8,.22,out var hit),Is.True);Assert.That(hit.RawDamage,Is.EqualTo(SplashRules.Damage(VehicleKind.Minibus,-1,hit.X,.22)));}
        [Test] public void DifferentTimesDoNotInventSpatialIntersection(){var w=new SplashWave("w",VehicleKind.Minibus,-1,20,1.5,0);Assert.That(w.TryHit(0,20,0,30,0,1,.22,out _),Is.False);}
        [Test] public void OutOfReachOutOfLengthAndAfterExpiryAreSafe(){var w=new SplashWave("w",VehicleKind.Car,-1,20,1.5,0);Assert.That(w.TryHit(1.1,20,1.1,20,0,2,.22,out _),Is.False);Assert.That(w.TryHit(0,30,0,30,0,2,.22,out _),Is.False);Assert.That(w.TryHit(0,20,0,20,2,3,.22,out _),Is.False);}
        [TestCase(-1,1.1)] [TestCase(1,-1.1)] public void MinibusReachesTheFarLane(int side,double x){var w=new SplashWave("w",VehicleKind.Minibus,side,20,1.5,0);Assert.That(w.TryHit(x,20,x,20,0,1,.22,out var hit),Is.True);Assert.That(hit.RawDamage,Is.EqualTo(10));}
        [Test] public void InvalidDataCannotPoisonWaveOrPuddle(){Assert.Throws<ArgumentOutOfRangeException>(()=>new Puddle("p",0,20));Assert.Throws<ArgumentOutOfRangeException>(()=>new SplashWave("w",VehicleKind.Car,-1,20,1.5,0,0));Assert.Throws<ArgumentOutOfRangeException>(()=>SplashRules.Damage(VehicleKind.Car,-1,double.NaN));var w=new SplashWave("w",VehicleKind.Car,-1,20,1.5,0);Assert.Throws<ArgumentOutOfRangeException>(()=>w.TryHit(0,20,0,20,2,1,.22,out _));}
        [Test] public void EnteringFromSafeLaneInOneLongStepMatchesSmallerSteps()
        {
            var whole=new SplashWave("whole",VehicleKind.Car,-1,20,1.5,0);Assert.That(whole.TryHit(.9,20,.5,20,.5,.7,.22,out var hit),Is.True);Assert.That(hit.RawDamage,Is.EqualTo(10));
            var parts=new SplashWave("parts",VehicleKind.Car,-1,20,1.5,0);bool found=parts.TryHit(.9,20,.7,20,.5,.6,.22,out var part);if(!found)found=parts.TryHit(.7,20,.5,20,.6,.7,.22,out part);
            Assert.That(found,Is.True);Assert.That(part.RawDamage,Is.EqualTo(hit.RawDamage));Assert.That(part.Time,Is.EqualTo(hit.Time).Within(1e-9));
        }
        [Test] public void ExactReachBoundaryUsesOneNearSideAmount()
        {
            Assert.That(SplashRules.Damage(VehicleKind.Car,-1,.55,0),Is.EqualTo(10));Assert.That(SplashRules.Damage(VehicleKind.Motorcycle,-1,-.55,0),Is.EqualTo(20));
        }
    }
}
