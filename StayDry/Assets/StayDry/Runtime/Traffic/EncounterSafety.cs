using System;
using StayDry.Splash;
namespace StayDry.Traffic
{
    public static class EncounterSafety
    {
        /// <summary>Clean time after a wave before the next wave (s22-dense-v1: 1.5s, was 2s).</summary>
        public const double RecoverySeconds=1.5;
        public static EncounterProof Prove(EncounterPlan plan,double baseline,EncounterKinematics k,double previousWaterEnd=double.NegativeInfinity)
        {
            if(plan==null||k==null)throw new ArgumentNullException();SplashRules.Finite(baseline);
            foreach(var x in new[]{k.PlayerSpeed,k.MaximumForwardSpeed,k.LaneChangeSeconds,k.MotorcycleSpeed,k.CarSpeed,k.MinibusSpeed})SplashRules.Positive(x);
            SplashRules.Finite(k.MinimumOffset);SplashRules.Finite(k.MaximumOffset);SplashRules.NonNegative(k.Radius);
            if(k.MinimumOffset>k.MaximumOffset||k.Radius>.4||k.MaximumForwardSpeed<k.PlayerSpeed)throw new ArgumentOutOfRangeException(nameof(k));
            // Over the entire continuous x/offset envelope, the furthest starting x
            // requires at most two adjacent lane changes. The foremost offset and
            // maximum forward offset velocity are the worst warning-distance case.
            double response=.35+2*k.LaneChangeSeconds+.15;
            double warning=Math.Min(plan.LeadSeconds,(plan.StartZ-baseline-k.MaximumOffset-2)/((plan.VehicleCurve==null?plan.VehicleSpeed:plan.VehicleCurve.Maximum)+k.MaximumForwardSpeed));
            if(warning<2.2||warning<response)return new EncounterProof(false,"PreparationEnvelope",warning,response);
            if(plan.WaveAt<6)return new EncounterProof(false,"FirstThreatTooEarly");
            var kind=TrafficRules.Kind(plan.Pattern);
            if(kind==VehicleKind.Minibus&&plan.WaveAt<45)return new EncounterProof(false,"MinibusTooEarly");
            if(plan.WaveAt-previousWaterEnd<RecoverySeconds)return new EncounterProof(false,"BaseDefenseRecovery");
            if(plan.LeaseEndAt>=plan.QuietStart)return new EncounterProof(false,"QuietBoundary");
            // Single motor/car: opposite lane. Pair: middle. Minibus: opposite
            // lane, at most ten raw splash units and .5s ordinary base defense.
            double raw=kind==VehicleKind.Minibus?10:0;
            double coverage=(.6+2*k.Radius)/plan.WaveSpeed;
            if(coverage>.5)return new EncounterProof(false,"OrdinaryHoldCoverage");
            return new EncounterProof(true,"Safe",warning,response,raw,raw==0?0:raw*.3+StayDry.Health.WeatherTimeline.ExposedLossPerSecond*.5);
        }
    }
}
