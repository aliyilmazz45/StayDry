using System;
namespace StayDry.Economy
{
    public sealed class CoinSequence
    {
        public int Lane {get;private set;}
        public long Id {get;private set;}
        public double Start {get;private set;}
        private readonly double[] positions=new double[7];
        public double End=>Time(6);
        public static CoinSequence Create(long sequence,int seed,double start,Func<double,double> distance)=>Create(sequence,seed,start,distance,-1);
        /// <summary>lane 0..2 overrides the hashed lane (used to place a line in the lane that dodges an announced splash).</summary>
        public static CoinSequence Create(long sequence,int seed,double start,Func<double,double> distance,int lane)
        {
            if(sequence<=0||double.IsNaN(start)||double.IsInfinity(start)||start<0)throw new ArgumentOutOfRangeException();
            if(distance==null)throw new ArgumentNullException(nameof(distance));
            // Stateless reward hash. Never consumes the traffic or Unity random stream.
            uint hash=unchecked((uint)sequence^(uint)(sequence>>32)^(uint)seed^0xA341316Cu);hash^=hash<<13;hash^=hash>>17;hash^=hash<<5;
            var result=new CoinSequence{Id=sequence,Start=start,Lane=lane>=0&&lane<=2?lane:(int)(hash%3)};
            for(int i=0;i<7;i++){double z=distance(result.Time(i));if(double.IsNaN(z)||double.IsInfinity(z)||(i>0&&z<=result.positions[i-1]))throw new ArgumentOutOfRangeException(nameof(distance));result.positions[i]=z;}
            return result;
        }
        private static void Slot(int slot){if(slot<0||slot>=7)throw new ArgumentOutOfRangeException(nameof(slot));}
        public double Time(int slot){Slot(slot);return Start+slot*.45;}
        public double Position(int slot){Slot(slot);return positions[slot];}
        public bool Touches(int slot,double x0,double z0,double x1,double z1,double radius,double laneSpacing=1.1)
        {
            Slot(slot);double dx=x1-x0,dz=z1-z0,length=dx*dx+dz*dz;
            double x=(Lane-1)*laneSpacing,z=positions[slot];double fraction=length<=1e-20?0:Math.Max(0,Math.Min(1,((x-x0)*dx+(z-z0)*dz)/length));
            double rx=x0+fraction*dx-x,rz=z0+fraction*dz-z;return rx*rx+rz*rz<=radius*radius;
        }
    }
}
