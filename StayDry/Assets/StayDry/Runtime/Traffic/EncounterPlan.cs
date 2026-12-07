using System;
using StayDry.Run;
namespace StayDry.Traffic
{
    public sealed class EncounterKinematics
    {
        public double PlayerSpeed=3,MaximumForwardSpeed=6.5,MinimumOffset=-1.5,MaximumOffset=1,Radius=.22,LaneChangeSeconds=.28;
        public double MotorcycleSpeed=14,CarSpeed=12,MinibusSpeed=10;
        public bool RampedSpeeds;
        public bool EdgeAligned;
        public bool CompensateWaterFlight;
        public double FlightLead=>CompensateWaterFlight?Math.Min(.2,1.0/WaveSpeed):0;
        public double WaveSpeed=4;
        public double PredictPlayerDistance(double now,double duration)=>RampedSpeeds?RunSpeedProfiles.Player.Distance(now,now+duration):PlayerSpeed*duration;
        public double SpeedFor(TrafficPattern pattern)=>TrafficRules.Kind(pattern)==StayDry.Splash.VehicleKind.Motorcycle?MotorcycleSpeed:TrafficRules.Kind(pattern)==StayDry.Splash.VehicleKind.Car?CarSpeed:MinibusSpeed;
    }
    public sealed class EncounterPlan
    {
        public readonly long Index;
        public readonly TrafficPattern Pattern;
        public readonly double SpawnAt,WaveAt,CrossingZ,VehicleSpeed,LeadSeconds,StartZ,WaterEndAt,LeaseEndAt,QuietStart;
        public readonly RunSpeedCurve VehicleCurve;
        public readonly double WaveSpeed;
        public readonly double FrontOffset;
        public int RoadLane=>TrafficRules.RoadLane(Pattern);
        public EncounterPlan(long index,TrafficPattern pattern,double spawnAt,double crossingZ,double vehicleSpeed,double leadSeconds,double quietStart=double.PositiveInfinity,RunSpeedCurve speedCurve=null,double waveSpeed=4,bool edgeAligned=false)
        {
            VehicleCurve=speedCurve;WaveSpeed=waveSpeed;FrontOffset=edgeAligned?TrafficRules.FrontOffset(TrafficRules.Kind(pattern)):0;
            Index=index;Pattern=pattern;SpawnAt=spawnAt;CrossingZ=crossingZ;VehicleSpeed=vehicleSpeed;LeadSeconds=leadSeconds;WaveAt=spawnAt+leadSeconds;StartZ=crossingZ+1.5+FrontOffset+(speedCurve==null?vehicleSpeed*leadSeconds:speedCurve.Distance(spawnAt,WaveAt));QuietStart=quietStart;
            WaterEndAt=WaveAt+(StayDry.Splash.SplashRules.WalkwayReach(TrafficRules.Kind(pattern))+.6)/waveSpeed;
            LeaseEndAt=Math.Max(WaterEndAt,spawnAt+(speedCurve==null?(StartZ-crossingZ+6)/vehicleSpeed:speedCurve.DurationForDistance(spawnAt,StartZ-crossingZ+6)));
        }
    }
    public readonly struct EncounterProof
    {
        public readonly bool Valid;
        public readonly string Reason;
        public readonly double WarningSeconds,ResponseSeconds,MaximumRouteRawDamage,BaseDefenseLossBudget;
        public EncounterProof(bool valid,string reason,double warning=0,double response=0,double raw=0,double budget=0){Valid=valid;Reason=reason;WarningSeconds=warning;ResponseSeconds=response;MaximumRouteRawDamage=raw;BaseDefenseLossBudget=budget;}
    }
}
