using System;
using System.Collections.Generic;
using StayDry.Splash;
namespace StayDry.Traffic
{
    [System.Flags] public enum RoadMask { None=0,Left=1,Right=2,Both=3 }
    public enum TrafficPattern { MotorcycleLeft,MotorcycleRight,CarLeft,CarRight,MinibusLeft,MinibusRight,MotorcyclePair }
    public interface IReadOnlyTrafficReservations {RoadMask Roads{get;} int Count{get;} double Now{get;} bool Contains(string id);}
    public static class TrafficRules
    {
        public static void Validate(TrafficPattern p){if(p<TrafficPattern.MotorcycleLeft||p>TrafficPattern.MotorcyclePair)throw new ArgumentOutOfRangeException(nameof(p));}
        public static double FrontOffset(VehicleKind kind)=>kind==VehicleKind.Motorcycle?1.04:kind==VehicleKind.Car?1.83:2.31;
        public static VehicleKind Kind(TrafficPattern p){Validate(p);return p==TrafficPattern.CarLeft||p==TrafficPattern.CarRight?VehicleKind.Car:p==TrafficPattern.MinibusLeft||p==TrafficPattern.MinibusRight?VehicleKind.Minibus:VehicleKind.Motorcycle;}
        public static int Side(TrafficPattern p){Validate(p);return p==TrafficPattern.MotorcyclePair?0:((int)p%2==0?-1:1);}
        public static RoadMask Vehicles(TrafficPattern p){int side=Side(p);return side==0?RoadMask.Both:side<0?RoadMask.Left:RoadMask.Right;}
        public static RoadMask Required(TrafficPattern p)=>Kind(p)==VehicleKind.Motorcycle?Vehicles(p):RoadMask.Both;
        /// <summary>0 = inner (curb-side) road lane for motorcycles and cars; 1 = outer ("en sol"/"en sağ") lane for minibuses.</summary>
        public static int RoadLane(VehicleKind kind){SplashRules.ValidateKind(kind);return kind==VehicleKind.Minibus?1:0;}
        public static int RoadLane(TrafficPattern p)=>RoadLane(Kind(p));
        /// <summary>3-bit mask of walking lanes (bit 0=left, bit 1=middle, bit 2=right) that receive zero splash damage.</summary>
        public static int SafeLaneMask(TrafficPattern p)
        {
            Validate(p);
            switch(p)
            {
                case TrafficPattern.MotorcycleLeft: return 0b110;
                case TrafficPattern.MotorcycleRight: return 0b011;
                case TrafficPattern.MotorcyclePair: return 0b010;
                case TrafficPattern.CarLeft:
                case TrafficPattern.MinibusLeft: return 0b100;
                default: return 0b001;
            }
        }
        public static bool HasSafeLane(int mask)=>(mask&7)!=0;
    }
    public sealed class TrafficReservations : IReadOnlyTrafficReservations
    {
        private sealed class Lease {public RoadMask Required,Vehicles;public double WaveEnd=double.NegativeInfinity;}
        private readonly Dictionary<string,Lease> leases=new Dictionary<string,Lease>();
        private readonly HashSet<string> issued=new HashSet<string>();
        private readonly List<string> expired=new List<string>();
        public RoadMask Roads {get{RoadMask result=RoadMask.None;foreach(var lease in leases.Values)result|=lease.Required;return result;}}
        public int Count=>leases.Count;
        public double Now {get;private set;}
        public int RememberedGenericTokens=>issued.Count;
        private long highestSequence;
        private string runKey="";
        public bool TryReserveSequential(long sequence,TrafficPattern pattern,out string id)
        {
            if(sequence<=0)throw new ArgumentOutOfRangeException(nameof(sequence));TrafficRules.Validate(pattern);id=runKey+"#"+sequence;
            var mask=TrafficRules.Required(pattern);if(sequence<=highestSequence||(Roads&mask)!=0)return false;
            leases.Add(id,new Lease{Required=mask,Vehicles=TrafficRules.Vehicles(pattern)});highestSequence=sequence;return true;
        }
        public void Reset(string key){Reset();runKey=key??"";}
        public bool TryReserve(string id,TrafficPattern pattern)
        {
            if(string.IsNullOrWhiteSpace(id))throw new ArgumentException(nameof(id));TrafficRules.Validate(pattern);
            var mask=TrafficRules.Required(pattern);if(issued.Contains(id)||(Roads&mask)!=0)return false;
            leases.Add(id,new Lease{Required=mask,Vehicles=TrafficRules.Vehicles(pattern)});issued.Add(id);return true;
        }
        public bool Contains(string id)=>id!=null&&leases.ContainsKey(id);
        public bool VehicleExited(string id,int side)
        {
            if(side!=-1&&side!=1)throw new ArgumentOutOfRangeException(nameof(side));
            if(id==null||!leases.TryGetValue(id,out var lease))return false;
            var mask=side<0?RoadMask.Left:RoadMask.Right;if((lease.Vehicles&mask)==0)return false;lease.Vehicles&=~mask;return true;
        }
        public bool ObserveWaveEnd(string id,double end)
        {
            SplashRules.NonNegative(end);if(id==null||!leases.TryGetValue(id,out var lease))return false;
            lease.WaveEnd=Math.Max(lease.WaveEnd,end);return true;
        }
        public void Advance(double time)
        {
            SplashRules.NonNegative(time);if(time<Now)throw new ArgumentOutOfRangeException(nameof(time));Now=time;expired.Clear();
            foreach(var item in leases)if(item.Value.Vehicles==RoadMask.None&&time>item.Value.WaveEnd)expired.Add(item.Key);
            foreach(var id in expired)leases.Remove(id);
        }
        public void ClearLeases(){leases.Clear();expired.Clear();}
        public void Reset(){leases.Clear();issued.Clear();expired.Clear();Now=0;highestSequence=0;runKey="";}
    }
}
