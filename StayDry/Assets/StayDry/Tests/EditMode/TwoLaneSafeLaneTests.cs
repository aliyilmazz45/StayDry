using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using StayDry.Run;
using StayDry.Splash;
using StayDry.Traffic;
using StayDry.World;
using StayDry.Umbrella;
using StayDry.Runner;
using UnityEditor;
using UnityEngine;

namespace StayDry.Tests
{
    public sealed class TwoLaneSafeLaneTests
    {
        [Test]
        public void EveryPatternGuaranteesAtLeastOneZeroDamageSafeWalkingLane()
        {
            foreach (TrafficPattern pattern in Enum.GetValues(typeof(TrafficPattern)))
            {
                int safeMask = TrafficRules.SafeLaneMask(pattern);
                Assert.That(TrafficRules.HasSafeLane(safeMask), Is.True, $"Pattern {pattern} must leave >=1 safe lane");
                var kind = TrafficRules.Kind(pattern);
                var sides = TrafficRules.Vehicles(pattern);
                for (int lane = 0; lane < 3; lane++)
                {
                    double x = (lane - 1) * SplashRules.LaneWidth;
                    double totalDamage = 0;
                    if ((sides & RoadMask.Left) != 0) totalDamage += SplashRules.Damage(kind, -1, x, .22);
                    if ((sides & RoadMask.Right) != 0) totalDamage += SplashRules.Damage(kind, 1, x, .22);
                    bool expectedSafe = (safeMask & (1 << lane)) != 0;
                    Assert.That(totalDamage == 0, Is.EqualTo(expectedSafe), $"{pattern} lane {lane} damage={totalDamage}");
                }
            }
        }

        [Test]
        public void TwoLaneRoadAssignsMotorCarToInnerAndMinibusToOuterAndIsolatesPuddles()
        {
            Assert.That(StreetLayout.OuterRoadCenterX, Is.GreaterThan(StreetLayout.InnerRoadCenterX));
            Assert.That(TrafficRules.RoadLane(VehicleKind.Motorcycle), Is.EqualTo(0));
            Assert.That(TrafficRules.RoadLane(VehicleKind.Car), Is.EqualTo(0));
            Assert.That(TrafficRules.RoadLane(VehicleKind.Minibus), Is.EqualTo(1));

            var outerPuddle = new Puddle("outer", -1, 50, 1.5, roadLane: 1);
            Assert.That(outerPuddle.TryEmit("car_inner", VehicleKind.Car, -1, 60, 40, 0, 1, out _, 12, null, roadLane: 0), Is.False);
            Assert.That(outerPuddle.TryEmit("bus_outer", VehicleKind.Minibus, -1, 60, 40, 0, 1, out var wave, 12, null, roadLane: 1), Is.True);
            Assert.That(wave.Reach, Is.EqualTo(2 * SplashRules.LaneWidth));

            var innerPuddle = new Puddle("inner", 1, 50, 1.5, roadLane: 0);
            Assert.That(innerPuddle.TryEmit("bus_outer", VehicleKind.Minibus, 1, 60, 40, 0, 1, out _, 12, null, roadLane: 1), Is.False);
            Assert.That(innerPuddle.TryEmit("car_inner", VehicleKind.Car, 1, 60, 40, 0, 1, out _, 12, null, roadLane: 0), Is.True);
        }

