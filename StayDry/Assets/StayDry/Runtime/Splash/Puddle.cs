using System;
using System.Collections.Generic;
namespace StayDry.Splash
{
    public sealed class Puddle
    {
        public string Id { get; }
        public int SourceSide { get; }
        public double CenterZ { get; }
        public double HalfLength { get; }
        public bool Active { get; set; }=true;
        private readonly HashSet<string> emitted=new HashSet<string>();
        public int SeenPassCount=>emitted.Count;
        public void ForgetPass(string id)=>emitted.Remove(id);
        public Puddle(string id,int side,double z,double halfLength=1.5)
        {
            if(string.IsNullOrWhiteSpace(id))throw new ArgumentException(nameof(id));
            SplashRules.ValidateSide(side);SplashRules.Finite(z);SplashRules.Positive(halfLength);
            Id=id;SourceSide=side;CenterZ=z;HalfLength=halfLength;
        }
        public void Reset()=>emitted.Clear();
        public bool TryEmit(string passId,VehicleKind kind,int sourceSide,double fromZ,double toZ,double fromTime,double toTime,out SplashWave wave,double waveSpeed=4,Func<double,double> timeAtPosition=null)
        {
            if(string.IsNullOrWhiteSpace(passId))throw new ArgumentException(nameof(passId));
            SplashRules.ValidateKind(kind);SplashRules.ValidateSide(sourceSide);SplashRules.Finite(fromZ);SplashRules.Finite(toZ);SplashRules.NonNegative(fromTime);SplashRules.NonNegative(toTime);
            if(toTime<fromTime)throw new ArgumentOutOfRangeException(nameof(toTime));
            wave=null;
            if(!Active||sourceSide!=SourceSide||emitted.Contains(passId)||fromZ==toZ||toTime==fromTime)return false;
            double low=CenterZ-HalfLength,high=CenterZ+HalfLength;
            if(Math.Max(fromZ,toZ)<low||Math.Min(fromZ,toZ)>high)return false;
            double entry=fromZ>=low&&fromZ<=high?fromZ:toZ>fromZ?low:high;
            double fraction=(entry-fromZ)/(toZ-fromZ),time=timeAtPosition==null?fromTime+(toTime-fromTime)*fraction:timeAtPosition(entry);
            wave=new SplashWave(Guid.NewGuid().ToString("N"),kind,SourceSide,CenterZ,HalfLength,time,waveSpeed,passId:passId,puddleId:Id);
            emitted.Add(passId);return true;
        }
    }
}
