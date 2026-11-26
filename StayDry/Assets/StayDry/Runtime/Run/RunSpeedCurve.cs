using System;
using StayDry.Splash;
namespace StayDry.Run
{
    public sealed class RunSpeedCurve
    {
        public double Start {get;}
        public double Maximum {get;}
        public RunSpeedCurve(double start,double maximum){SplashRules.Positive(start);SplashRules.Positive(maximum);if(maximum<start)throw new ArgumentOutOfRangeException(nameof(maximum));Start=start;Maximum=maximum;}
        public double Value(double time){SplashRules.NonNegative(time);double u=Math.Max(0,Math.Min(1,(time-15)/165));return Start+(Maximum-Start)*u*u*(3-2*u);}
        private static double Area(double time)
        {
            if(time<=15)return 0;if(time>=180)return 82.5+time-180;double u=(time-15)/165;return 165*(u*u*u-.5*u*u*u*u);
        }
        public double Distance(double from,double to){SplashRules.NonNegative(from);SplashRules.NonNegative(to);if(to<from)throw new ArgumentOutOfRangeException(nameof(to));return Start*(to-from)+(Maximum-Start)*(Area(to)-Area(from));}
        public double DurationForDistance(double from,double distance)
        {
            SplashRules.NonNegative(from);SplashRules.NonNegative(distance);double low=distance/Maximum,high=distance/Start;
            for(int i=0;i<60;i++){double middle=(low+high)*.5;if(Distance(from,from+middle)<distance)low=middle;else high=middle;}return (low+high)*.5;
        }
    }
    public static class RunSpeedProfiles
    {
        public static readonly RunSpeedCurve Player=new RunSpeedCurve(3,4.5);
        private static readonly RunSpeedCurve Motorcycle=new RunSpeedCurve(14,18),Car=new RunSpeedCurve(12,16),Minibus=new RunSpeedCurve(10,14);
        public static RunSpeedCurve Vehicle(VehicleKind kind){SplashRules.ValidateKind(kind);return kind==VehicleKind.Motorcycle?Motorcycle:kind==VehicleKind.Car?Car:Minibus;}
    }
}
