using System;
using StayDry.Splash;
using StayDry.Run;
namespace StayDry.Traffic
{
    public sealed class TrafficPass
    {
        public string Id {get;}
        public string GroupId {get;}
        public VehicleKind Kind {get;}
        public int Side {get;}
        public int RoadLane {get;}
        public bool EmitsSplash {get;}
        public double StartAt {get;}
        public double StartZ {get;}
        public double EndZ {get;}
        public double Speed {get;}
        public double EndAt {get;}
        private readonly RunSpeedCurve speedCurve;
        public TrafficPass(string id,string group,VehicleKind kind,int side,double startAt,double startZ,double endZ,double speed,RunSpeedCurve speedCurve=null,int roadLane=-1,bool emitsSplash=true)
        {
            if(string.IsNullOrWhiteSpace(id)||string.IsNullOrWhiteSpace(group))throw new ArgumentException("Pass/group IDs required");
            SplashRules.ValidateKind(kind);SplashRules.ValidateSide(side);SplashRules.NonNegative(startAt);SplashRules.Finite(startZ);SplashRules.Finite(endZ);SplashRules.Positive(speed);
            int resolvedLane=roadLane<0?TrafficRules.RoadLane(kind):roadLane;
            if(resolvedLane<0||resolvedLane>1)throw new ArgumentOutOfRangeException(nameof(roadLane));
            this.speedCurve=speedCurve;double duration=speedCurve==null?(startZ-endZ)/speed:speedCurve.DurationForDistance(startAt,startZ-endZ);if(duration<=0||double.IsInfinity(duration)||double.IsNaN(duration)||double.IsInfinity(startAt+duration))throw new ArgumentOutOfRangeException(nameof(endZ));
            Id=id;GroupId=group;Kind=kind;Side=side;RoadLane=resolvedLane;EmitsSplash=emitsSplash;StartAt=startAt;StartZ=startZ;EndZ=endZ;Speed=speed;EndAt=startAt+duration;
        }
        public double TimeAtPosition(double z){SplashRules.Finite(z);if(z>StartZ||z<EndZ)throw new ArgumentOutOfRangeException(nameof(z));return StartAt+(speedCurve==null?(StartZ-z)/Speed:speedCurve.DurationForDistance(StartAt,StartZ-z));}
        public double SpeedAt(double time)=>speedCurve==null?Speed:speedCurve.Value(time);
        public double PositionAt(double time){SplashRules.NonNegative(time);return time<=StartAt?StartZ:time>=EndAt?EndZ:StartZ-(speedCurve==null?Speed*(time-StartAt):speedCurve.Distance(StartAt,time));}
        public bool Segment(double from,double to,out double fromZ,out double toZ,out double clippedFrom,out double clippedTo)
        {
            SplashRules.NonNegative(from);SplashRules.NonNegative(to);if(to<from)throw new ArgumentOutOfRangeException(nameof(to));
            clippedFrom=Math.Max(from,StartAt);clippedTo=Math.Min(to,EndAt);fromZ=toZ=0;if(clippedTo<=clippedFrom)return false;
            fromZ=PositionAt(clippedFrom);toZ=PositionAt(clippedTo);return true;
        }
    }
}
