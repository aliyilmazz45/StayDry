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
        private readonly Queue<string> decisions=new Queue<string>(64);
        private Guid runId;
        private CharacterController body;
        public int RetainedDecisionCount=>decisions.Count;
        public IReadOnlyCollection<string> Decisions=>decisions;
        private void OnEnable()
        {
            if(!Application.isPlaying||session==null||runner==null||world==null||traffic==null)return;
            body=runner.GetComponent<CharacterController>();session.BeforeAdvance+=GuardWarning;session.CompletedStep+=OnStep;session.Session.RunStarted+=ResetRun;
            if(Director==null||runId!=session.Session.RunId)ResetRun(session.Session.RunId);
            else if(LastPlan!=null&&warning!=null)warning.Show(LastPlan);
        }
        private void OnDisable()
        {
            if(session!=null){session.BeforeAdvance-=GuardWarning;session.CompletedStep-=OnStep;session.Session.RunStarted-=ResetRun;if(Application.isPlaying)session.Pause();}
            if(warning!=null)warning.Clear();
        }
        private void ResetRun(Guid id)
        {
            runId=id;Director=new EncounterDirector(seed);LastPlan=null;LastDecision="Waiting";decisions.Clear();world.UseEncounterPuddles();if(warning!=null)warning.Clear();
        }
        public void ClearForContinue(){LastPlan=null;if(warning!=null)warning.Clear();Director?.PostponeUntil(session.Session.ActiveSeconds+2.2+traffic.FlightLead);}
        private void Record(double now,string reason)
        {
            LastDecision=reason;if(decisions.Count==64)decisions.Dequeue();decisions.Enqueue($"{runId:N}|{seed}|{EncounterDirector.ConfigVersion}|{now:R}|{reason}");
        }
        private void Defer(double now,string reason){Director.Defer(now,reason);Record(now,reason);}
        private void GuardWarning()
        {
            if(session.Session.RunId!=runId||session.Session.State!=RunState.Running)return;
            // Validate BEFORE the clock commits time. A hidden warning must not
            // discard the swept interval when a delayed frame spans a whole pass.
            double now=session.Session.ActiveSeconds;
            if(LastPlan!=null&&now<=LastPlan.LeaseEndAt&&(warning==null||!warning.IsShowing(LastPlan))){Record(now,"WarningLostPaused");session.Pause();}
        }
        private void OnStep(RunStep step)
        {
            if(Director==null||step.RunId!=runId||step.State!=RunState.Running||session.Session.State!=RunState.Running)return;
            double now=step.ActiveSeconds;
            if(now+1e-9<Director.NextAttemptAt)return;
            if(warning==null||!warning.CanPresent){Defer(now,"WarningUnavailable");return;}
            var motion=runner.Motion;
            if(motion.UsesSpeedRamp!=traffic.UsesSpeedRamp){Record(now,"SpeedProfilesMismatch");session.Pause();return;}
            var k=new EncounterKinematics{CompensateWaterFlight=traffic.CompensateWaterFlight,EdgeAligned=traffic.EdgeAligned,RampedSpeeds=motion.UsesSpeedRamp,WaveSpeed=traffic.WaveSpeed,PlayerSpeed=motion.ForwardSpeed,MaximumForwardSpeed=runner.AllowsLongitudinalInput?Math.Max(6.5,motion.MaximumForwardSpeed):motion.UsesSpeedRamp?4.5:motion.ForwardSpeed,MinimumOffset=runner.AllowsLongitudinalInput?motion.MinimumOffset:0,MaximumOffset=runner.AllowsLongitudinalInput?motion.MaximumOffset:0,LaneChangeSeconds=motion.LaneChangeSeconds,Radius=body.radius*Math.Max(Math.Abs(runner.transform.lossyScale.x),Math.Abs(runner.transform.lossyScale.z)),MotorcycleSpeed=traffic.SpeedFor(TrafficPattern.MotorcycleLeft),CarSpeed=traffic.SpeedFor(TrafficPattern.CarLeft),MinibusSpeed=traffic.SpeedFor(TrafficPattern.MinibusLeft)};
            if(!Director.TryPlan(now,motion.BaselineDistance,k,out var plan)){Record(now,Director.LastReason);return;}
            // s22: an opposite-road motorcycle may follow once the previous splash is over (its warning is no longer needed).
            var busy=traffic.State.Roads;if((busy&TrafficRules.Required(plan.Pattern))!=0||(busy!=RoadMask.None&&LastPlan!=null&&now<LastPlan.WaterEndAt)){Defer(now,"RoadsBusy");return;}
            string id="E"+plan.Index;
            if(!world.TryPrepareEncounter(id,plan.CrossingZ,TrafficRules.Vehicles(plan.Pattern))){Defer(now,"PuddleBudgetOrTerrain");return;}
            // Show synchronously before the sole traffic owner accepts the pass.
            warning.Show(plan);
            if(!traffic.TrySpawnPattern(plan.Pattern,plan.CrossingZ,plan.LeadSeconds)){world.ReleaseEncounter(id);warning.Clear();Defer(now,"TrafficRejected");return;}
            Director.Commit(plan);LastPlan=plan;Record(now,$"Accepted:E{plan.Index}:{plan.Pattern}:wave={plan.WaveAt:R}:z={plan.CrossingZ:R}:attempts={Director.LastAttempts}");
        }
    }
}
