using System;
namespace StayDry.Run
{
    public readonly struct EntryPose
    {
        public const double Duration=1.8;
        public readonly double Walk01,Canopy01,Door01;
        public readonly bool Finished;
        private EntryPose(double walk,double canopy,double door,bool finished){Walk01=walk;Canopy01=canopy;Door01=door;Finished=finished;}
        private static double Smooth(double t){t=Math.Max(0,Math.Min(1,t));return t*t*(3-2*t);}
        public static EntryPose At(double seconds)
        {
            if(double.IsNaN(seconds)||double.IsInfinity(seconds)||seconds<0)throw new ArgumentOutOfRangeException(nameof(seconds));
            return new EntryPose(Smooth((seconds-.15)/1),Smooth((seconds-1)/.55),Smooth(seconds/.3),seconds>=Duration-1e-9);
        }
    }
}
