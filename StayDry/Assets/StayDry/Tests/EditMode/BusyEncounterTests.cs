using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using StayDry.Run;
using StayDry.Splash;
using StayDry.Traffic;

namespace StayDry.Tests
{
    public sealed class BusyEncounterTests
    {
        private static List<EncounterPlan> ReservedTrace(int seed)
        {
            var director=new EncounterDirector(seed);
            var reservations=new TrafficReservations();
            var plans=new List<EncounterPlan>();
            EncounterPlan active=null;
            string token=null;
            for(int frame=1;frame<=24000;frame++)
            {
                double now=frame*.05;
                if(active!=null&&now>=active.LeaseEndAt)
                {
                    int side=TrafficRules.Side(active.Pattern);
                    if(side<=0)reservations.VehicleExited(token,-1);
                    if(side>=0)reservations.VehicleExited(token,1);
                    active=null;
                }
                reservations.Advance(now);
                var k=new EncounterKinematics{RampedSpeeds=true,EdgeAligned=true,CompensateWaterFlight=true,WaveSpeed=12,LaneChangeSeconds=.16,PlayerSpeed=RunSpeedProfiles.Player.Value(now),MaximumForwardSpeed=RunSpeedProfiles.Player.Maximum,MinimumOffset=0,MaximumOffset=0};
                if(!director.TryPlan(now,RunSpeedProfiles.Player.Distance(0,now),k,out var plan))continue;
                if(reservations.Roads!=RoadMask.None){director.Defer(now,"RoadsBusy");continue;}
                token="E"+plan.Index;
                Assert.That(reservations.TryReserve(token,plan.Pattern),Is.True);
                reservations.ObserveWaveEnd(token,plan.WaterEndAt);
                Assert.That(EncounterSafety.Prove(plan,RunSpeedProfiles.Player.Distance(0,now),k,plans.Count==0?double.NegativeInfinity:plans[plans.Count-1].WaterEndAt).Valid,Is.True);
                plans.Add(plan);active=plan;director.Commit(plan);
            }
            return plans.Where(p=>p.WaveAt<1200).ToList();
        }

        // Catches nominal interval changes that do not survive actual road leases.
        [TestCase(20261122)][TestCase(42)][TestCase(901)]
        public void BusyScheduleCompletesAtLeastTwentyFivePercentMoreReservationGatedEncounters(int seed)
        {
            var plans=ReservedTrace(seed);
            Assert.That(plans.Count,Is.GreaterThanOrEqualTo(250),"gemini-arcade-v2 must sustain high encounter throughput even under strict lease gating.");
            Assert.That(plans[0].WaveAt,Is.InRange(4.5,6.4));
            Assert.That(TrafficRules.Side(plans[1].Pattern),Is.EqualTo(-TrafficRules.Side(plans[0].Pattern)));
            for(int i=1;i<plans.Count;i++)Assert.That(plans[i].WaveAt-plans[i-1].WaterEndAt,Is.GreaterThanOrEqualTo(EncounterSafety.RecoverySeconds));
        }

        // Catches a busy schedule made entirely from easy single motorcycles.
        [Test] public void BusyLateScheduleIncludesStrongerVehiclesAndMotorcyclePairs()
        {
            var late=new[]{20261122,42,901}.SelectMany(seed=>ReservedTrace(seed)).Where(p=>p.WaveAt>=90).ToList();
            int strong=late.Count(p=>TrafficRules.Kind(p.Pattern)!=VehicleKind.Motorcycle||p.Pattern==TrafficPattern.MotorcyclePair);
            Assert.That((double)strong/late.Count,Is.GreaterThanOrEqualTo(.65));
            Assert.That((double)late.Count(p=>p.Pattern==TrafficPattern.MotorcyclePair)/late.Count,Is.GreaterThanOrEqualTo(.10));
            Assert.That(late.Any(p=>TrafficRules.Kind(p.Pattern)==VehicleKind.Minibus),Is.True);
        }

        // Catches the one-second backoff delaying a newly released lease.
        [Test] public void BusyRoadRetryReturnsAtTheKnownLeaseBoundaryWithoutAcceptingOverlappingTraffic()
        {
            var d=new EncounterDirector(20261122);var k=new EncounterKinematics{RampedSpeeds=true,EdgeAligned=true,CompensateWaterFlight=true,WaveSpeed=12,LaneChangeSeconds=.16,PlayerSpeed=RunSpeedProfiles.Player.Start,MaximumForwardSpeed=RunSpeedProfiles.Player.Maximum,MinimumOffset=0,MaximumOffset=0};
            double now=d.NextAttemptAt;
            Assert.That(d.TryPlan(now,RunSpeedProfiles.Player.Distance(0,now),k,out var first),Is.True);d.Commit(first);
            double busyAt=first.LeaseEndAt-.15;d.Defer(busyAt,"RoadsBusy");
            Assert.That(d.AcceptedCount,Is.EqualTo(1));
            Assert.That(d.NextAttemptAt,Is.GreaterThan(first.LeaseEndAt));
            Assert.That(d.NextAttemptAt,Is.LessThanOrEqualTo(first.LeaseEndAt+.05));
        }
    }
}
