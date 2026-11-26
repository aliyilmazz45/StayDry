using System;
namespace StayDry.Health
{
    public sealed class WeatherTimeline
    {
        public const double ExposedLossPerSecond=1;
        public double Now {get;private set;}
        public double LastWetAt {get;private set;}
        public double RainApplied {get;private set;}
        public double Restored {get;private set;}
        public const double DryRecoveryIntervalSeconds=6;
        private double dryRemainder;
        private readonly HealthState health;
        public WeatherTimeline(HealthState health,double now=0){this.health=health??throw new ArgumentNullException(nameof(health));ValidateTime(now);Now=LastWetAt=now;}
        private static void ValidateTime(double time){if(double.IsNaN(time)||double.IsInfinity(time)||time<0)throw new ArgumentOutOfRangeException(nameof(time));}
        private void ValidateNext(double to){ValidateTime(to);if(to<Now)throw new ArgumentOutOfRangeException(nameof(to));}
        public void Advance(double to,bool exposed)
        {
            ValidateNext(to);double duration=to-Now;
            if(exposed)
            {
                double before=health.Current,applied=health.Damage(ExposedLossPerSecond*duration);RainApplied+=applied;
                if(applied>0){LastWetAt=Now+Math.Min(duration,before/ExposedLossPerSecond);dryRemainder=0;}
            }
            else{dryRemainder+=duration;double units=Math.Floor((dryRemainder+1e-9)/DryRecoveryIntervalSeconds);if(units>0){Restored+=health.Heal(units);dryRemainder=Math.Max(0,dryRemainder-units*DryRecoveryIntervalSeconds);}}
            Now=to;
        }
        public double Damage(double amount){double applied=health.Damage(amount);if(applied>0){LastWetAt=Now;dryRemainder=0;}return applied;}
        public void RestartCleanClock(double time){ValidateNext(time);Now=LastWetAt=time;dryRemainder=0;}
        public void SynchronizeWithoutCatchup(double to){ValidateNext(to);if(to>Now){Now=LastWetAt=to;dryRemainder=0;}}
    }
}
