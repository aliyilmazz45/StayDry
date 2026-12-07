using System;
using System.Collections.Generic;
using UnityEngine;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Umbrella;
namespace StayDry.Splash
{
    public sealed class SplashWorldController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunnerController runner;
        [SerializeField] private RunHealthController health;
        [SerializeField] private UmbrellaController umbrella;
        [SerializeField] private PuddleController[] puddles;
        [SerializeField] private GameObject wavePrefab;
        [SerializeField] private double waveSpeed=4;
        public double WaveSpeed=>waveSpeed;
        private readonly List<SplashWave> waves=new List<SplashWave>();
        private readonly List<(SplashWave wave,WaveHit hit)> pendingHits=new List<(SplashWave,WaveHit)>();
        private readonly Dictionary<string,GameObject> views=new Dictionary<string,GameObject>();
        private readonly Dictionary<GameObject,SplashWaveView> viewCache=new Dictionary<GameObject,SplashWaveView>();
        private readonly Dictionary<string,SplashWave> viewWaves=new Dictionary<string,SplashWave>();
        private readonly List<string> expiredViews=new List<string>();
        public int ActiveVisualCount=>views.Count;
        private CharacterController body;
        private bool initialized;
        private double lastResolvedTime;
        private readonly Dictionary<string,PuddleController> dynamicPuddles=new Dictionary<string,PuddleController>();
        private readonly HashSet<string> activePasses=new HashSet<string>();
        private UnityEngine.Object trafficOwner;
        private StayDry.World.PrefabPool viewPool;
        public int PooledWaveObjects=>viewPool==null?0:viewPool.CreatedCount;
        public int RegisteredPassCount=>activePasses.Count;
        public int RegisteredPuddleCount=>dynamicPuddles.Count;
        public IReadOnlyList<SplashWave> Waves=>waves;
        public Guid RunId {get;private set;}
        public int EmittedCount {get;private set;}
        public int HitCount {get;private set;}
        public double LastRawDamage {get;private set;}
        public double LastAppliedDamage {get;private set;}
        public double ActiveSeconds=>session==null?0:session.Session.ActiveSeconds;
        public double OriginDistance=>runner==null?0:runner.OriginDistance;
        public event Action<SplashWave> WaveEmitted;
        public event Action<SplashWave,WaveHit,double,double> ContactResolved;
        public bool RegisterPuddle(PuddleController puddle)
        {
            if(puddle==null)throw new ArgumentNullException(nameof(puddle));var id=puddle.Definition.Id;
            if(dynamicPuddles.TryGetValue(id,out var existing)){if(existing==puddle)return false;throw new InvalidOperationException("Duplicate logical puddle ID");}
            dynamicPuddles.Add(id,puddle);return true;
        }
        public bool UnregisterPuddle(PuddleController puddle,bool force=false)
        {
            if(!IsRegistered(puddle))return false;var id=puddle.Definition.Id;
            if(!force)foreach(var wave in waves)if(wave.PuddleId==id&&ActiveSeconds<=wave.EndTime)return false;
            return dynamicPuddles.Remove(id);
        }
        public bool IsRegistered(PuddleController puddle)=>puddle!=null&&dynamicPuddles.TryGetValue(puddle.Definition.Id,out var value)&&value==puddle;
        public void BindTrafficOwner(UnityEngine.Object owner){if(owner==null)throw new ArgumentNullException(nameof(owner));if(trafficOwner!=null&&trafficOwner!=owner)throw new InvalidOperationException("One traffic owner per splash world");trafficOwner=owner;}
        public bool RegisterTrafficPass(UnityEngine.Object owner,string id){if(owner!=trafficOwner||string.IsNullOrWhiteSpace(id))return false;return activePasses.Add(id);}
        public bool CloseTrafficPass(UnityEngine.Object owner,string id)
        {
            if(owner!=trafficOwner||!activePasses.Remove(id))return false;foreach(var puddle in AllPuddles())puddle.Definition.ForgetPass(id);return true;
        }
        private IEnumerable<PuddleController> AllPuddles()
        {
            if(puddles!=null)foreach(var p in puddles)if(p!=null&&p.isActiveAndEnabled&&!dynamicPuddles.ContainsKey(p.Definition.Id))yield return p;
            foreach(var p in dynamicPuddles.Values)if(p!=null&&p.isActiveAndEnabled)yield return p;
        }
        internal void VisitRunRenderers(Action<Renderer> visit)
        {
            foreach(var renderer in GetComponentsInChildren<Renderer>())visit(renderer);
            foreach(var puddle in AllPuddles())
                foreach(var renderer in puddle.GetComponentsInChildren<Renderer>())visit(renderer);
        }
        public void SetStreamingMode(){if(puddles!=null)foreach(var p in puddles)if(p!=null)p.gameObject.SetActive(false);}
        public void SynchronizeRun(){if(session!=null&&(!initialized||RunId!=session.Session.RunId))ResetRun(session.Session.RunId);}
        private void OnEnable()
        {
            if(session==null)return;
            session.AfterStepped+=OnAfterStep;session.Session.RunStarted+=ResetRun;session.Session.StateChanged+=OnStateChanged;
            if(runner!=null)body=runner.GetComponent<CharacterController>();
            if(Application.isPlaying&&wavePrefab!=null&&viewPool==null)
            {
                viewPool=new StayDry.World.PrefabPool(transform,32);
                var warmed=new List<GameObject>(6);
                for(int i=0;i<6;i++)
                {
                    if(!viewPool.TryRent(wavePrefab,out var go))break;
                    var v=go.GetComponent<SplashWaveView>();
                    if(v!=null){v.Prewarm();viewCache[go]=v;}
                    warmed.Add(go);
                }
                for(int i=0;i<warmed.Count;i++)viewPool.Return(warmed[i]);
            }
            if(!initialized||RunId!=session.Session.RunId)ResetRun(session.Session.RunId);
        }
        private void OnDisable(){if(session!=null){session.AfterStepped-=OnAfterStep;session.Session.RunStarted-=ResetRun;session.Session.StateChanged-=OnStateChanged;}}
        private void OnStateChanged(RunState state){if(state==RunState.Ready)ClearForContinue();}
        private void OnDestroy(){ClearViews();viewCache.Clear();viewPool?.Dispose();dynamicPuddles.Clear();activePasses.Clear();}
        public void ClearForContinue(){waves.Clear();pendingHits.Clear();ClearViews();activePasses.Clear();lastResolvedTime=ActiveSeconds;}
        private void ResetRun(Guid id)
        {
            initialized=true;RunId=id;lastResolvedTime=0;waves.Clear();ClearViews();EmittedCount=HitCount=0;LastRawDamage=LastAppliedDamage=0;
            activePasses.Clear();foreach(var puddle in AllPuddles())puddle.ResetForRun();
        }
        private SplashWaveView GetView(GameObject go){if(go==null)return null;if(!viewCache.TryGetValue(go,out var v)){v=go.GetComponent<SplashWaveView>();viewCache[go]=v;}return v;}
        private void ReleaseView(GameObject go){if(go==null)return;var view=GetView(go);if(view!=null)view.ResetForPool();if(viewPool!=null)viewPool.Return(go);else Destroy(go);}
        private void ClearViews(){foreach(var view in views.Values)ReleaseView(view);views.Clear();viewWaves.Clear();expiredViews.Clear();}
        public bool SubmitVehicleSweep(Guid run,string passId,VehicleKind kind,int side,double fromZ,double toZ,double fromTime,double toTime,Func<double,double> timeAtPosition=null,int roadLane=-1)
        {
            if(!isActiveAndEnabled||session==null||session.Session.State!=RunState.Running||run!=RunId)return false;
            if(trafficOwner!=null&&!activePasses.Contains(passId))return false;
            if(fromTime<lastResolvedTime-1e-9||toTime>ActiveSeconds+1e-9)return false;
            bool emitted=false;
            foreach(var puddle in AllPuddles())
            {
                if(puddle==null||!puddle.isActiveAndEnabled||!puddle.Definition.TryEmit(passId,kind,side,fromZ,toZ,fromTime,toTime,out var wave,waveSpeed,timeAtPosition,roadLane))continue;
                GameObject go=null;
                if(wavePrefab!=null)
                {
                    if(viewPool==null)viewPool=new StayDry.World.PrefabPool(transform,32);
                    if(!viewPool.TryRent(wavePrefab,out go))continue;var view=GetView(go);
                    if(view!=null)view.Initialize(wave,this);views.Add(wave.Id,go);viewWaves.Add(wave.Id,wave);
                }
                waves.Add(wave);EmittedCount++;emitted=true;if(go!=null)go.SetActive(true);
                WaveEmitted?.Invoke(wave);
            }
            return emitted;
        }
        private void OnAfterStep(RunStep step)
        {
            if(!isActiveAndEnabled||session==null||runner==null||health==null||umbrella==null||body==null||
                step.RunId!=RunId||step.State!=RunState.Running||session.Session.State!=RunState.Running||step.ActiveDeltaSeconds<=0)return;
            double fromTime=step.ActiveSeconds-step.ActiveDeltaSeconds;
            double radius=body.radius*Math.Max(Math.Abs(runner.transform.lossyScale.x),Math.Abs(runner.transform.lossyScale.z));
            pendingHits.Clear();
            for(int i=0;i<waves.Count;i++)
            {
                var wave=waves[i];
                if(health.isActiveAndEnabled&&wave.TryHit(runner.PreviousX,runner.PreviousDistance,runner.transform.position.x,runner.OriginDistance+runner.transform.position.z,fromTime,step.ActiveSeconds,radius,out var hit))
                    pendingHits.Add((wave,hit));
            }
            pendingHits.Sort((a,b)=>a.hit.Time.CompareTo(b.hit.Time));
            foreach(var pending in pendingHits)
            {
                if(session.Session.State!=RunState.Running)break;
                double multiplier=umbrella.SplashMultiplierAt(pending.hit.Time,pending.wave.SourceSide);
                double applied=health.ApplyDamageAt(pending.hit.RawDamage*multiplier,pending.hit.Time,deferLoss:true);
                try
                {
                    if(applied>0){LastRawDamage=pending.hit.RawDamage;LastAppliedDamage=applied;HitCount++;}
                    ContactResolved?.Invoke(pending.wave,pending.hit,applied,multiplier);
                }
                finally
                {
                    if(applied>0&&health.State.Current<=0)session.Lose();
                }
            }
            lastResolvedTime=step.ActiveSeconds;
            for(int i=waves.Count-1;i>=0;i--)
            {
                var wave=waves[i];if(step.ActiveSeconds<=wave.EndTime)continue;
                waves.RemoveAt(i);
            }
            expiredViews.Clear();foreach(var pair in viewWaves)if(step.ActiveSeconds>=SplashWaveView.VisualEndTime(pair.Value))expiredViews.Add(pair.Key);
            foreach(var id in expiredViews){ReleaseView(views[id]);views.Remove(id);viewWaves.Remove(id);}expiredViews.Clear();
        }
    }
}
