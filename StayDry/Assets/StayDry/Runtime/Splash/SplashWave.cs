using System;
namespace StayDry.Splash
{
    public readonly struct WaveHit
    {
        public readonly double Time,X,Z,RawDamage;
        public WaveHit(double time,double x,double z,double damage){Time=time;X=x;Z=z;RawDamage=damage;}
    }
    public sealed class SplashWave
    {
        public string Id { get; }
        public string PassId { get; }
        public string PuddleId { get; }
        public VehicleKind Kind { get; }
        public int SourceSide { get; }
        public double CenterZ { get; }
        public double HalfLength { get; }
        public double EmittedAt { get; }
        public double Speed { get; }
        public double Thickness { get; }
        public double Reach=>SplashRules.LaneWidth*((int)Kind+1);
        public double EndTime=>EmittedAt+(Reach+Thickness)/Speed;
        public bool Consumed { get; private set; }
        public SplashWave(string id,VehicleKind kind,int side,double z,double halfLength,double emittedAt,double speed=4,double thickness=.6,string passId=null,string puddleId=null)
        {
            if(string.IsNullOrWhiteSpace(id))throw new ArgumentException(nameof(id));
            SplashRules.ValidateKind(kind);SplashRules.ValidateSide(side);SplashRules.Finite(z);SplashRules.Positive(halfLength);SplashRules.NonNegative(emittedAt);SplashRules.Positive(speed);SplashRules.Positive(thickness);
            Id=id;PassId=passId;PuddleId=puddleId;Kind=kind;SourceSide=side;CenterZ=z;HalfLength=halfLength;EmittedAt=emittedAt;Speed=speed;Thickness=thickness;
        }
        public bool TryHit(double fromX,double fromZ,double toX,double toZ,double fromTime,double toTime,double radius,out WaveHit hit)
        {
            SplashRules.Finite(fromX);SplashRules.Finite(fromZ);SplashRules.Finite(toX);SplashRules.Finite(toZ);SplashRules.NonNegative(fromTime);SplashRules.NonNegative(toTime);SplashRules.NonNegative(radius);
            if(toTime<fromTime)throw new ArgumentOutOfRangeException(nameof(toTime));
            hit=default;if(Consumed)return false;
            double low=0,high=1;
            double s0=(fromX-SourceSide*SplashRules.WalkHalfWidth)*-SourceSide,s1=(toX-SourceSide*SplashRules.WalkHalfWidth)*-SourceSide;
            // Every inequality shares one normalized time interval: no false spatial union.
            if(!Clip(fromTime,toTime,EmittedAt,EndTime,ref low,ref high)||
               !Clip(fromZ,toZ,CenterZ-HalfLength-radius,CenterZ+HalfLength+radius,ref low,ref high)||
               !Clip(s0,s1,-radius,Reach+radius,ref low,ref high)||
               !Clip(s0-Speed*(fromTime-EmittedAt),s1-Speed*(toTime-EmittedAt),-Thickness-radius,radius,ref low,ref high))return false;
            double x=fromX+(toX-fromX)*low,z=fromZ+(toZ-fromZ)*low,time=fromTime+(toTime-fromTime)*low;
            double raw=SplashRules.Damage(Kind,SourceSide,x,radius);if(raw<=0)return false;
            Consumed=true;hit=new WaveHit(time,x,z,raw);return true;
        }
        private static bool Clip(double from,double to,double min,double max,ref double low,ref double high)
        {
            double delta=to-from;
            if(Math.Abs(delta)<1e-12)return from>=min-1e-9&&from<=max+1e-9;
            double a=(min-from)/delta,b=(max-from)/delta;if(a>b){double temp=a;a=b;b=temp;}
            low=Math.Max(low,a);high=Math.Min(high,b);return low<=high+1e-9;
        }
    }
}
