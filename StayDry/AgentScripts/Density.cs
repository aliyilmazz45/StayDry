using System.Collections.Generic;
using System.Linq;
using StayDry.Run;
using StayDry.Splash;
using StayDry.Traffic;
public static class Density
{
    public static string Trace(int seed)
    {
        var reasons = new Dictionary<string, int>(); var director = new EncounterDirector(seed); var res = new TrafficReservations(); var plans = new List<EncounterPlan>(); var actives = new List<(EncounterPlan p, string t)>(); string token = null; double lastWaterEnd = 0;
        for (int frame = 1; frame <= 24000; frame++)
        {
            double now = frame * .05;
            for (int a = actives.Count - 1; a >= 0; a--) if (now >= actives[a].p.LeaseEndAt) { int side = TrafficRules.Side(actives[a].p.Pattern); if (side <= 0) res.VehicleExited(actives[a].t, -1); if (side >= 0) res.VehicleExited(actives[a].t, 1); actives.RemoveAt(a); }
            res.Advance(now);
            var k = new EncounterKinematics { RampedSpeeds = true, EdgeAligned = true, CompensateWaterFlight = true, WaveSpeed = 8, PlayerSpeed = RunSpeedProfiles.Player.Value(now), MaximumForwardSpeed = 4.5, MinimumOffset = 0, MaximumOffset = 0 };
            if (!director.TryPlan(now, RunSpeedProfiles.Player.Distance(0, now), k, out var plan)) { if (director.LastReason != "Waiting") reasons[director.LastReason] = reasons.TryGetValue(director.LastReason, out var rc) ? rc + 1 : 1; continue; }
            if ((res.Roads & TrafficRules.Required(plan.Pattern)) != 0 || (res.Roads != RoadMask.None && lastWaterEnd > now)) { director.Defer(now, "RoadsBusy"); continue; }
            token = "E" + plan.Index; res.TryReserve(token, plan.Pattern); res.ObserveWaveEnd(token, plan.WaterEndAt); plans.Add(plan); actives.Add((plan, token)); lastWaterEnd = plan.WaterEndAt; director.Commit(plan);
        }
        var p = plans.Where(x => x.WaveAt < 1200).ToList();
        double Rate(double a, double b) { var s = p.Where(x => x.WaveAt >= a && x.WaveAt < b).ToList(); return s.Count / (b - a) * 60; }
        double lease = p.Average(x => x.LeaseEndAt - x.SpawnAt);
        int veh=p.Sum(x=>x.Pattern==TrafficPattern.MotorcyclePair?2:1);int cars=p.Count(x=>TrafficRules.Kind(x.Pattern)!=VehicleKind.Motorcycle);return $"seed {seed}: total={p.Count} vehicles={veh} ({veh/20.0:0.0}/min) carsMini={cars} first={p[0].WaveAt:0.0} perMin 0-45={Rate(0, 45):0.0} 45-90={Rate(45, 90):0.0} 90-1200={Rate(90, 1200):0.0} avgLease={lease:0.0}s reasons=" + string.Join(",", reasons.Select(kv => kv.Key + ":" + kv.Value));
    }
}
