using System;

namespace StayDry.Health
{
    /// <summary>Health is the only wetness source; amounts are raw health units, not percentages.</summary>
    public sealed class HealthState : IReadOnlyHealth
    {
        public const double DefaultCapacity=100;
        public HealthState(double capacity=DefaultCapacity)=>Reset(capacity);
        public double Capacity { get; private set; }
        public double Current { get; private set; }
        public double Wetness01=>Math.Max(0,Math.Min(1,1-Current/Capacity));
        public bool IsDepleted=>Current<=0;
        public double Damage(double amount)
        {
            ValidateDamage(amount);
            double previous=Current;Current=Math.Max(0,Current-amount);return previous-Current;
        }
        public double Heal(double amount)
        {
            ValidateDamage(amount);if(IsDepleted)return 0;double previous=Current;Current=Math.Min(Capacity,Current+amount);return Current-previous;
        }
        internal void FanProgress(double progress){ValidateDamage(progress);Capacity=100;Current=100*Math.Min(1,progress);}
        public void Reset(double capacity=DefaultCapacity)
        {
            if(double.IsNaN(capacity)||double.IsInfinity(capacity)||capacity<=0)throw new ArgumentOutOfRangeException(nameof(capacity));
            Capacity=Current=capacity;
        }
        public static void ValidateDamage(double amount)
        {
            if(double.IsNaN(amount)||double.IsInfinity(amount)||amount<0)throw new ArgumentOutOfRangeException(nameof(amount));
        }
    }
}
