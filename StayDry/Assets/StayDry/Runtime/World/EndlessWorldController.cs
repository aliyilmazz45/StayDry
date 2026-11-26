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
        private Guid runId;
        private bool initialized;
        private long first,last;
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
            if(roadPool==null){roadPool=new PrefabPool(transform,64);environmentPool=new PrefabPool(transform,24);puddlePool=new PrefabPool(transform,24);}
            session.PreparingStep+=Prepare;session.CompletedStep+=Complete;session.Session.RunStarted+=ResetRun;
            splash.SetStreamingMode();
            if(!initialized||runId!=session.Session.RunId)ResetRun(session.Session.RunId);else EnsureWindowAt(runner.OriginDistance+runner.transform.position.z);
            if(editorPreviewStreet!=null)editorPreviewStreet.SetActive(false);
        }
        private void OnDisable()
        {
            if(session!=null){session.PreparingStep-=Prepare;session.CompletedStep-=Complete;session.Session.RunStarted-=ResetRun;if(Application.isPlaying&&initialized)session.Pause();}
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
            SplashRules.Finite(anchor);double min=anchor-behind,max=anchor+ahead;
            foreach(var wave in splash.Waves)if(splash.ActiveSeconds<=wave.EndTime){min=Math.Min(min,wave.CenterZ-wave.HalfLength-4);max=Math.Max(max,wave.CenterZ+wave.HalfLength+4);}
            var rw=StreamWindow.Around(anchor,roadPrefab.Length,anchor-min,max-anchor);
            if(rw.Count>64){session.Pause();throw new InvalidOperationException("Streaming road budget exceeded; keep active references inside the loaded envelope");}
            first=rw.First;last=rw.Last;
            bool changed=Reconcile(roads,roadPool,roadPrefab.gameObject,rw,roadPrefab.Length,origin,roadPrefab.Entry.localPosition.z);
            var ew=StreamWindow.Around(anchor,environmentLength,anchor-min,max-anchor);
            changed|=Reconcile(environment,environmentPool,environmentPrefab,ew,environmentLength,origin,0);
            remove.Clear();foreach(var pair in wet)if(pair.Key<ew.First||pair.Key>ew.Last)remove.Add(pair.Key);
            foreach(var index in remove)
            {
                var list=wet[index];bool pinned=false;foreach(var p in list)foreach(var wave in splash.Waves)if(wave.PuddleId==p.Definition.Id&&splash.ActiveSeconds<=wave.EndTime)pinned=true;
                if(pinned)continue;foreach(var p in list){splash.UnregisterPuddle(p);puddlePool.Return(p.gameObject);}wet.Remove(index);
            }
            for(long i=ew.First;!encounterMode&&i<=ew.Last;i++)
            {
                if(!StreamWindow.IsWet(i,seed)||wet.ContainsKey(i))continue;var list=new List<PuddleController>();
                foreach(int side in new[]{-1,1})
                {
                    if(!puddlePool.TryRent(puddlePrefab.gameObject,out var go)){session.Pause();throw new InvalidOperationException("Puddle pool exhausted");}
                    var p=go.GetComponent<PuddleController>();p.Configure(StreamWindow.PuddleId(runId,i,side),side,i*environmentLength,splash);splash.RegisterPuddle(p);go.transform.position=new Vector3(side*StreetLayout.RoadCenterX,StreetLayout.PuddleY,(float)(i*environmentLength-origin));go.SetActive(true);list.Add(p);
                }
                wet.Add(i,list);
            }
            foreach(var list in wet.Values)foreach(var p in list){var pos=p.transform.position;pos.z=(float)(p.Definition.CenterZ-origin);p.transform.position=pos;}
            retiredEncounters.Clear();foreach(var pair in encounterWet)if(pair.Value[0].Definition.CenterZ<anchor-behind)retiredEncounters.Add(pair.Key);
            foreach(var id in retiredEncounters)ReleaseEncounter(id);
            foreach(var list in encounterWet.Values)foreach(var p in list){var pos=p.transform.position;pos.z=(float)(p.Definition.CenterZ-origin);p.transform.position=pos;}
            if(changed)Physics.SyncTransforms();
        }
        public void UseEncounterPuddles()
        {
            if(encounterMode)return;if(!initialized)throw new InvalidOperationException("Streaming world not ready");
            if(splash.Waves.Count!=0)throw new InvalidOperationException("Switch puddle source only before live waves");
            foreach(var list in wet.Values)foreach(var p in list){splash.UnregisterPuddle(p);puddlePool.Return(p.gameObject);}wet.Clear();encounterMode=true;
        }
        public bool TryPrepareEncounter(string id,double centerZ,RoadMask sides)
        {
            if(!initialized||!encounterMode||!isActiveAndEnabled||string.IsNullOrWhiteSpace(id)||encounterWet.ContainsKey(id)||sides==RoadMask.None||(sides&~RoadMask.Both)!=0)return false;
            SplashRules.Finite(centerZ);if(centerZ-1.5<first*roadPrefab.Length||centerZ+1.5>(last+1)*roadPrefab.Length)return false;
            int needed=sides==RoadMask.Both?2:1;if(puddlePool.AvailableFor(puddlePrefab.gameObject)<needed)return false;
            var list=new List<PuddleController>(needed);
            foreach(int side in new[]{-1,1})
            {
                if((sides&(side<0?RoadMask.Left:RoadMask.Right))==0)continue;
                if(!puddlePool.TryRent(puddlePrefab.gameObject,out var go))throw new InvalidOperationException("Encounter pool preflight mismatch");
                var p=go.GetComponent<PuddleController>();p.Configure(runId.ToString("N")+":"+id+":"+side,side,centerZ,splash);splash.RegisterPuddle(p);go.transform.position=new Vector3(side*StreetLayout.RoadCenterX,StreetLayout.PuddleY,(float)(centerZ-runner.OriginDistance));go.SetActive(true);list.Add(p);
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
        private bool Reconcile(Dictionary<long,GameObject> slots,PrefabPool pool,GameObject prefab,StreamWindow window,double length,double origin,double entryOffset)
        {
            bool changed=false;remove.Clear();foreach(var index in slots.Keys)if(index<window.First||index>window.Last)remove.Add(index);
            foreach(var index in remove){pool.Return(slots[index]);slots.Remove(index);changed=true;}
            for(long i=window.First;i<=window.Last;i++)if(!slots.ContainsKey(i))
            {
                if(!pool.TryRent(prefab,out var go)){session.Pause();throw new InvalidOperationException("World pool exhausted");}slots.Add(i,go);go.transform.position=new Vector3(0,0,(float)(i*length-entryOffset-origin));go.SetActive(true);changed=true;
            }
            foreach(var pair in slots){var position=new Vector3(0,0,(float)(pair.Key*length-entryOffset-origin));if(pair.Value.transform.position!=position){pair.Value.transform.position=position;changed=true;}}
            return changed;
        }
        public bool CanAcceptJourney(double startZ,double endZ,double duration)
        {
            if(!initialized||!isActiveAndEnabled)return false;
            double playerZ=runner.OriginDistance+runner.transform.position.z;
            return startZ+4<=(last+1)*roadPrefab.Length&&endZ-4>=first*roadPrefab.Length&&endZ-4>=playerZ+6.5*duration-behind;
        }
    }
}
