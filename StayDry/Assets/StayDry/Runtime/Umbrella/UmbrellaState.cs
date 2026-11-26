using System;

namespace StayDry.Umbrella
{
    /// <summary>One timed umbrella authority, independent of input devices, visuals and health.</summary>
    public sealed class UmbrellaState : IReadOnlyUmbrella
    {
        public const double MaximumHoldSeconds=5;
        private int inputSide;
        private bool gestureBudget;
        private double cooldownReduction;
        public UmbrellaPhase Phase { get; private set; }
        public int EffectiveSide=>Phase==UmbrellaPhase.HeldLeft?-1:Phase==UmbrellaPhase.HeldRight?1:0;
        public double UsedSeconds { get; private set; }
        public double RemainingHoldSeconds=>Math.Max(0,MaximumHoldSeconds-UsedSeconds);
        public double CooldownRemaining { get; private set; }
        public bool RequiresNeutral { get; private set; }
        public bool BlocksRain=>EffectiveSide==0;
        public double SideProtection { get; private set; }=.7;

        public void SetInput(int side,bool heldGesture=false)
        {
            ValidateSide(side,true);inputSide=side;
            if(Phase==UmbrellaPhase.Cooldown)return;
            if(side==0)
            {
                if(heldGesture&&(EffectiveSide!=0||gestureBudget)){gestureBudget=true;Phase=UmbrellaPhase.Overhead;return;}
                if(EffectiveSide!=0||gestureBudget)EndHold();
                else RequiresNeutral=false;
                return;
            }
            if(RequiresNeutral)return;
            if(EffectiveSide==0&&!gestureBudget)UsedSeconds=0;
            gestureBudget=heldGesture||gestureBudget;
            Phase=side<0?UmbrellaPhase.HeldLeft:UmbrellaPhase.HeldRight;
        }

        public void Advance(double seconds)
        {
            ValidateNonNegative(seconds,nameof(seconds));
            if(EffectiveSide!=0)
            {
                double consumed=Math.Min(seconds,RemainingHoldSeconds);
                UsedSeconds+=consumed;seconds-=consumed;
                // Repeated small steps can sum to 4.99999999999999. Do not
                // grant an extra rendered frame beyond the five-second budget.
                if(UsedSeconds>=MaximumHoldSeconds-1e-9){UsedSeconds=MaximumHoldSeconds;EndHold();}
            }
            if(Phase!=UmbrellaPhase.Cooldown)return;
            CooldownRemaining=Math.Max(0,CooldownRemaining-seconds);
            if(CooldownRemaining>1e-9)return;
            CooldownRemaining=0;Phase=UmbrellaPhase.Overhead;RequiresNeutral=inputSide!=0;
        }

        /// <summary>Loss of control cancels the hold, but never grants a free cooldown reset.</summary>
        public void Interrupt()
        {
            inputSide=0;
            if(EffectiveSide!=0||gestureBudget)EndHold();
            else if(Phase==UmbrellaPhase.Overhead)RequiresNeutral=false;
        }

        public void Reset(double protection=.7,double reduction=0)
        {
            ValidateUnit(protection,nameof(protection));ValidateUnit(reduction,nameof(reduction));
            SideProtection=protection;cooldownReduction=reduction;
            inputSide=0;gestureBudget=false;UsedSeconds=CooldownRemaining=0;RequiresNeutral=false;Phase=UmbrellaPhase.Overhead;
        }

        public double SplashMultiplier(int sourceSide)
        {
            ValidateSide(sourceSide,false);
            return EffectiveSide==sourceSide?1-SideProtection:1;
        }

        public static double CooldownFor(double used,double reduction=0)
        {
            ValidateNonNegative(used,nameof(used));ValidateUnit(reduction,nameof(reduction));
            return Math.Max(.8,Math.Min(4.5,.5+.8*Math.Min(MaximumHoldSeconds,used)))*(1-reduction);
        }
        private void EndHold(){gestureBudget=false;Phase=UmbrellaPhase.Cooldown;CooldownRemaining=CooldownFor(UsedSeconds,cooldownReduction);RequiresNeutral=true;}
        private static void ValidateSide(int value,bool allowZero)
        {
            if(value < -1||value>1||(!allowZero&&value==0))throw new ArgumentOutOfRangeException(nameof(value));
        }
        private static void ValidateNonNegative(double value,string name)
        {
            if(double.IsNaN(value)||double.IsInfinity(value)||value<0)throw new ArgumentOutOfRangeException(name);
        }
        private static void ValidateUnit(double value,string name){ValidateNonNegative(value,name);if(value>1)throw new ArgumentOutOfRangeException(name);}
    }
}
