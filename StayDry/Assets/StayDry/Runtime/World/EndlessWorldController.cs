using System;
using System.Collections.Generic;
using UnityEngine;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Presentation;
using StayDry.Splash;
using StayDry.Traffic;
namespace StayDry.World
{
    public sealed class EndlessWorldController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunnerController runner;
        [SerializeField] private RunnerCamera cameraRig;
        [SerializeField] private StreetSegment roadPrefab;
        [SerializeField] private GameObject environmentPrefab;
        [SerializeField] private PuddleController puddlePrefab;
        [SerializeField] private SplashWorldController splash;
        [SerializeField] private TrafficController traffic;
        [SerializeField] private double behind=36,ahead=160,environmentLength=12,originThreshold=256;
        [SerializeField] private int seed=20261122;
        [SerializeField] private GameObject editorPreviewStreet;
        private PrefabPool roadPool,environmentPool,puddlePool;
        private readonly Dictionary<long,GameObject> roads=new Dictionary<long,GameObject>(),environment=new Dictionary<long,GameObject>();
        private readonly Dictionary<long,List<PuddleController>> wet=new Dictionary<long,List<PuddleController>>();
        private readonly Dictionary<string,List<PuddleController>> encounterWet=new Dictionary<string,List<PuddleController>>();
        private readonly List<string> retiredEncounters=new List<string>();
        private bool encounterMode;
        private readonly List<long> remove=new List<long>();
        private readonly List<GameObject> recycle=new List<GameObject>();
        private Guid runId;
        private bool initialized;
        private long first,last;
        private double lastEnsureOrigin=double.NaN;
        public IReadOnlyDictionary<long,GameObject> RoadSlots=>roads;
        public int ActiveRoads=>roads.Count;
        public int CreatedRoads=>roadPool==null?0:roadPool.CreatedCount;
        public int ActiveEnvironment=>environment.Count;
        public int CreatedEnvironment=>environmentPool==null?0:environmentPool.CreatedCount;
        public int ActivePuddles {get{int count=0;foreach(var list in wet.Values)count+=list.Count;foreach(var list in encounterWet.Values)count+=list.Count;return count;}}
        public int CreatedPuddles=>puddlePool==null?0:puddlePool.CreatedCount;
        public int RebaseCount {get;private set;}
        private void OnEnable()
        {
            if(!Application.isPlaying||session==null||runner==null||splash==null)return;
            if(roadPrefab==null||environmentPrefab==null||puddlePrefab==null)throw new InvalidOperationException("Assign streaming source prefabs");
            SplashRules.Positive(behind);SplashRules.Positive(ahead);SplashRules.Positive(environmentLength);SplashRules.Positive(originThreshold);
            if(roadPool==null)
            {
                roadPool=new PrefabPool(transform,80);environmentPool=new PrefabPool(transform,32);puddlePool=new PrefabPool(transform,32);
                int needRoads=Math.Min(80,(int)Math.Ceiling((behind+ahead)/Math.Max(1,roadPrefab.Length))+4);
                int needEnv=Math.Min(32,(int)Math.Ceiling((behind+ahead)/Math.Max(1,environmentLength))+4);
                roadPool.Prewarm(roadPrefab.gameObject,needRoads);
                environmentPool.Prewarm(environmentPrefab,needEnv);
                puddlePool.Prewarm(puddlePrefab.gameObject,14);
            }
            session.PreparingStep+=Prepare;session.CompletedStep+=Complete;session.Session.RunStarted+=ResetRun;session.Session.StateChanged+=OnStateChanged;
            splash.SetStreamingMode();
            if(!initialized||runId!=session.Session.RunId)ResetRun(session.Session.RunId);else EnsureWindowAt(runner.OriginDistance+runner.transform.position.z);
            if(editorPreviewStreet!=null)editorPreviewStreet.SetActive(false);
        }
        private void OnDisable()
        {
            if(session!=null){session.PreparingStep-=Prepare;session.CompletedStep-=Complete;session.Session.RunStarted-=ResetRun;session.Session.StateChanged-=OnStateChanged;if(Application.isPlaying&&initialized)session.Pause();}
        }
        private void OnStateChanged(RunState state)
        {
            if(state!=RunState.Ready||!initialized)return;
            foreach(var list in encounterWet.Values)foreach(var p in list)if(p!=null){if(splash!=null)splash.UnregisterPuddle(p,true);puddlePool.Return(p.gameObject);}
            encounterWet.Clear();Ensure(0,0);
        }
        private void OnDestroy(){ClearSlots();roadPool?.Dispose();environmentPool?.Dispose();puddlePool?.Dispose();}
        private void ClearSlots()
        {
            foreach(var list in encounterWet.Values)foreach(var p in list)if(p!=null){if(splash!=null)splash.UnregisterPuddle(p,true);puddlePool.Return(p.gameObject);}encounterWet.Clear();
            foreach(var go in roads.Values)roadPool.Return(go);roads.Clear();foreach(var go in environment.Values)environmentPool.Return(go);environment.Clear();
            foreach(var list in wet.Values)foreach(var p in list)if(p!=null){if(splash!=null)splash.UnregisterPuddle(p,true);puddlePool.Return(p.gameObject);}wet.Clear();
        }
        private void ResetRun(Guid id)
        {
            splash.SynchronizeRun();ClearSlots();runId=id;initialized=true;RebaseCount=0;Ensure(0,0);
        }
        private void Prepare(RunStep step){if(step.RunId==runId&&step.State==RunState.Running&&session.Session.State==RunState.Running)EnsureWindowAt(runner.OriginDistance+runner.transform.position.z);}
        private void Complete(RunStep step)
        {
            if(step.RunId!=runId||step.State!=RunState.Running||session.Session.State!=RunState.Running)return;
            if(runner.transform.position.z>=originThreshold)
            {
                double shift=Math.Floor(runner.transform.position.z/128)*128;runner.ApplyOriginShift(shift);if(cameraRig!=null)cameraRig.ApplyOriginShift((float)shift);RebaseCount++;
            }
            EnsureWindowAt(runner.OriginDistance+runner.transform.position.z);
        }
        public void EnsureWindowAt(double anchor)
        {
            if(!initialized||!isActiveAndEnabled)return;Ensure(anchor,runner.OriginDistance);
        }
        private void Ensure(double anchor,double origin)
        {
            SplashRules.Finite(anchor);
            bool originChanged=origin!=lastEnsureOrigin;
            lastEnsureOrigin=origin;
            double min=anchor-behind,max=anchor+ahead;
            var activeWaves=splash.Waves;
            for(int wi=0;wi<activeWaves.Count;wi++)
            {
                var wave=activeWaves[wi];
                if(splash.ActiveSeconds<=wave.EndTime){min=Math.Min(min,wave.CenterZ-wave.HalfLength-4);max=Math.Max(max,wave.CenterZ+wave.HalfLength+4);}
            }
            var rw=StreamWindow.Around(anchor,roadPrefab.Length,anchor-min,max-anchor);
            if(rw.Count>80){session.Pause();throw new InvalidOperationException("Streaming road budget exceeded; keep active references inside the loaded envelope");}
            first=rw.First;last=rw.Last;
            bool roadNearPlayerChanged=Reconcile(roads,roadPool,roadPrefab.gameObject,rw,roadPrefab.Length,origin,roadPrefab.Entry.localPosition.z,originChanged,anchor,true);
            var ew=StreamWindow.Around(anchor,environmentLength,anchor-min,max-anchor);
            Reconcile(environment,environmentPool,environmentPrefab,ew,environmentLength,origin,0,originChanged,anchor,false);
            if(!encounterMode)
            {
                remove.Clear();foreach(var pair in wet)if(pair.Key<ew.First||pair.Key>ew.Last)remove.Add(pair.Key);
                for(int ri=0;ri<remove.Count;ri++)
                {
                    long index=remove[ri];
                    var list=wet[index];bool pinned=false;
                    for(int li=0;li<list.Count&&!pinned;li++)
                        for(int wi=0;wi<activeWaves.Count;wi++)
                            if(activeWaves[wi].PuddleId==list[li].Definition.Id&&splash.ActiveSeconds<=activeWaves[wi].EndTime){pinned=true;break;}
                    if(pinned)continue;
                    for(int li=0;li<list.Count;li++){splash.UnregisterPuddle(list[li]);puddlePool.Return(list[li].gameObject);}
                    wet.Remove(index);
                }
                for(long i=ew.First;i<=ew.Last;i++)
                {
                    if(!StreamWindow.IsWet(i,seed)||wet.ContainsKey(i))continue;var list=new List<PuddleController>(2);
                    for(int side=-1;side<=1;side+=2)
                    {
                        if(!puddlePool.TryRent(puddlePrefab.gameObject,out var go)){session.Pause();throw new InvalidOperationException("Puddle pool exhausted");}
                        var p=go.GetComponent<PuddleController>();p.Configure(StreamWindow.PuddleId(runId,i,side),side,i*environmentLength,splash);splash.RegisterPuddle(p);go.transform.position=new Vector3(side*StreetLayout.RoadCenterX,StreetLayout.PuddleY,(float)(i*environmentLength-origin));go.SetActive(true);list.Add(p);
                    }
                    wet.Add(i,list);
                }
                if(originChanged)foreach(var list in wet.Values)for(int li=0;li<list.Count;li++){var p=list[li];var pos=p.transform.position;pos.z=(float)(p.Definition.CenterZ-origin);p.transform.position=pos;}
            }
            retiredEncounters.Clear();foreach(var pair in encounterWet)if(pair.Value[0].Definition.CenterZ<anchor-behind)retiredEncounters.Add(pair.Key);
            for(int ri=0;ri<retiredEncounters.Count;ri++)ReleaseEncounter(retiredEncounters[ri]);
            if(originChanged)foreach(var list in encounterWet.Values)for(int li=0;li<list.Count;li++){var p=list[li];var pos=p.transform.position;pos.z=(float)(p.Definition.CenterZ-origin);p.transform.position=pos;}
            if(originChanged||roadNearPlayerChanged)Physics.SyncTransforms();
        }
        public void UseEncounterPuddles()
        {
            if(encounterMode)return;if(!initialized)throw new InvalidOperationException("Streaming world not ready");
            if(splash.Waves.Count!=0)throw new InvalidOperationException("Switch puddle source only before live waves");
            foreach(var list in wet.Values)foreach(var p in list){splash.UnregisterPuddle(p);puddlePool.Return(p.gameObject);}wet.Clear();encounterMode=true;
        }
        public bool HasEncounterPuddleInLane(int side,int roadLane)
        {
            foreach(var list in encounterWet.Values)
                foreach(var p in list)
                    if(p!=null&&p.Definition.SourceSide==side&&p.Definition.RoadLane==roadLane)return true;
            return false;
        }
        public bool TryPrepareEncounter(string id,double centerZ,RoadMask sides,int roadLane=0)
        {
            if(!initialized||!encounterMode||!isActiveAndEnabled||string.IsNullOrWhiteSpace(id)||encounterWet.ContainsKey(id)||sides==RoadMask.None||(sides&~RoadMask.Both)!=0)return false;
            SplashRules.Finite(centerZ);if(centerZ-1.5<first*roadPrefab.Length||centerZ+1.5>(last+1)*roadPrefab.Length)return false;
            int needed=sides==RoadMask.Both?2:1;if(puddlePool.AvailableFor(puddlePrefab.gameObject)<needed)return false;
            var list=new List<PuddleController>(needed);
            for(int side=-1;side<=1;side+=2)
            {
                if((sides&(side<0?RoadMask.Left:RoadMask.Right))==0)continue;
                if(!puddlePool.TryRent(puddlePrefab.gameObject,out var go))throw new InvalidOperationException("Encounter pool preflight mismatch");
                var p=go.GetComponent<PuddleController>();p.Configure(runId.ToString("N")+":"+id+":"+side,side,centerZ,splash,roadLane);splash.RegisterPuddle(p);go.transform.position=new Vector3(side*StreetLayout.LaneCenterX(roadLane),StreetLayout.PuddleY,(float)(centerZ-runner.OriginDistance));go.SetActive(true);list.Add(p);
            }
            encounterWet.Add(id,list);return true;
        }
        public void ClearForContinue(){foreach(var id in new List<string>(encounterWet.Keys))ReleaseEncounter(id);}
        public bool ReleaseEncounter(string id)
        {
            if(!encounterWet.TryGetValue(id,out var list))return false;
            foreach(var p in list)foreach(var wave in splash.Waves)if(wave.PuddleId==p.Definition.Id&&splash.ActiveSeconds<=wave.EndTime)return false;
            foreach(var p in list){splash.UnregisterPuddle(p);puddlePool.Return(p.gameObject);}encounterWet.Remove(id);return true;
        }
        /// <summary>Ring-buffer conveyor recycling: moves departing segments directly into newly entered slots without SetActive churn.</summary>
        private bool Reconcile(Dictionary<long,GameObject> slots,PrefabPool pool,GameObject prefab,StreamWindow window,double length,double origin,double entryOffset,bool originChanged,double anchor,bool trackNearPhysics)
        {
            bool nearPhysics=false;
            remove.Clear();recycle.Clear();
            foreach(var index in slots.Keys)if(index<window.First||index>window.Last)remove.Add(index);
            for(int ri=0;ri<remove.Count;ri++)
            {
                long oldIdx=remove[ri];
                recycle.Add(slots[oldIdx]);
                slots.Remove(oldIdx);
                if(trackNearPhysics&&Math.Abs(oldIdx*length-anchor)<16)nearPhysics=true;
            }
            int recycled=0;
            for(long i=window.First;i<=window.Last;i++)if(!slots.ContainsKey(i))
            {
                GameObject go;
                if(recycled<recycle.Count)
                {
                    go=recycle[recycled++];
                }
                else
                {
                    if(!pool.TryRent(prefab,out go)){session.Pause();throw new InvalidOperationException("World pool exhausted");}
                    go.SetActive(true);
                }
                slots.Add(i,go);
                go.transform.position=new Vector3(0,0,(float)(i*length-entryOffset-origin));
                if(trackNearPhysics&&Math.Abs(i*length-anchor)<16)nearPhysics=true;
            }
            for(int ri=recycled;ri<recycle.Count;ri++)pool.Return(recycle[ri]);
            recycle.Clear();
            if(originChanged)
            {
                foreach(var pair in slots)
                {
                    var position=new Vector3(0,0,(float)(pair.Key*length-entryOffset-origin));
                    pair.Value.transform.position=position;
                }
            }
            return nearPhysics;
        }
        public bool CanAcceptJourney(double startZ,double endZ,double duration)
        {
            if(!initialized||!isActiveAndEnabled)return false;
            double playerZ=runner.OriginDistance+runner.transform.position.z;
            double futureZ=runner.Motion!=null&&runner.Motion.UsesSpeedRamp?runner.Motion.PredictBaseline(duration):playerZ+6.5*duration;
            return startZ+4<=(last+1)*roadPrefab.Length&&endZ-4>=first*roadPrefab.Length&&endZ-4>=futureZ-behind;
        }
    }
}
