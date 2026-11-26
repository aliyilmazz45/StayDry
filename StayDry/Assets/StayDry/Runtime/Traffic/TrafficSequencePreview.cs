using System;
using UnityEngine;
using StayDry.Run;
namespace StayDry.Traffic
{
    [Serializable] public struct TrafficSequenceEntry {public double SpawnAt,CrossingZ;public TrafficPattern Pattern;}
    /// <summary>Finite development requests. S10 owns the later procedural pattern selector.</summary>
    public sealed class TrafficSequencePreview : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private TrafficController traffic;
        [SerializeField] private TrafficSequenceEntry[] entries=Array.Empty<TrafficSequenceEntry>();
        private Guid runId;
        private bool[] attempted;
        public int AttemptedCount {get;private set;}
        private void OnEnable()
        {
            if(session==null)return;session.Stepped+=OnStep;session.Session.RunStarted+=ResetRun;
            if(attempted==null||runId!=session.Session.RunId)ResetRun(session.Session.RunId);
        }
        private void OnDisable(){if(session!=null){session.Stepped-=OnStep;session.Session.RunStarted-=ResetRun;}}
        private void Start(){if(!Debug.isDebugBuild)enabled=false;}
        private void ResetRun(Guid id){runId=id;attempted=new bool[entries.Length];AttemptedCount=0;}
        private void OnStep(RunStep step)
        {
            if(!Debug.isDebugBuild||traffic==null||step.State!=RunState.Running||session.Session.State!=RunState.Running||step.RunId!=runId)return;
            for(int i=0;i<entries.Length;i++)
            {
                if(attempted[i]||step.ActiveSeconds<entries[i].SpawnAt)continue;attempted[i]=true;AttemptedCount++;
                traffic.TrySpawnPattern(entries[i].Pattern,entries[i].CrossingZ);
            }
        }
    }
}
