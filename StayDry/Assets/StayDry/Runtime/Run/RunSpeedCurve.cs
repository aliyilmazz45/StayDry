using System;
using StayDry.Splash;
namespace StayDry.Run
{
    /// <summary>
    /// Stay Dry's measured-in-metres pacing: an 8 s warm-up at 4.5 m/s, then
    /// a 50% linear + 50% smoothstep climb over 172 s
    /// (3 min total) up to a 11.5 m/s (2.55x) top-speed cap, with exact analytical integral.
    /// </summary>
    public sealed class RunSpeedCurve
    {
        public const double RampStart = 8, RampEnd = 180, RampSpan = RampEnd - RampStart;
        public double Start {get;}
        public double Maximum {get;}
        public RunSpeedCurve(double start,double maximum){SplashRules.Positive(start);SplashRules.Positive(maximum);if(maximum<start)throw new ArgumentOutOfRangeException(nameof(maximum));Start=start;Maximum=maximum;}
        public double Value(double time)
        {
            SplashRules.NonNegative(time);
            double u=Math.Max(0,Math.Min(1,(time-RampStart)/RampSpan));
            double f=.5*u+.5*u*u*(3-2*u);
            return Start+(Maximum-Start)*f;
        }
        private static double Area(double time)
        {
            if(time<=RampStart)return 0;
            if(time>=RampEnd)return RampSpan*.5+(time-RampEnd);
            double u=(time-RampStart)/RampSpan;
            return RampSpan*(.25*u*u+.5*u*u*u-.25*u*u*u*u);
        }
        public double Distance(double from,double to){SplashRules.NonNegative(from);SplashRules.NonNegative(to);if(to<from)throw new ArgumentOutOfRangeException(nameof(to));return Start*(to-from)+(Maximum-Start)*(Area(to)-Area(from));}
        public double DurationForDistance(double from,double distance)
        {
            SplashRules.NonNegative(from);SplashRules.NonNegative(distance);
            if(from>=RampEnd)return distance/Maximum;
            if(Start==Maximum||from<RampStart&&distance<=(RampStart-from)*Start)return distance/Start;
            double low=distance/Maximum,high=distance/Start;
            for(int i=0;i<60;i++){double middle=(low+high)*.5;if(Distance(from,from+middle)<distance)low=middle;else high=middle;}return (low+high)*.5;
        }
    }
    public static class RunSpeedProfiles
    {
        public static readonly RunSpeedCurve Player=new RunSpeedCurve(4.5,11.5);
        private static readonly RunSpeedCurve Motorcycle=new RunSpeedCurve(14.5,28),Car=new RunSpeedCurve(12.5,24.5),Minibus=new RunSpeedCurve(11,21.5);
        public static RunSpeedCurve Vehicle(VehicleKind kind){SplashRules.ValidateKind(kind);return kind==VehicleKind.Motorcycle?Motorcycle:kind==VehicleKind.Car?Car:Minibus;}
    }
}
