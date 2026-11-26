using System;
using System.Collections.Generic;
using UnityEngine;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Splash;
namespace StayDry.Traffic
{
    [DisallowMultipleComponent]
    public sealed class TrafficController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunnerController runner;
        [SerializeField] private SplashWorldController splash;
        [SerializeField] private TrafficVehicleView motorcyclePrefab,carPrefab,minibusPrefab;
        [SerializeField] private double motorcycleSpeed=14,carSpeed=12,minibusSpeed=10;
        [SerializeField] private double minimumWarningSeconds=2.2,maximumPlayerSpeedForWarning=6.5;
        [SerializeField] private double retirementBehindCrossing=6;
        private readonly TrafficReservations reservations=new TrafficReservations();
        private readonly List<TrafficPass> passes=new List<TrafficPass>();
        private readonly Dictionary<string,TrafficVehicleView> views=new Dictionary<string,TrafficVehicleView>();
        private readonly Dictionary<string,string> groupByPass=new Dictionary<string,string>();
        private readonly List<string> closed=new List<string>();
        private bool initialized;
        [SerializeField] private StayDry.World.EndlessWorldController terrain;
        private StayDry.World.PrefabPool viewPool;
        private long sequence;
        [SerializeField] private bool useSpeedRamp;
        [SerializeField] private bool edgeAligned;
        public bool EdgeAligned=>edgeAligned;
        [SerializeField] private bool compensateWaterFlight;
        public bool CompensateWaterFlight=>compensateWaterFlight;
        public double FlightLead=>compensateWaterFlight?Math.Min(.2,SplashRules.WalkHalfWidth/WaveSpeed):0;
        public bool UsesSpeedRamp=>useSpeedRamp;
        public double WaveSpeed=>splash==null?4:splash.WaveSpeed;
        public int PooledVehicleObjects=>viewPool==null?0:viewPool.CreatedCount;
        public int RememberedRuntimeTokens=>reservations.RememberedGenericTokens;
        public long LastIssuedSequence=>sequence;
        public IReadOnlyTrafficReservations State=>reservations;
        public Guid RunId {get;private set;}
        public int ActiveVehicleCount=>passes.Count;
        public int SpawnedGroups {get;private set;}
        public int RejectedRequests {get;private set;}
        public double ActiveSeconds=>session==null?0:session.Session.ActiveSeconds;
        public double OriginDistance=>runner==null?0:runner.OriginDistance;
        public bool IsRunning=>isActiveAndEnabled&&session!=null&&session.Session.State==RunState.Running;
        public double SpeedFor(TrafficPattern pattern)=>useSpeedRamp?RunSpeedProfiles.Vehicle(TrafficRules.Kind(pattern)).Value(ActiveSeconds):TrafficRules.Kind(pattern)==VehicleKind.Motorcycle?motorcycleSpeed:TrafficRules.Kind(pattern)==VehicleKind.Car?carSpeed:minibusSpeed;
        private void OnEnable()
        {
            if(session==null||splash==null)return;
            splash.BindTrafficOwner(this);
            session.Stepped+=OnStep;session.Session.RunStarted+=ResetRun;splash.WaveEmitted+=OnWave;
            if(!initialized||RunId!=session.Session.RunId)ResetRun(session.Session.RunId);
            else {reservations.Advance(ActiveSeconds);CleanupGroups();}
        }
        private void OnDisable()
        {
            if(session!=null){session.Stepped-=OnStep;session.Session.RunStarted-=ResetRun;}
            if(splash!=null)splash.WaveEmitted-=OnWave;
            CancelVehicles();reservations.Advance(Math.Max(reservations.Now,ActiveSeconds));CleanupGroups();
        }
        private void ResetRun(Guid id)
        {
            CancelVehicles();reservations.Reset(id.ToString("N"));groupByPass.Clear();closed.Clear();RunId=id;initialized=true;sequence=0;SpawnedGroups=RejectedRequests=0;
        }
        public void ClearForContinue(){CancelVehicles();reservations.ClearLeases();groupByPass.Clear();closed.Clear();}
        private void CancelVehicles()
        {
            foreach(var pass in passes){reservations.VehicleExited(pass.GroupId,pass.Side);if(splash!=null)splash.CloseTrafficPass(this,pass.Id);RemoveView(pass.Id);}passes.Clear();
        }
        private void RemoveView(string id)
        {
            if(!views.TryGetValue(id,out var view))return;
            if(view!=null){view.ResetForPool();viewPool.Return(view.gameObject);}views.Remove(id);
        }
        private void OnDestroy(){CancelVehicles();viewPool?.Dispose();}
        private void OnWave(SplashWave wave)
        {
            if(wave.PassId!=null&&groupByPass.TryGetValue(wave.PassId,out var group))reservations.ObserveWaveEnd(group,wave.EndTime);
        }
        private void CleanupGroups()
        {
            closed.Clear();foreach(var item in groupByPass)if(!reservations.Contains(item.Value))closed.Add(item.Key);foreach(var id in closed)groupByPass.Remove(id);
        }
        private bool Reject(){RejectedRequests++;return false;}
        public bool TrySpawnPattern(TrafficPattern pattern,double crossingZ,double leadSeconds=4)
        {
            TrafficRules.Validate(pattern);SplashRules.Finite(crossingZ);SplashRules.Positive(leadSeconds);
            if(!IsRunning||runner==null||splash==null||!splash.isActiveAndEnabled||RunId!=session.Session.RunId)return Reject();
            var kind=TrafficRules.Kind(pattern);var prefab=kind==VehicleKind.Motorcycle?motorcyclePrefab:kind==VehicleKind.Car?carPrefab:minibusPrefab;
            double speed=SpeedFor(pattern);var curve=useSpeedRamp?RunSpeedProfiles.Vehicle(kind):null;
            SplashRules.Positive(speed);SplashRules.Positive(minimumWarningSeconds);SplashRules.NonNegative(maximumPlayerSpeedForWarning);SplashRules.Positive(retirementBehindCrossing);
            double startZ=crossingZ+1.5+(edgeAligned?TrafficRules.FrontOffset(kind):0)+(curve==null?speed*leadSeconds:curve.Distance(ActiveSeconds,ActiveSeconds+leadSeconds)),playerZ=runner.OriginDistance+runner.transform.position.z;
            if(prefab==null||leadSeconds<minimumWarningSeconds||startZ-playerZ < ((curve==null?speed:curve.Maximum)+maximumPlayerSpeedForWarning)*minimumWarningSeconds)return Reject();
            double endZ=crossingZ-retirementBehindCrossing;double duration=curve==null?(startZ-endZ)/speed:curve.DurationForDistance(ActiveSeconds,startZ-endZ);
            if(terrain!=null&&!terrain.CanAcceptJourney(startZ,endZ,duration))return Reject();
            if(viewPool==null)viewPool=new StayDry.World.PrefabPool(transform,2);
            int side=TrafficRules.Side(pattern);if(viewPool.AvailableFor(prefab.gameObject)<(side==0?2:1))return Reject();
            _=new TrafficPass("preflight","preflight",kind,side==0?-1:side,ActiveSeconds,startZ,endZ,speed,curve);
            if(!reservations.TryReserveSequential(++sequence,pattern,out var group))return Reject();var created=new List<TrafficPass>();
            if(side==0||side==-1)created.Add(new TrafficPass(group+"L",group,kind,-1,ActiveSeconds,startZ,crossingZ-retirementBehindCrossing,speed,curve));
            if(side==0||side==1)created.Add(new TrafficPass(group+"R",group,kind,1,ActiveSeconds,startZ,crossingZ-retirementBehindCrossing,speed,curve));
            foreach(var pass in created)
            {
                passes.Add(pass);groupByPass.Add(pass.Id,group);splash.RegisterTrafficPass(this,pass.Id);
                if(!viewPool.TryRent(prefab.gameObject,out var go))throw new InvalidOperationException("Traffic pool preflight mismatch");var view=go.GetComponent<TrafficVehicleView>();views.Add(pass.Id,view);view.Initialize(pass,this);view.gameObject.SetActive(true);
            }
            SpawnedGroups++;return true;
        }
        private void OnStep(RunStep step)
        {
            if(!IsRunning||step.RunId!=RunId||step.State!=RunState.Running||step.ActiveDeltaSeconds<=0)return;
            double fromTime=step.ActiveSeconds-step.ActiveDeltaSeconds;
            for(int i=passes.Count-1;i>=0;i--)
            {
                var pass=passes[i];
                if(pass.Segment(fromTime,step.ActiveSeconds,out var fromZ,out var toZ,out var start,out var end)){double offset=edgeAligned?TrafficRules.FrontOffset(pass.Kind):0;splash.SubmitVehicleSweep(RunId,pass.Id,pass.Kind,pass.Side,fromZ-offset,toZ-offset,start,end,q=>pass.TimeAtPosition(q+offset));}
                if(step.ActiveSeconds<pass.EndAt)continue;
                reservations.VehicleExited(pass.GroupId,pass.Side);splash.CloseTrafficPass(this,pass.Id);RemoveView(pass.Id);passes.RemoveAt(i);
            }
            reservations.Advance(step.ActiveSeconds);CleanupGroups();
        }
    }
}
