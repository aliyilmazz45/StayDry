using System;
namespace StayDry.World
{
    public readonly struct StreamWindow
    {
        public readonly long First,Last;
        public int Count=>(int)(Last-First+1);
        public StreamWindow(long first,long last){First=first;Last=last;}
        public static StreamWindow Around(double anchor,double length,double behind,double ahead)
        {
            if(double.IsNaN(anchor)||double.IsInfinity(anchor)||double.IsNaN(length)||double.IsInfinity(length)||double.IsNaN(behind)||double.IsInfinity(behind)||double.IsNaN(ahead)||double.IsInfinity(ahead))throw new ArgumentOutOfRangeException(nameof(anchor));
            if(length<=0||behind<0||ahead<0)throw new ArgumentOutOfRangeException(nameof(length));
            double first=Math.Floor((anchor-behind)/length),last=Math.Floor((anchor+ahead)/length);
            if(first<long.MinValue||last>=long.MaxValue||last-first>=int.MaxValue)throw new ArgumentOutOfRangeException(nameof(anchor));
            return new StreamWindow((long)first,(long)last);
        }
        public static bool IsWet(long zone,int seed)=>zone>=0&&(zone<8?(zone==2||zone==5||zone==7):(zone%3+((long)seed%3+3)%3)%3==0);
        public static string PuddleId(Guid run,long zone,int side){if(side!=-1&&side!=1)throw new ArgumentOutOfRangeException(nameof(side));return run.ToString("N")+":"+zone+":"+side;}
    }
}