        [TestCase(20261122)][TestCase(42)][TestCase(901)]
        public void PipelinedScheduleKeepsTwoOrMoreEncountersVisibleSimultaneouslyAndStaysFair(int seed)
        {
            var director = new EncounterDirector(seed);
            var active = new List<EncounterPlan>();
            var accepted = new List<EncounterPlan>();
            int maxSimultaneous = 0;
            int framesWithTwoOrMore = 0;
            for (int frame = 1; frame <= 6000; frame++) // 300s simulated
            {
                double now = frame * .05;
                active.RemoveAll(p => now > p.LeaseEndAt);
                if (active.Count > maxSimultaneous) maxSimultaneous = active.Count;
                if (active.Count >= 2) framesWithTwoOrMore++;
                if (director.IsQuiet(now))
                {
                    Assert.That(active.Count, Is.Zero, "quiet windows remain completely clear");
                    continue;
                }
                if (active.Count >= 3) continue;
                var k = new EncounterKinematics
                {
                    RampedSpeeds = true, EdgeAligned = true, CompensateWaterFlight = true,
                    WaveSpeed = 12, LaneChangeSeconds = .16,
                    PlayerSpeed = RunSpeedProfiles.Player.Value(now),
                    MaximumForwardSpeed = RunSpeedProfiles.Player.Maximum,
                    MinimumOffset = 0, MaximumOffset = 0
                };
                if (!director.TryPlan(now, RunSpeedProfiles.Player.Distance(0, now), k, out var plan)) continue;
                active.Add(plan);
                accepted.Add(plan);
                director.Commit(plan);
            }
            Assert.That(maxSimultaneous, Is.GreaterThanOrEqualTo(2), "player must see at least 2 consecutive encounters/puddles at once");
            Assert.That(framesWithTwoOrMore, Is.GreaterThan(1000), "consecutive 2+ look-ahead should be frequent, not rare");
            Assert.That(accepted.Count, Is.GreaterThanOrEqualTo(120), "escalating arcade density over 5 minutes");
            for (int i = 1; i < accepted.Count; i++)
                Assert.That(accepted[i].WaveAt - accepted[i - 1].WaterEndAt, Is.GreaterThanOrEqualTo(EncounterSafety.RecoverySeconds));
        }

        [TestCase(20261122)][TestCase(42)][TestCase(901)]
        public void ContinuousFlowEliminatesLongEmptyRoadGapsWhileStayingFair(int seed)
        {
            var director = new EncounterDirector(seed, continuousFlow: true);
            var active = new List<EncounterPlan>();
            var accepted = new List<EncounterPlan>();
            int maxSimultaneous = 0;
            for (int frame = 1; frame <= 6000; frame++) // 300s simulated
            {
                double now = frame * .05;
                active.RemoveAll(p => now > p.LeaseEndAt);
                if (active.Count > maxSimultaneous) maxSimultaneous = active.Count;
                if (active.Count >= 4) continue;
                var k = new EncounterKinematics
                {
                    RampedSpeeds = true, EdgeAligned = true, CompensateWaterFlight = true,
                    WaveSpeed = 12, LaneChangeSeconds = .18,
                    PlayerSpeed = RunSpeedProfiles.Player.Value(now),
                    MaximumForwardSpeed = RunSpeedProfiles.Player.Maximum,
                    MinimumOffset = 0, MaximumOffset = 0
                };
                if (!director.TryPlan(now, RunSpeedProfiles.Player.Distance(0, now), k, out var plan)) continue;
                active.Add(plan);
                accepted.Add(plan);
                director.Commit(plan);
            }
            Assert.That(maxSimultaneous, Is.GreaterThanOrEqualTo(2));
            Assert.That(accepted.Count, Is.GreaterThanOrEqualTo(160));
            double maxGap = 0;
            for (int i = 1; i < accepted.Count; i++)
            {
                double gap = accepted[i].WaveAt - accepted[i - 1].WaveAt;
                if (gap > maxGap) maxGap = gap;
                Assert.That(accepted[i].WaveAt - accepted[i - 1].WaterEndAt, Is.GreaterThanOrEqualTo(EncounterSafety.RecoverySeconds));
            }
            Assert.That(maxGap, Is.LessThanOrEqualTo(3.5), "continuous flow must never create 8-9s empty road droughts");
        }

        [Test]
        public void ProductionPrefabsCarryGeminiTwoLanePipelinedAndFixedUmbrellaSettings()
        {
            var traffic = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/TrafficRoot.prefab").GetComponent<TrafficController>();
            Assert.That(traffic.UsesSpeedRamp, Is.True);
            Assert.That(traffic.EdgeAligned, Is.True);
            Assert.That(traffic.CompensateWaterFlight, Is.True);
            Assert.That(traffic.AllowPipelinedTraffic, Is.True);
            Assert.That(traffic.AmbientOuterTraffic, Is.True);

            var splash = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/SplashWorld.prefab").GetComponent<SplashWorldController>();
            Assert.That(splash.WaveSpeed, Is.EqualTo(12));

            var umbrella = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/Umbrella.prefab").GetComponentInChildren<UmbrellaController>(true);
            Assert.That(umbrella.FixedOverhead, Is.True);

            var controls = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/UI/RunControls.prefab");
            Assert.That(controls.transform.Find("SafeArea/RightUmbrellaControls").gameObject.activeSelf, Is.False);
        }
    }
}
