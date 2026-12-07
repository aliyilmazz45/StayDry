using System;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using StayDry.Traffic;
using StayDry.Splash;
namespace StayDry.Tests
{
    public sealed class EncounterDirectorTests
    {
        [Test]
        public void ContinuousCadenceNarrowsSmoothlyAndStopsTighteningAtTopSpeed()
        {
            var previous=EncounterDirector.ContinuousGapAt(0);
            Assert.That(previous,Is.EqualTo((1.95,2.50)));
            for(int second=1;second<=220;second++)
            {
                var next=EncounterDirector.ContinuousGapAt(second);
                Assert.That(previous.min-next.min,Is.InRange(0,.03));
                Assert.That(previous.max-next.max,Is.InRange(0,.03));
                Assert.That(next.min,Is.LessThan(next.max));
                previous=next;
            }
            Assert.That(previous,Is.EqualTo((.82,1.12)));
        }
        private static List<EncounterPlan> Trace(int seed,int count)
        {
            var d=new EncounterDirector(seed);var k=new EncounterKinematics();var plans=new List<EncounterPlan>();
            for(int i=0;i<count*10&&plans.Count<count;i++)
            {
                double now=d.NextAttemptAt;
                if(!d.TryPlan(now,now*k.PlayerSpeed,k,out var p))continue;
                plans.Add(p);d.Commit(p);
            }
            Assert.That(plans.Count,Is.EqualTo(count));Assert.That(d.RetainedHistoryCount,Is.LessThanOrEqualTo(3));return plans;
        }
        [TestCase(1)][TestCase(42)][TestCase(-7)][TestCase(20261122)]
        public void FirstTwoAreAlternatingSingleMotorcyclesAndNoThreatBeforeFirstThreshold(int seed)
        {
            var plans=Trace(seed,50);Assert.That(TrafficRules.Kind(plans[0].Pattern),Is.EqualTo(VehicleKind.Motorcycle));Assert.That(TrafficRules.Side(plans[0].Pattern),Is.Not.Zero);Assert.That(TrafficRules.Side(plans[1].Pattern),Is.EqualTo(-TrafficRules.Side(plans[0].Pattern)));Assert.That(plans[0].WaveAt,Is.GreaterThanOrEqualTo(EncounterSafety.FirstThreatSeconds));
        }
        [Test] public void SameSeedReplaysAllDecisionsWithoutUnityRandomOrPlayerLoadout()
        {
            var a=Trace(901,1000);var b=Trace(901,1000);Assert.That(a.Select(p=>$"{p.Pattern}:{p.WaveAt:R}:{p.QuietStart:R}"),Is.EqualTo(b.Select(p=>$"{p.Pattern}:{p.WaveAt:R}:{p.QuietStart:R}")));Assert.That(a.Select(p=>p.Pattern),Is.Not.EqualTo(Trace(902,1000).Select(p=>p.Pattern)));
        }
        [TestCase(1)][TestCase(99)][TestCase(20261122)]
        public void LongSequencesRespectStreaksMinibusBudgetAndQuietBoundaries(int seed)
        {
            var a=Trace(seed,2000);int identical=0,left=0,right=0;TrafficPattern last=default;
            for(int i=0;i<a.Count;i++)
            {
                var p=a[i];identical=i>0&&p.Pattern==last?identical+1:1;last=p.Pattern;Assert.That(identical,Is.LessThanOrEqualTo(2));
                var mask=TrafficRules.Vehicles(p.Pattern);left=(mask&RoadMask.Left)!=0?left+1:0;right=(mask&RoadMask.Right)!=0?right+1:0;Assert.That(Math.Max(left,right),Is.LessThanOrEqualTo(3));
                if(TrafficRules.Kind(p.Pattern)==VehicleKind.Minibus){Assert.That(p.WaveAt,Is.GreaterThanOrEqualTo(EncounterSafety.FirstMinibusSeconds));Assert.That(a.Skip(Math.Max(0,i-2)).Take(Math.Min(3,i+1)).Count(x=>TrafficRules.Kind(x.Pattern)==VehicleKind.Minibus),Is.EqualTo(1));}
                Assert.That(p.LeaseEndAt,Is.LessThan(p.QuietStart));if(i>0)Assert.That(p.WaveAt-a[i-1].WaterEndAt,Is.GreaterThanOrEqualTo(EncounterSafety.RecoverySeconds));
            }
            Assert.That(a.Select(p=>p.Pattern).Distinct().Count(),Is.EqualTo(7));
        }
        [Test] public void QuietWindowsHaveStartToStartCadenceAndFullCleanDuration()
        {
            var d=new EncounterDirector(12);double first=d.QuietStart;Assert.That(first,Is.InRange(35,45));
            for(int i=0;i<1000;i++){double start=d.QuietStart,end=d.QuietEnd;Assert.That(end-start,Is.InRange(3,4));Assert.That(d.IsQuiet(start+.01),Is.True);Assert.That(d.TryPlan(start+.01,start*3,new EncounterKinematics(),out _),Is.False);d.TryPlan(end,end*3,new EncounterKinematics(),out _);Assert.That(d.QuietStart-start,Is.InRange(35,45));}
        }
        [TestCase(TrafficPattern.CarLeft,11.99,0)][TestCase(TrafficPattern.CarLeft,12,2)][TestCase(TrafficPattern.MinibusLeft,29.99,0)][TestCase(TrafficPattern.MinibusLeft,30,2)][TestCase(TrafficPattern.MotorcyclePair,100,4)]
        public void PhaseWeightsMatchRecordedTable(TrafficPattern p,double t,int weight)=>Assert.That(EncounterDirector.Weight(p,t),Is.EqualTo(weight));
        [TestCase(3)][TestCase(4.5)]
        public void WorstCaseProofCoversAllLanesAndFullLegalOffsetRange(double speed)
        {
            var k=new EncounterKinematics{PlayerSpeed=speed};
            foreach(TrafficPattern pattern in Enum.GetValues(typeof(TrafficPattern)))
            {
                var p=new EncounterPlan(1,pattern,60,180+speed*4,k.SpeedFor(pattern),4,100);var proof=EncounterSafety.Prove(p,180,k);
                Assert.That(proof.Valid,Is.True,proof.Reason);Assert.That(proof.WarningSeconds,Is.GreaterThanOrEqualTo(2.2));Assert.That(proof.ResponseSeconds,Is.EqualTo(1.06).Within(.00001));
                for(int lane=0;lane<3;lane++)for(double offset=-1.5;offset<=1;offset+=.125)Assert.That(p.StartZ-(180+offset),Is.GreaterThanOrEqualTo((p.VehicleSpeed+6.5)*2.2+2));
                Assert.That(proof.MaximumRouteRawDamage,Is.Zero,"every pattern leaves at least one safe walking lane");
            }
        }
        [Test] public void OuterLaneMinibusHasZeroSafeRouteDamageAndObeysRecoverySpacing()
        {
            var p=new EncounterPlan(1,TrafficPattern.MinibusRight,60,192,10,4,100);var proof=EncounterSafety.Prove(p,180,new EncounterKinematics(),60);Assert.That(proof.Valid,Is.True);Assert.That(proof.MaximumRouteRawDamage,Is.Zero);Assert.That(proof.BaseDefenseLossBudget,Is.Zero);Assert.That(EncounterSafety.Prove(p,180,new EncounterKinematics(),63.6).Valid,Is.False);
        }
        [Test] public void UnsafePreparationQuietOverlapAndInvalidInputsAreRejected()
        {
            var k=new EncounterKinematics();Assert.That(EncounterSafety.Prove(new EncounterPlan(1,TrafficPattern.CarLeft,10,31.5,12,.5),30,k).Valid,Is.False);
            Assert.That(EncounterSafety.Prove(new EncounterPlan(1,TrafficPattern.MinibusLeft,40,132,10,4,44.5),120,k).Valid,Is.False);
            Assert.That(EncounterSafety.Prove(new EncounterPlan(1,TrafficPattern.CarLeft,10,42,12,4),30,new EncounterKinematics{MaximumForwardSpeed=100}).Valid,Is.False);
            Assert.Throws<ArgumentOutOfRangeException>(()=>new EncounterDirector(1).TryPlan(double.NaN,0,k,out _));
        }
        [Test] public void DeferDoesNotCommitOrCatchUpPastEventsAndHistoryRemainsBounded()
        {
            var d=new EncounterDirector(1);double now=d.NextAttemptAt;Assert.That(d.TryPlan(now,now*3,new EncounterKinematics(),out var p),Is.True);d.Defer(now,"RoadsBusy");Assert.That(d.AcceptedCount,Is.Zero);Assert.That(d.NextAttemptAt,Is.GreaterThan(now));Assert.That(d.TryPlan(now,now*3,new EncounterKinematics(),out _),Is.False);
            now=10000;Assert.That(d.TryPlan(now,now*3,new EncounterKinematics(),out var late),Is.True);Assert.That(late.SpawnAt,Is.EqualTo(now));Assert.That(late.WaveAt,Is.EqualTo(now+EncounterDirector.LeadBase).Within(1e-9));
        }
    }
}


