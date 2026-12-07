using System;
using StayDry.Run;
using StayDry.Splash;
namespace StayDry.Traffic
{
    public static class EncounterSafety
    {
        /// <summary>Clean time after a wave before the next wave (gemini-arcade-v1: 0.65s; 2x0.16s snappy lane shifts + margin, with 2.2s+ look-ahead).</summary>
        public const double RecoverySeconds=0.65;
        public const double FirstThreatSeconds=4.5;
        public const double FirstMinibusSeconds=30.0;
        public static EncounterProof Prove(EncounterPlan plan,double baseline,EncounterKinematics k,double previousWaterEnd=double.NegativeInfinity)
        {
            if(plan==null||k==null)throw new ArgumentNullException();SplashRules.Finite(baseline);
            SplashRules.Positive(k.PlayerSpeed);SplashRules.Positive(k.MaximumForwardSpeed);SplashRules.Positive(k.LaneChangeSeconds);
            SplashRules.Positive(k.MotorcycleSpeed);SplashRules.Positive(k.CarSpeed);SplashRules.Positive(k.MinibusSpeed);
            SplashRules.Finite(k.MinimumOffset);SplashRules.Finite(k.MaximumOffset);SplashRules.NonNegative(k.Radius);
            if(k.MinimumOffset>k.MaximumOffset||k.Radius>.4||k.MaximumForwardSpeed<k.PlayerSpeed)throw new ArgumentOutOfRangeException(nameof(k));
            if(!TrafficRules.HasSafeLane(TrafficRules.SafeLaneMask(plan.Pattern)))return new EncounterProof(false,"NoSafeLane");
            // Over the entire continuous x/offset envelope, the furthest starting x
            // requires at most two adjacent lane changes.
            double response=.35+2*k.LaneChangeSeconds+.15;
            double peakVehicle=plan.VehicleCurve==null?plan.VehicleSpeed:plan.VehicleCurve.Value(plan.WaveAt);
            double peakPlayer=k.RampedSpeeds?RunSpeedProfiles.Player.Value(plan.WaveAt)+Math.Max(0,k.MaximumForwardSpeed-RunSpeedProfiles.Player.Maximum):k.MaximumForwardSpeed;
            double warning=Math.Min(plan.LeadSeconds,(plan.StartZ-baseline-k.MaximumOffset-2)/(peakVehicle+peakPlayer));
            if(warning<2.2||warning<response)return new EncounterProof(false,"PreparationEnvelope",warning,response);
            if(plan.WaveAt<FirstThreatSeconds)return new EncounterProof(false,"FirstThreatTooEarly");
            var kind=TrafficRules.Kind(plan.Pattern);
            if(kind==VehicleKind.Minibus&&plan.WaveAt<FirstMinibusSeconds)return new EncounterProof(false,"MinibusTooEarly");
            if(plan.WaveAt-previousWaterEnd<Math.Max(RecoverySeconds,2*k.LaneChangeSeconds+.08))return new EncounterProof(false,"BaseDefenseRecovery");
            if(plan.LeaseEndAt>=plan.QuietStart)return new EncounterProof(false,"QuietBoundary");
            // Every pattern leaves at least one completely dry walking lane (0 raw damage):
            // Motorcycle (inner): 2 safe lanes; Pair: middle lane; Car (inner): far lane; Minibus (outer lane): far lane.
            double coverage=(.6+2*k.Radius)/plan.WaveSpeed;
            if(coverage>.5)return new EncounterProof(false,"OrdinaryHoldCoverage");
            return new EncounterProof(true,"Safe",warning,response,0,0);
        }
    }
}
