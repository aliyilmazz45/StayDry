using System;
using StayDry.Run;

namespace StayDry.Runner
{
    /// <summary>Logical metres stay absolute even when the rendered world origin changes.</summary>
    public sealed class RunnerMotion
    {
        private readonly RunnerTuning tuning;
        private bool changingLane;
        private double laneElapsed;
        private int fromLane;
        private readonly bool speedRamp;
        private double elapsed;
        private int? requestedLane;
        public int CurrentLane { get; private set; }
        public int TargetLane { get; private set; }
        public double LaneCoordinate { get; private set; }
        public double X => (LaneCoordinate-1)*tuning.LaneSpacing;
        public double LaneSpacing=>tuning.LaneSpacing;
        public double BaselineDistance { get; private set; }
        public double Offset { get; private set; }
        public double Distance => BaselineDistance+Offset;
        public double FurthestDistance { get; private set; }
        public double ForwardSpeed=>speedRamp?RunSpeedProfiles.Player.Value(elapsed):tuning.ForwardSpeed;
        public double MaximumForwardSpeed=>(speedRamp?RunSpeedProfiles.Player.Maximum:tuning.ForwardSpeed)+tuning.ForwardOffsetSpeed;
        public bool UsesSpeedRamp=>speedRamp;
        public double PredictBaseline(double duration)=>BaselineDistance+(speedRamp?RunSpeedProfiles.Player.Distance(elapsed,elapsed+duration):tuning.ForwardSpeed*duration);
        public double MinimumOffset=>tuning.MinimumOffset;
        public double MaximumOffset=>tuning.MaximumOffset;
        public double LaneChangeSeconds=>tuning.LaneChangeSeconds;

        public RunnerMotion(RunnerTuning tuning,bool speedRamp=false)
        {
            this.speedRamp=speedRamp;
            if(tuning==null)throw new ArgumentNullException(nameof(tuning));
            foreach(double value in new[]{tuning.LaneSpacing,tuning.LaneChangeSeconds,tuning.ForwardSpeed,tuning.BackwardOffsetSpeed,tuning.ForwardOffsetSpeed,tuning.NeutralReturnSpeed,tuning.MaximumOffset,-tuning.MinimumOffset})
                if(!Finite(value)||value<=0)throw new ArgumentOutOfRangeException(nameof(tuning));
            this.tuning=new RunnerTuning{LaneSpacing=tuning.LaneSpacing,LaneChangeSeconds=tuning.LaneChangeSeconds,ForwardSpeed=tuning.ForwardSpeed,MinimumOffset=tuning.MinimumOffset,MaximumOffset=tuning.MaximumOffset,BackwardOffsetSpeed=tuning.BackwardOffsetSpeed,ForwardOffsetSpeed=tuning.ForwardOffsetSpeed,NeutralReturnSpeed=tuning.NeutralReturnSpeed};
            Reset();
        }

        public bool RequestLaneStep(int direction)
        {
            if(direction!=-1&&direction!=1)return false;int target=requestedLane??TargetLane;int next=Math.Max(0,Math.Min(2,target+direction));if(next==target)return false;requestedLane=next;return true;
        }
        public void CancelLaneRequest()=>requestedLane=null;

        public void Reset(int lane=1)
        {
            if(lane<0||lane>2)throw new ArgumentOutOfRangeException(nameof(lane));
            CurrentLane=TargetLane=fromLane=lane;LaneCoordinate=lane;
            BaselineDistance=Offset=FurthestDistance=laneElapsed=elapsed=0;changingLane=false;requestedLane=null;
        }

        public void Advance(double delta,double horizontal,double vertical)
        {
            if(!Finite(delta)||delta<0)throw new ArgumentOutOfRangeException(nameof(delta));
            if(!Finite(horizontal)||!Finite(vertical))throw new ArgumentOutOfRangeException(nameof(horizontal));
            if(delta==0)return;
            double nextBaseline=PredictBaseline(delta);
            if(!Finite(nextBaseline))throw new ArgumentOutOfRangeException(nameof(delta));
            BaselineDistance=nextBaseline;elapsed+=delta;
            double target=vertical<-.35?tuning.MinimumOffset:vertical>.35?tuning.MaximumOffset:0;
            double rate=vertical<-.35?tuning.BackwardOffsetSpeed:vertical>.35?tuning.ForwardOffsetSpeed:tuning.NeutralReturnSpeed;
            Offset=Towards(Offset,target,rate*delta);
            FurthestDistance=Math.Max(FurthestDistance,Math.Max(0,Distance));
            double remaining=delta;
            while(remaining>0)
            {
                if(!changingLane)
                {
                    if(requestedLane==CurrentLane)requestedLane=null;
                    int direction=requestedLane.HasValue?Math.Sign(requestedLane.Value-CurrentLane):horizontal<-.5?-1:horizontal>.5?1:0;
                    TargetLane=Math.Max(0,Math.Min(2,CurrentLane+direction));
                    if(TargetLane==CurrentLane)break;
                    fromLane=CurrentLane;laneElapsed=0;changingLane=true;
                }
                double used=Math.Min(remaining,tuning.LaneChangeSeconds-laneElapsed);
                laneElapsed+=used;remaining-=used;
                LaneCoordinate=fromLane+(TargetLane-fromLane)*laneElapsed/tuning.LaneChangeSeconds;
                if(laneElapsed>=tuning.LaneChangeSeconds-1e-10)
                {
                    CurrentLane=TargetLane;LaneCoordinate=CurrentLane;changingLane=false;
                }
                else break;
            }
        }

        private static double Towards(double value,double target,double amount) => value<target?Math.Min(value+amount,target):Math.Max(value-amount,target);
        private static bool Finite(double value)=>!double.IsNaN(value)&&!double.IsInfinity(value);
    }
}
