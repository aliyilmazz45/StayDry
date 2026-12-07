using System;
using System.Collections.Generic;
using UnityEngine;
using StayDry.Run;
using StayDry.Runner;
using StayDry.World;
namespace StayDry.Traffic
{
    [DefaultExecutionOrder(100)]
    public sealed class EncounterDirectorController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunnerController runner;
        [SerializeField] private EndlessWorldController world;
        [SerializeField] private TrafficController traffic;
        [SerializeField] private EncounterWarningView warning;
        [SerializeField] private int seed=20261122;
        public EncounterDirector Director {get;private set;}
        public EncounterPlan LastPlan {get;private set;}
        public string LastDecision {get;private set;}="Waiting";
        private readonly List<EncounterPlan> activePlans=new List<EncounterPlan>(4);
        public IReadOnlyList<EncounterPlan> ActivePlans=>activePlans;
        public EncounterPlan CurrentWarningPlan {get;private set;}
        private readonly Queue<string> decisions=new Queue<string>(64);
        private Guid runId;
        private CharacterController body;
        public int RetainedDecisionCount=>decisions.Count;
        public IReadOnlyCollection<string> Decisions=>decisions;
        private void OnEnable()
        {
            if(!Application.isPlaying||session==null||runner==null||world==null||traffic==null)return;
            body=runner.GetComponent<CharacterController>();session.BeforeAdvance+=GuardWarning;session.CompletedStep+=OnStep;session.Session.RunStarted+=ResetRun;session.Session.StateChanged+=OnStateChanged;
            if(Director==null||runId!=session.Session.RunId)ResetRun(session.Session.RunId);
            else SyncWarning(session.Session.ActiveSeconds);
        }
        private void OnDisable()
        {
            if(session!=null){session.BeforeAdvance-=GuardWarning;session.CompletedStep-=OnStep;session.Session.RunStarted-=ResetRun;session.Session.StateChanged-=OnStateChanged;if(Application.isPlaying)session.Pause();}
            if(warning!=null)warning.Clear();
        }
        private void OnStateChanged(RunState state){if(state==RunState.Ready){LastPlan=null;CurrentWarningPlan=null;activePlans.Clear();if(warning!=null)warning.Clear();}}
        private void ResetRun(Guid id)
        {
            runId=id;Director=new EncounterDirector(seed,traffic!=null&&traffic.AllowPipelinedTraffic);LastPlan=null;CurrentWarningPlan=null;activePlans.Clear();LastDecision="Waiting";decisions.Clear();world.UseEncounterPuddles();if(warning!=null)warning.Clear();
        }
        public void ClearForContinue(){LastPlan=null;CurrentWarningPlan=null;activePlans.Clear();if(warning!=null)warning.Clear();Director?.PostponeUntil(session.Session.ActiveSeconds+2.2+traffic.FlightLead);}
        private void Record(double now,string reason)
        {
            LastDecision=reason;if(decisions.Count==64)decisions.Dequeue();decisions.Enqueue($"{runId:N}|{seed}|{EncounterDirector.ConfigVersion}|{now:R}|{reason}");
        }
        private void Defer(double now,string reason){Director.Defer(now,reason);Record(now,reason);}
        private void SyncWarning(double now)
        {
            for(int i=activePlans.Count-1;i>=0;i--)if(now>activePlans[i].LeaseEndAt)activePlans.RemoveAt(i);
            EncounterPlan primary=null,secondary=null;
            for(int i=0;i<activePlans.Count;i++)
            {
                var p=activePlans[i];
                if(now<=p.WaterEndAt)
                {
                    if(primary==null)primary=p;
                    else if(secondary==null){secondary=p;break;}
                }
            }
            if(primary==null&&activePlans.Count>0)primary=activePlans[0];
            CurrentWarningPlan=primary;
            if(warning!=null){if(primary!=null)warning.Show(primary,secondary);else warning.Clear();}
        }
        private void GuardWarning()
        {
            if(session.Session.RunId!=runId||session.Session.State!=RunState.Running)return;
            // Validate BEFORE the clock commits time. A hidden warning must not
            // discard the swept interval when a delayed frame spans a whole pass.
            double now=session.Session.ActiveSeconds;
            var check=CurrentWarningPlan??LastPlan;
            if(check!=null&&now<=check.LeaseEndAt&&(warning==null||!warning.IsShowing(check))){Record(now,"WarningLostPaused");session.Pause();}
        }
        private bool OverlapsExistingPuddle(EncounterPlan plan)
        {
            var mask=TrafficRules.Vehicles(plan.Pattern);int lane=plan.RoadLane;
            for(int i=0;i<activePlans.Count;i++)
            {
                var p=activePlans[i];
                if(p.RoadLane==lane&&(TrafficRules.Vehicles(p.Pattern)&mask)!=0&&Math.Abs(p.CrossingZ-plan.CrossingZ)<4.5)return true;
            }
            return false;
        }
        private void OnStep(RunStep step)
        {
            if(Director==null||step.RunId!=runId||step.State!=RunState.Running||session.Session.State!=RunState.Running)return;
            double now=step.ActiveSeconds;
            SyncWarning(now);
            traffic.SetAmbientQuietWindow(Director.QuietStart,Director.QuietEnd);
            if(now+1e-9<Director.NextAttemptAt)return;
            if(warning==null||!warning.CanPresent){Defer(now,"WarningUnavailable");return;}
            if(traffic.AllowPipelinedTraffic&&activePlans.Count>=4){Defer(now,"LaneSpacing");return;}
            var motion=runner.Motion;
            if(motion.UsesSpeedRamp!=traffic.UsesSpeedRamp){Record(now,"SpeedProfilesMismatch");session.Pause();return;}
            var k=new EncounterKinematics{CompensateWaterFlight=traffic.CompensateWaterFlight,EdgeAligned=traffic.EdgeAligned,RampedSpeeds=motion.UsesSpeedRamp,WaveSpeed=traffic.WaveSpeed,PlayerSpeed=motion.ForwardSpeed,MaximumForwardSpeed=runner.AllowsLongitudinalInput?Math.Max(6.5,motion.MaximumForwardSpeed):motion.UsesSpeedRamp?RunSpeedProfiles.Player.Maximum:motion.ForwardSpeed,MinimumOffset=runner.AllowsLongitudinalInput?motion.MinimumOffset:0,MaximumOffset=runner.AllowsLongitudinalInput?motion.MaximumOffset:0,LaneChangeSeconds=motion.LaneChangeSeconds,Radius=body.radius*Math.Max(Math.Abs(runner.transform.lossyScale.x),Math.Abs(runner.transform.lossyScale.z)),MotorcycleSpeed=traffic.SpeedFor(TrafficPattern.MotorcycleLeft),CarSpeed=traffic.SpeedFor(TrafficPattern.CarLeft),MinibusSpeed=traffic.SpeedFor(TrafficPattern.MinibusLeft)};
            if(!Director.TryPlan(now,motion.BaselineDistance,k,out var plan)){Record(now,Director.LastReason);return;}
            if(!traffic.AllowPipelinedTraffic)
            {
                var busy=traffic.State.Roads;if((busy&TrafficRules.Required(plan.Pattern))!=0||(busy!=RoadMask.None&&LastPlan!=null&&now<LastPlan.WaterEndAt)){Defer(now,"RoadsBusy");return;}
            }
            else if(OverlapsExistingPuddle(plan)){Defer(now,"PuddleOverlap");return;}
            string id="E"+plan.Index;
            if(!world.TryPrepareEncounter(id,plan.CrossingZ,TrafficRules.Vehicles(plan.Pattern),plan.RoadLane)){Defer(now,"PuddleBudgetOrTerrain");return;}
            // Show synchronously before the sole traffic owner accepts the pass.
            activePlans.Add(plan);SyncWarning(now);
            if(!traffic.TrySpawnPattern(plan.Pattern,plan.CrossingZ,plan.LeadSeconds)){activePlans.RemoveAt(activePlans.Count-1);world.ReleaseEncounter(id);SyncWarning(now);Defer(now,"TrafficRejected");return;}
            Director.Commit(plan);LastPlan=plan;SyncWarning(now);Record(now,$"Accepted:E{plan.Index}:{plan.Pattern}:wave={plan.WaveAt:R}:z={plan.CrossingZ:R}:attempts={Director.LastAttempts}");
        }
    }
}
