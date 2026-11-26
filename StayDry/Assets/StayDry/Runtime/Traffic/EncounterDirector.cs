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
        public const string ConfigVersion="s22-dense-v1";
        /// <summary>Seconds from spawn to splash before the water-flight lead. 2026-11-26 user request: denser traffic; EncounterSafety still enforces >=2.2s visible warning.</summary>
        public const double LeadBase=3.15;
        public int Seed {get;}
        public EncounterDirector(int seed)
        {
            Seed=seed;random=unchecked((uint)seed)^0x9E3779B9u;if(random==0)random=1;
            firstSide=Range(0,1)<.5?-1:1;QuietStart=Range(35,45);QuietEnd=QuietStart+Range(3,4);NextAttemptAt=Range(6.5,9)-LeadBase;
        }
        private double Range(double min,double max){random^=random<<13;random^=random>>17;random^=random<<5;return min+(max-min)*(random/4294967296.0);}
        public double NextAttemptAt {get;private set;}
        public double QuietStart {get;private set;}
        public double QuietEnd {get;private set;}
        public int AcceptedCount {get;private set;}
        public int RetainedHistoryCount=>history.Count;
        public string LastReason {get;private set;}="Waiting";
        public int LastAttempts {get;private set;}
        private void AdvanceQuiet(double now){while(now>=QuietEnd){QuietStart+=Range(35,45);QuietEnd=QuietStart+Range(3,4);}}
        public bool IsQuiet(double now){SplashRules.NonNegative(now);AdvanceQuiet(now);return now>=QuietStart&&now<QuietEnd;}
        public bool TryPlan(double now,double baseline,EncounterKinematics k,out EncounterPlan plan)
        {
            SplashRules.NonNegative(now);SplashRules.Finite(baseline);if(k==null)throw new ArgumentNullException(nameof(k));plan=null;AdvanceQuiet(now);
            if(now+1e-9<NextAttemptAt)return false;
            LastAttempts=0;
            if(IsQuiet(now)){NextAttemptAt=QuietEnd;LastReason="Quiet";return false;}
            for(int attempt=0;attempt<12;attempt++)
            {
                LastAttempts++;
                var pattern=AcceptedCount<2?((AcceptedCount==0?firstSide:-firstSide)<0?TrafficPattern.MotorcycleLeft:TrafficPattern.MotorcycleRight):Pick(now+LeadBase);
                if(!HistoryAllows(pattern)){LastReason="RepeatLimit";continue;}
                var candidate=new EncounterPlan(AcceptedCount+1,pattern,now,baseline+k.PredictPlayerDistance(now,LeadBase)+(k.EdgeAligned?1.5:0),k.SpeedFor(pattern),LeadBase-k.FlightLead,QuietStart,k.RampedSpeeds?RunSpeedProfiles.Vehicle(TrafficRules.Kind(pattern)):null,k.WaveSpeed,k.EdgeAligned);
                var proof=EncounterSafety.Prove(candidate,baseline,k,previousWaterEnd);
                if(!proof.Valid)
                {
                    LastReason=proof.Reason;
                    if(proof.Reason=="QuietBoundary"){NextAttemptAt=QuietEnd;return false;}
                    continue;
                }
                plan=candidate;LastReason="Proposed";return true;
            }
            Defer(now,LastReason);return false;
        }
        private bool HistoryAllows(TrafficPattern p)
        {
            int n=history.Count;
            if(n>=2&&history[n-1]==p&&history[n-2]==p)return false;
            if(TrafficRules.Kind(p)==VehicleKind.Minibus)for(int i=Math.Max(0,n-2);i<n;i++)if(TrafficRules.Kind(history[i])==VehicleKind.Minibus)return false;
            foreach(var side in new[]{RoadMask.Left,RoadMask.Right})
            {
                if((TrafficRules.Vehicles(p)&side)==0)continue;int streak=0;
                for(int i=n-1;i>=0&&(TrafficRules.Vehicles(history[i])&side)!=0;i--)streak++;
                if(streak>=3)return false;
            }
            return true;
        }
        private TrafficPattern Pick(double time)
        {
            int total=0;for(int i=0;i<7;i++)total+=Weight((TrafficPattern)i,time);double pick=Range(0,total);
            for(int i=0;i<7;i++){pick-=Weight((TrafficPattern)i,time);if(pick<0)return (TrafficPattern)i;}return TrafficPattern.MotorcycleRight;
        }
        public void Commit(EncounterPlan plan)
        {
            if(plan==null||plan.Index!=AcceptedCount+1)throw new InvalidOperationException("Commit only a fresh successful encounter");
            AcceptedCount++;if(history.Count==3)history.RemoveAt(0);history.Add(plan.Pattern);previousWaterEnd=plan.WaterEndAt;previousLeaseEnd=plan.LeaseEndAt;LastReason="Accepted";
            NextAttemptAt=plan.WaveAt+Range(plan.WaveAt<45?2.8:plan.WaveAt<90?2.2:1.8,plan.WaveAt<45?3.6:plan.WaveAt<90?2.9:2.4)-plan.LeadSeconds;
        }
        public void PostponeUntil(double earliest){SplashRules.NonNegative(earliest);NextAttemptAt=Math.Max(NextAttemptAt,earliest);}
        public void Defer(double now,string reason)
        {
            SplashRules.NonNegative(now);
            // The traffic owner remains the gate. Retry just after the known lease
            // instead of adding a full second to a shorter target interval.
            // s22: while only the previous vehicle (not its water) occupies a road, re-roll shortly so an opposite-road motorcycle can follow.
            NextAttemptAt=reason=="RoadsBusy"?(previousLeaseEnd>now?(previousWaterEnd>now?Math.Min(previousWaterEnd,previousLeaseEnd)+1e-7:Math.Min(now+.25,previousLeaseEnd+1e-7)):now+.1):now+1;
            LastReason=reason;
        }
        public static int Weight(TrafficPattern pattern,double time)
        {
            TrafficRules.Validate(pattern);SplashRules.NonNegative(time);var kind=TrafficRules.Kind(pattern);
            if(time<15)return pattern==TrafficPattern.MotorcyclePair||kind!=VehicleKind.Motorcycle?0:1;
            if(time<45)return pattern==TrafficPattern.MotorcyclePair?2:kind==VehicleKind.Motorcycle?2:kind==VehicleKind.Car?2:0;
            if(time<90)return pattern==TrafficPattern.MotorcyclePair?3:kind==VehicleKind.Motorcycle?2:kind==VehicleKind.Car?3:2;
            return pattern==TrafficPattern.MotorcyclePair?4:kind==VehicleKind.Motorcycle?2:kind==VehicleKind.Car?4:3;
        }
    }
}

