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
        private readonly List<TrafficPass> ambientPasses=new List<TrafficPass>();
        private readonly Dictionary<string,TrafficVehicleView> views=new Dictionary<string,TrafficVehicleView>();
        private readonly Dictionary<GameObject,TrafficVehicleView> viewLookup=new Dictionary<GameObject,TrafficVehicleView>();
        private readonly List<TrafficPass> spawnScratch=new List<TrafficPass>(2);
        private readonly Dictionary<string,string> groupByPass=new Dictionary<string,string>();
        private readonly List<string> closed=new List<string>();
        private bool initialized;
        [SerializeField] private StayDry.World.EndlessWorldController terrain;
        private StayDry.World.PrefabPool viewPool;
        private long sequence,ambientSequence;
        [SerializeField] private bool useSpeedRamp;
        [SerializeField] private bool edgeAligned;
        public bool EdgeAligned=>edgeAligned;
        [SerializeField] private bool compensateWaterFlight;
        public bool CompensateWaterFlight=>compensateWaterFlight;
        [Tooltip("Allows 2-3 consecutive encounters to be spawned and visible down the road simultaneously while enforcing lane bumper spacing and safe-lane rules.")]
        [SerializeField] private bool allowPipelinedTraffic;
        public bool AllowPipelinedTraffic=>allowPipelinedTraffic;
        [Tooltip("Spawns non-splashing ambient traffic in the outer road lanes (RoadLane=1) for lively 2-lane street density.")]
        [SerializeField] private bool ambientOuterTraffic;
        public bool AmbientOuterTraffic=>ambientOuterTraffic;
        private uint ambientRng=0x51A7D2E1u;
        private double nextAmbientAt=2.4,quietStart=double.PositiveInfinity,quietEnd=double.PositiveInfinity;
        private int lastAmbientSide=1;
        public int ActiveAmbientCount=>ambientPasses.Count;
        public double FlightLead=>compensateWaterFlight?Math.Min(.2,1.0/WaveSpeed):0;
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
        public void SetAmbientQuietWindow(double start,double end){quietStart=start;quietEnd=end;}
        private double NextAmbientRandom(){ambientRng^=ambientRng<<13;ambientRng^=ambientRng>>17;ambientRng^=ambientRng<<5;return ambientRng/4294967296.0;}
        private TrafficVehicleView CachedView(GameObject go){if(!viewLookup.TryGetValue(go,out var v)){v=go.GetComponent<TrafficVehicleView>();viewLookup[go]=v;}return v;}
        private void OnEnable()
        {
            if(session==null||splash==null)return;
            splash.BindTrafficOwner(this);
            if(Application.isPlaying&&viewPool==null&&(allowPipelinedTraffic||ambientOuterTraffic))
            {
                viewPool=new StayDry.World.PrefabPool(transform,10);
                if(motorcyclePrefab!=null)viewPool.Prewarm(motorcyclePrefab.gameObject,5);
                if(carPrefab!=null)viewPool.Prewarm(carPrefab.gameObject,6);
                if(minibusPrefab!=null)viewPool.Prewarm(minibusPrefab.gameObject,4);
            }
            session.Stepped+=OnStep;session.Session.RunStarted+=ResetRun;session.Session.StateChanged+=OnStateChanged;splash.WaveEmitted+=OnWave;
            if(!initialized||RunId!=session.Session.RunId)ResetRun(session.Session.RunId);
            else {reservations.Advance(ActiveSeconds);CleanupGroups();}
        }
        private void OnDisable()
        {
            if(session!=null){session.Stepped-=OnStep;session.Session.RunStarted-=ResetRun;session.Session.StateChanged-=OnStateChanged;}
            if(splash!=null)splash.WaveEmitted-=OnWave;
            CancelVehicles();reservations.Advance(Math.Max(reservations.Now,ActiveSeconds));CleanupGroups();
        }
        private void OnStateChanged(RunState state){if(state==RunState.Ready)ClearForContinue();}
        private void ResetRun(Guid id)
        {
            CancelVehicles();reservations.Reset(id.ToString("N"));groupByPass.Clear();closed.Clear();RunId=id;initialized=true;sequence=0;ambientSequence=0;SpawnedGroups=RejectedRequests=0;
            ambientRng=0x51A7D2E1u^(uint)id.GetHashCode();if(ambientRng==0)ambientRng=1;nextAmbientAt=2.4;quietStart=quietEnd=double.PositiveInfinity;
        }
        public void ClearForContinue(){CancelVehicles();reservations.ClearLeases();groupByPass.Clear();closed.Clear();nextAmbientAt=ActiveSeconds+2.8;}
        private void CancelVehicles()
        {
            foreach(var pass in passes){if(!allowPipelinedTraffic)reservations.VehicleExited(pass.GroupId,pass.Side);if(splash!=null)splash.CloseTrafficPass(this,pass.Id);RemoveView(pass.Id);}passes.Clear();
            foreach(var pass in ambientPasses){RemoveView(pass.Id);}ambientPasses.Clear();
        }
        private void RemoveView(string id)
        {
            if(!views.TryGetValue(id,out var view))return;
            if(view!=null){view.ResetForPool();viewPool.Return(view.gameObject);}views.Remove(id);
        }
        private void OnDestroy(){CancelVehicles();viewLookup.Clear();viewPool?.Dispose();}
        private void OnWave(SplashWave wave)
        {
            if(wave.PassId!=null&&groupByPass.TryGetValue(wave.PassId,out var group))reservations.ObserveWaveEnd(group,wave.EndTime);
        }
        private void CleanupGroups()
        {
            closed.Clear();foreach(var item in groupByPass)if(!reservations.Contains(item.Value))closed.Add(item.Key);foreach(var id in closed)groupByPass.Remove(id);
        }
        private bool Reject(){RejectedRequests++;return false;}
        private bool HasLaneClearance(TrafficPass candidate,double minGap)
        {
            bool CheckList(List<TrafficPass> list)
            {
                for(int i=0;i<list.Count;i++)
                {
                    var p=list[i];if(p.Side!=candidate.Side||p.RoadLane!=candidate.RoadLane)continue;
                    double t0=Math.Max(p.StartAt,candidate.StartAt),t1=Math.Min(p.EndAt,candidate.EndAt);
                    if(t1<t0)continue;
                    double minSep=TrafficRules.FrontOffset(p.Kind)+TrafficRules.FrontOffset(candidate.Kind)+minGap;
                    double d0=candidate.PositionAt(t0)-p.PositionAt(t0),d1=candidate.PositionAt(t1)-p.PositionAt(t1),dm=candidate.PositionAt((t0+t1)*.5)-p.PositionAt((t0+t1)*.5);
                    if(Math.Abs(d0)<minSep||Math.Abs(d1)<minSep||Math.Abs(dm)<minSep||Math.Sign(d0)!=Math.Sign(d1))return false;
                }
                return true;
            }
            return CheckList(passes)&&CheckList(ambientPasses);
        }
        public bool TrySpawnPattern(TrafficPattern pattern,double crossingZ,double leadSeconds=4)
        {
            TrafficRules.Validate(pattern);SplashRules.Finite(crossingZ);SplashRules.Positive(leadSeconds);
            if(!IsRunning||runner==null||splash==null||!splash.isActiveAndEnabled||RunId!=session.Session.RunId)return Reject();
            var kind=TrafficRules.Kind(pattern);var prefab=kind==VehicleKind.Motorcycle?motorcyclePrefab:kind==VehicleKind.Car?carPrefab:minibusPrefab;
            double speed=SpeedFor(pattern);var curve=useSpeedRamp?RunSpeedProfiles.Vehicle(kind):null;
            SplashRules.Positive(speed);SplashRules.Positive(minimumWarningSeconds);SplashRules.NonNegative(maximumPlayerSpeedForWarning);SplashRules.Positive(retirementBehindCrossing);
            double startZ=crossingZ+1.5+(edgeAligned?TrafficRules.FrontOffset(kind):0)+(curve==null?speed*leadSeconds:curve.Distance(ActiveSeconds,ActiveSeconds+leadSeconds)),playerZ=runner.OriginDistance+runner.transform.position.z;
            double peakVeh=curve==null?speed:curve.Value(ActiveSeconds+leadSeconds);
            double peakPlayer=useSpeedRamp?RunSpeedProfiles.Player.Value(ActiveSeconds+leadSeconds)+(runner.AllowsLongitudinalInput?Math.Max(0,maximumPlayerSpeedForWarning-RunSpeedProfiles.Player.Maximum):0):maximumPlayerSpeedForWarning;
            if(prefab==null||leadSeconds<minimumWarningSeconds||startZ-playerZ < (peakVeh+peakPlayer)*minimumWarningSeconds)return Reject();
            double endZ=crossingZ-retirementBehindCrossing;double duration=curve==null?(startZ-endZ)/speed:curve.DurationForDistance(ActiveSeconds,startZ-endZ);
            if(terrain!=null&&!terrain.CanAcceptJourney(startZ,endZ,duration))return Reject();
            if(viewPool==null)viewPool=new StayDry.World.PrefabPool(transform,allowPipelinedTraffic||ambientOuterTraffic?10:2);
            int side=TrafficRules.Side(pattern);if(viewPool.AvailableFor(prefab.gameObject)<(side==0?2:1))return Reject();
            int roadLane=TrafficRules.RoadLane(kind);
            string group;
            if(allowPipelinedTraffic)
            {
                if(side==0||side==-1){if(!HasLaneClearance(new TrafficPass("pL","p",kind,-1,ActiveSeconds,startZ,endZ,speed,curve,roadLane,true),4.5))return Reject();}
                if(side==0||side==1){if(!HasLaneClearance(new TrafficPass("pR","p",kind,1,ActiveSeconds,startZ,endZ,speed,curve,roadLane,true),4.5))return Reject();}
                group=RunId.ToString("N")+"#"+(++sequence);
            }
            else if(!reservations.TryReserveSequential(++sequence,pattern,out group))return Reject();
            spawnScratch.Clear();
            if(side==0||side==-1)spawnScratch.Add(new TrafficPass(group+"L",group,kind,-1,ActiveSeconds,startZ,crossingZ-retirementBehindCrossing,speed,curve,roadLane,true));
            if(side==0||side==1)spawnScratch.Add(new TrafficPass(group+"R",group,kind,1,ActiveSeconds,startZ,crossingZ-retirementBehindCrossing,speed,curve,roadLane,true));
            for(int si=0;si<spawnScratch.Count;si++)
            {
                var pass=spawnScratch[si];
                passes.Add(pass);groupByPass.Add(pass.Id,group);splash.RegisterTrafficPass(this,pass.Id);
                if(!viewPool.TryRent(prefab.gameObject,out var go))throw new InvalidOperationException("Traffic pool preflight mismatch");var view=CachedView(go);views.Add(pass.Id,view);view.Initialize(pass,this);view.gameObject.SetActive(true);
            }
            SpawnedGroups++;return true;
        }
        private void StepAmbient(RunStep step)
        {
            for(int i=ambientPasses.Count-1;i>=0;i--)
            {
                if(step.ActiveSeconds<ambientPasses[i].EndAt)continue;
                RemoveView(ambientPasses[i].Id);ambientPasses.RemoveAt(i);
            }
            if(!ambientOuterTraffic||runner==null||terrain==null||step.ActiveSeconds<nextAmbientAt)return;
            if(!allowPipelinedTraffic&&step.ActiveSeconds>=quietStart-3.8&&step.ActiveSeconds<quietEnd){nextAmbientAt=quietEnd+.8;return;}
            if(ambientPasses.Count>=4){nextAmbientAt=step.ActiveSeconds+.35;return;}
            var kind=NextAmbientRandom()<.78?VehicleKind.Car:VehicleKind.Motorcycle;
            var prefab=kind==VehicleKind.Motorcycle?motorcyclePrefab:carPrefab;
            if(prefab==null){nextAmbientAt=step.ActiveSeconds+1;return;}
            if(viewPool==null)viewPool=new StayDry.World.PrefabPool(transform,10);
            // Always keep >=2 pooled vehicles reserved for splashing encounters.
            if(viewPool.AvailableFor(prefab.gameObject)<3){nextAmbientAt=step.ActiveSeconds+.4;return;}
            int side=NextAmbientRandom()<.68?-lastAmbientSide:lastAmbientSide;
            if(terrain.HasEncounterPuddleInLane(side,1))side=-side;
            if(terrain.HasEncounterPuddleInLane(side,1)){nextAmbientAt=step.ActiveSeconds+.45;return;}
            double now=step.ActiveSeconds;
            var curve=useSpeedRamp?RunSpeedProfiles.Vehicle(kind):null;
            double speed=curve==null?(kind==VehicleKind.Motorcycle?motorcycleSpeed:carSpeed):curve.Value(now);
            double lead=2.8+NextAmbientRandom()*.5;
            double playerZ=runner.OriginDistance+runner.transform.position.z;
            double crossingZ=playerZ+(runner.Motion!=null&&runner.Motion.UsesSpeedRamp?RunSpeedProfiles.Player.Distance(now,now+lead):runner.Motion.ForwardSpeed*lead);
            double startZ=crossingZ+1.5+TrafficRules.FrontOffset(kind)+(curve==null?speed*lead:curve.Distance(now,now+lead));
            double endZ=crossingZ-retirementBehindCrossing;
            double duration=curve==null?(startZ-endZ)/speed:curve.DurationForDistance(now,startZ-endZ);
            if((!allowPipelinedTraffic&&now+duration>=quietStart)||!terrain.CanAcceptJourney(startZ,endZ,duration)){nextAmbientAt=step.ActiveSeconds+.4;return;}
            string id="AMB#"+(++ambientSequence);
            var pass=new TrafficPass(id,id,kind,side,now,startZ,endZ,speed,curve,roadLane:1,emitsSplash:false);
            if(!HasLaneClearance(pass,8.5)){nextAmbientAt=step.ActiveSeconds+.35;return;}
            if(!viewPool.TryRent(prefab.gameObject,out var go)){nextAmbientAt=step.ActiveSeconds+.4;return;}
            ambientPasses.Add(pass);lastAmbientSide=side;
            var view=CachedView(go);views.Add(pass.Id,view);view.Initialize(pass,this);view.gameObject.SetActive(true);
            double minGap=now<25?1.45:now<75?1.15:0.95;
            nextAmbientAt=now+minGap+NextAmbientRandom()*.75;
        }
        private void OnStep(RunStep step)
        {
            if(!IsRunning||step.RunId!=RunId||step.State!=RunState.Running||step.ActiveDeltaSeconds<=0)return;
            double fromTime=step.ActiveSeconds-step.ActiveDeltaSeconds;
            for(int i=passes.Count-1;i>=0;i--)
            {
                var pass=passes[i];
                if(pass.EmitsSplash&&pass.Segment(fromTime,step.ActiveSeconds,out var fromZ,out var toZ,out var start,out var end)){double offset=edgeAligned?TrafficRules.FrontOffset(pass.Kind):0;splash.SubmitVehicleSweep(RunId,pass.Id,pass.Kind,pass.Side,fromZ-offset,toZ-offset,start,end,q=>pass.TimeAtPosition(q+offset),pass.RoadLane);}
                if(step.ActiveSeconds<pass.EndAt)continue;
                if(!allowPipelinedTraffic)reservations.VehicleExited(pass.GroupId,pass.Side);
                splash.CloseTrafficPass(this,pass.Id);RemoveView(pass.Id);passes.RemoveAt(i);
            }
            if(!allowPipelinedTraffic){reservations.Advance(step.ActiveSeconds);CleanupGroups();}
            else CleanupGroups();
            StepAmbient(step);
        }
    }
}
