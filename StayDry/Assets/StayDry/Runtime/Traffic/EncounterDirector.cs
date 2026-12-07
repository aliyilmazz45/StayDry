using System;
using System.Collections.Generic;
using StayDry.Splash;
using StayDry.Run;
namespace StayDry.Traffic
{
    public sealed class EncounterDirector
    {
        private uint random;
        private readonly List<TrafficPattern> history=new List<TrafficPattern>(3);
        private readonly int firstSide;
        private double previousWaterEnd=double.NegativeInfinity;
        private double previousLeaseEnd=double.NegativeInfinity;
        private double nextBreatherAt=42;
        public const string ConfigVersion="gemini-arcade-v4";
        private static readonly (double time, double min, double max)[] ContinuousCadence =
        {
            (12, 1.95, 2.50), (45, 1.50, 2.00), (90, 1.18, 1.60),
            (145, .96, 1.30), (180, .82, 1.12)
        };
        /// <summary>Seconds from spawn to splash before the water-flight lead. Pipelined look-ahead lets 2-3 puddles and approaching vehicles stay visible simultaneously while keeping >=2.2s visible warning.</summary>
        public const double LeadBase=3.05;
        public int Seed {get;}
        public bool ContinuousFlow {get;}
        public EncounterDirector(int seed,bool continuousFlow=false)
        {
            Seed=seed;ContinuousFlow=continuousFlow;random=unchecked((uint)seed)^0x9E3779B9u;if(random==0)random=1;
            firstSide=Range(0,1)<.5?-1:1;
            if(continuousFlow){QuietStart=double.PositiveInfinity;QuietEnd=double.PositiveInfinity;nextBreatherAt=Range(38,48);}
            else {QuietStart=Range(35,45);QuietEnd=QuietStart+Range(3,4);}
            NextAttemptAt=Range(4.8,5.8)-LeadBase;
        }
        private double Range(double min,double max){random^=random<<13;random^=random>>17;random^=random<<5;return min+(max-min)*(random/4294967296.0);}
        public double NextAttemptAt {get;private set;}
        public double QuietStart {get;private set;}
        public double QuietEnd {get;private set;}
        public int AcceptedCount {get;private set;}
        public int RetainedHistoryCount=>history.Count;
        public string LastReason {get;private set;}="Waiting";
        public int LastAttempts {get;private set;}
        private void AdvanceQuiet(double now){if(ContinuousFlow)return;while(now>=QuietEnd){QuietStart+=Range(35,45);QuietEnd=QuietStart+Range(3,4);}}
        public bool IsQuiet(double now){SplashRules.NonNegative(now);if(ContinuousFlow)return false;AdvanceQuiet(now);return now>=QuietStart&&now<QuietEnd;}
        public bool TryPlan(double now,double baseline,EncounterKinematics k,out EncounterPlan plan)
        {
            SplashRules.NonNegative(now);SplashRules.Finite(baseline);if(k==null)throw new ArgumentNullException(nameof(k));plan=null;AdvanceQuiet(now);
            if(now+1e-9<NextAttemptAt)return false;
            LastAttempts=0;
            if(IsQuiet(now)){NextAttemptAt=QuietEnd;LastReason="Quiet";return false;}
            bool sawQuietBoundary=false;
            for(int attempt=0;attempt<12;attempt++)
            {
                LastAttempts++;
                double pickTime=now+LeadBase-(ContinuousFlow?k.FlightLead:0);
                var pattern=AcceptedCount<2?((AcceptedCount==0?firstSide:-firstSide)<0?TrafficPattern.MotorcycleLeft:TrafficPattern.MotorcycleRight):Pick(pickTime);
                if(!HistoryAllows(pattern)){LastReason="RepeatLimit";continue;}
                var candidate=new EncounterPlan(AcceptedCount+1,pattern,now,baseline+k.PredictPlayerDistance(now,LeadBase)+(k.EdgeAligned?1.5:0),k.SpeedFor(pattern),LeadBase-k.FlightLead,QuietStart,k.RampedSpeeds?RunSpeedProfiles.Vehicle(TrafficRules.Kind(pattern)):null,k.WaveSpeed,k.EdgeAligned);
                var proof=EncounterSafety.Prove(candidate,baseline,k,previousWaterEnd);
                if(!proof.Valid)
                {
                    LastReason=proof.Reason;
                    if(proof.Reason=="QuietBoundary")sawQuietBoundary=true;
                    continue;
                }
                plan=candidate;LastReason="Proposed";return true;
            }
            if(sawQuietBoundary&&!ContinuousFlow){NextAttemptAt=QuietEnd;LastReason="QuietBoundary";return false;}
            Defer(now,LastReason);return false;
        }
        private bool HistoryAllows(TrafficPattern p)
        {
            int n=history.Count;
            if(n>=2&&history[n-1]==p&&history[n-2]==p)return false;
            if(TrafficRules.Kind(p)==VehicleKind.Minibus)for(int i=Math.Max(0,n-2);i<n;i++)if(TrafficRules.Kind(history[i])==VehicleKind.Minibus)return false;
            for(int sideIdx=0;sideIdx<2;sideIdx++)
            {
                var side=sideIdx==0?RoadMask.Left:RoadMask.Right;
                if((TrafficRules.Vehicles(p)&side)==0)continue;int streak=0;
                for(int i=n-1;i>=0&&(TrafficRules.Vehicles(history[i])&side)!=0;i--)streak++;
                if(streak>=3)return false;
            }
            return true;
        }
        private TrafficPattern Pick(double time)
        {
            Span<int> weights=stackalloc int[7];
            int total=0;
            for(int i=0;i<weights.Length;i++)
            {
                var pattern=(TrafficPattern)i;
                int weight=ContinuousFlow&&!HistoryAllows(pattern)?0:Weight(pattern,time);
                weights[i]=weight;total+=weight;
            }
            double pick=Range(0,total);
            for(int i=0;i<weights.Length;i++){pick-=weights[i];if(pick<0)return (TrafficPattern)i;}
            return TrafficPattern.MotorcycleRight;
        }
        public void Commit(EncounterPlan plan)
        {
            if(plan==null||plan.Index!=AcceptedCount+1)throw new InvalidOperationException("Commit only a fresh successful encounter");
            AcceptedCount++;if(history.Count==3)history.RemoveAt(0);history.Add(plan.Pattern);previousWaterEnd=plan.WaterEndAt;previousLeaseEnd=plan.LeaseEndAt;LastReason="Accepted";
            var (minGap,maxGap)=ContinuousFlow?ContinuousGapAt(plan.WaveAt):LegacyGapAt(plan.WaveAt);
            double gap=Range(minGap,maxGap);
            // Keep a short breather about every 40s while the next hazard remains visible.
            if(ContinuousFlow&&plan.WaveAt>=nextBreatherAt){gap=Range(2.40,2.75);nextBreatherAt=plan.WaveAt+Range(38,48);}
            double desiredWave=Math.Max(plan.WaveAt+gap,plan.WaterEndAt+EncounterSafety.RecoverySeconds+.02);
            NextAttemptAt=Math.Max(plan.SpawnAt+.30,desiredWave-plan.LeadSeconds);
        }
        public static (double min, double max) ContinuousGapAt(double time)
        {
            SplashRules.NonNegative(time);
            var from=ContinuousCadence[0];
            if(time<=from.time)return (from.min,from.max);
            for(int i=1;i<ContinuousCadence.Length;i++)
            {
                var to=ContinuousCadence[i];
                if(time<=to.time)
                {
                    double fraction=(time-from.time)/(to.time-from.time);
                    return (from.min+(to.min-from.min)*fraction,from.max+(to.max-from.max)*fraction);
                }
                from=to;
            }
            return (from.min,from.max);
        }
        private static (double min, double max) LegacyGapAt(double time)
        {
            if(time<20)return (1.95,2.50);
            if(time<55)return (1.50,2.00);
            if(time<110)return (1.18,1.60);
            return time<165?(.96,1.30):(.82,1.12);
        }
        public void PostponeUntil(double earliest){SplashRules.NonNegative(earliest);NextAttemptAt=Math.Max(NextAttemptAt,earliest);}
        public void Defer(double now,string reason)
        {
            SplashRules.NonNegative(now);
            // Retry right after the known lease in strict road-lock mode, or briskly in pipelined lane mode.
            if(reason=="RoadsBusy")
                NextAttemptAt=previousLeaseEnd>now?(previousWaterEnd>now?Math.Min(previousWaterEnd,previousLeaseEnd)+1e-7:Math.Min(now+.25,previousLeaseEnd+1e-7)):now+.1;
            else if(reason=="LaneSpacing"||reason=="PuddleOverlap"||reason=="TrafficRejected")
                NextAttemptAt=now+.20;
            else
                NextAttemptAt=now+.35;
            LastReason=reason;
        }
        public static int Weight(TrafficPattern pattern,double time)
        {
            TrafficRules.Validate(pattern);SplashRules.NonNegative(time);var kind=TrafficRules.Kind(pattern);
            if(time<12)return pattern==TrafficPattern.MotorcyclePair||kind!=VehicleKind.Motorcycle?0:1;
            if(time<30)return pattern==TrafficPattern.MotorcyclePair?2:kind==VehicleKind.Motorcycle?2:kind==VehicleKind.Car?2:0;
            if(time<75)return pattern==TrafficPattern.MotorcyclePair?3:kind==VehicleKind.Motorcycle?2:kind==VehicleKind.Car?3:2;
            return pattern==TrafficPattern.MotorcyclePair?4:kind==VehicleKind.Motorcycle?1:kind==VehicleKind.Car?4:3;
        }
    }
}

