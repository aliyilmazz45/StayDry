using System;
using UnityEngine;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Equipment;
namespace StayDry.Presentation
{
 /// <summary>Shared-clock visual pose and gear only. Never writes movement, collision or health.</summary>
 [DefaultExecutionOrder(400),DisallowMultipleComponent]
 public sealed class CharacterPresentation:MonoBehaviour
 {
  [SerializeField] private RunSessionController session;
  [SerializeField] private RunnerController runner;
  [SerializeField] private RunHealthController health;
  [SerializeField] private RunBoostController boosts;
  [SerializeField] private VisualSlot visual;
  [SerializeField] private Transform gripTarget;
  [SerializeField] private Transform umbrellaVisualPivot;
  [SerializeField, Min(1f)] private float runningVisualScale=1f;
  [SerializeField, Min(1f)] private float porchVisualScale=1f;
  [SerializeField, Min(0f)] private float runningUmbrellaLift;
  [SerializeField, Range(0f,15f)] private float maximumLaneRoll=10f;
  [SerializeField, Range(0f,35f)] private float maximumLaneYaw=28f;
  [SerializeField] private GameObject[] outfitPrefabs;
  private Vector3 authoredVisualScale,authoredUmbrellaPosition;
  private Guid observedRun;
  private int appliedGear=-1,laneDirection;private float lean;private double laneBegan,impactUntil,lastHealth,runCyclePhase;private bool replacing;
  public CharacterPose CurrentPose {get;private set;}
  public int GearMask {get;private set;}
  public CharacterVisualBindings Bindings {get;private set;}
  public double SampledTime {get;private set;}
  public float GripError=>Bindings==null||Bindings.Hand==null||gripTarget==null?float.PositiveInfinity:Vector3.Distance(Bindings.Hand.position,gripTarget.position);
  private void Awake()
  {
   if(visual!=null&&visual.Root!=null)authoredVisualScale=visual.Root.localScale;
   if(umbrellaVisualPivot!=null)authoredUmbrellaPosition=umbrellaVisualPivot.localPosition;
  }
  private void OnEnable()
  {
   if(session==null||visual==null)return;session.Session.RunStarted+=NewRun;session.Session.StateChanged+=Phase;session.CompletedStep+=Step;visual.Changed+=VisualChanged;if(boosts!=null)boosts.Changed+=PreparationChanged;if(health!=null){health.Changed+=HealthChanged;lastHealth=health.State.Current;}
   if(observedRun!=session.Session.RunId){observedRun=session.Session.RunId;laneDirection=0;lean=0;laneBegan=impactUntil=runCyclePhase=0;}
   GearMask=session.Loadout==null?0:session.Loadout.Mask&7;ShowGear();Recache();Sample();
  }
  private void OnDisable(){if(session!=null){session.Session.RunStarted-=NewRun;session.Session.StateChanged-=Phase;session.CompletedStep-=Step;}if(visual!=null)visual.Changed-=VisualChanged;if(boosts!=null)boosts.Changed-=PreparationChanged;if(health!=null)health.Changed-=HealthChanged;RestoreVisualSize();}
  private void NewRun(Guid id){observedRun=id;GearMask=session.Loadout==null?0:session.Loadout.Mask&7;laneDirection=0;lean=0;laneBegan=impactUntil=runCyclePhase=0;ShowGear();Sample();}
  private void Phase(RunState phase){if(phase==RunState.Ready){GearMask=0;laneDirection=0;lean=0;laneBegan=impactUntil=runCyclePhase=0;}ShowGear();Sample();}
  private void PreparationChanged(){ShowGear();Sample();}
  private void HealthChanged(){double current=health.State.Current;if(session.Session.State==RunState.Running&&current>0&&lastHealth-current>=2)impactUntil=session.Session.ActiveSeconds+.35;lastHealth=current;}
  private void ShowGear()
  {
   if(visual==null||outfitPrefabs==null||outfitPrefabs.Length!=8)return;bool preview=boosts!=null&&boosts.IsOpen;int mask=preview?boosts.Selection.Mask&7:GearMask;if(appliedGear==mask)return;var prefab=outfitPrefabs[CharacterPoseRules.OutfitIndex(mask)];if(prefab==null)return;replacing=true;try{visual.Replace(prefab);appliedGear=mask;Recache();}finally{replacing=false;}
  }
  private void VisualChanged(){if(!replacing){Recache();Sample();}}
  private void Recache(){Bindings=visual==null||visual.CurrentVisual==null?null:visual.CurrentVisual.GetComponent<CharacterVisualBindings>();}
  private void Step(RunStep step)
  {
   if(step.State==RunState.Running&&step.ActiveDeltaSeconds>0&&runner!=null)
   {
    double dx=runner.transform.position.x-runner.PreviousX;int direction=Math.Abs(dx)>.00001?Math.Sign(dx):0;
    float laneRef=(float)(runner.Motion.LaneSpacing/Math.Max(.05,runner.Motion.LaneChangeSeconds));
    float leanTarget=Mathf.Clamp((float)(dx/step.ActiveDeltaSeconds)/laneRef,-1,1);
    lean+=(leanTarget-lean)*(1-Mathf.Exp(-20*(float)step.ActiveDeltaSeconds));
    if(direction!=laneDirection){laneDirection=direction;laneBegan=step.ActiveSeconds-step.ActiveDeltaSeconds;}
    if(runner.Motion.UsesSpeedRamp)
    {
     double t=Math.Max(0,Math.Min(1,(runner.Motion.ForwardSpeed-RunSpeedProfiles.Player.Start)/Math.Max(.01,RunSpeedProfiles.Player.Maximum-RunSpeedProfiles.Player.Start)));
     // Natural jog-to-sprint cadence (1.45 -> 2.45 cycles/s) matching the 4.2 -> 10.5 m/s speed curve.
     runCyclePhase+=step.ActiveDeltaSeconds*(1.45+1.00*t);
    }
   }
   Sample();
  }
  private void Sample()
  {
   if(session==null)return;var s=session.Session;bool preview=boosts!=null&&boosts.IsOpen;
   float sizeBlend=s.EffectiveState switch
   {
    RunState.Ready=>0f,
    RunState.Entering=>Mathf.SmoothStep(0f,1f,((float)s.StateSeconds-1.1f)/((float)EntryPose.Duration-1.1f)),
    _=>1f
   };
   ApplyVisualSize(preview?0f:sizeBlend);
   if(Bindings==null)return;CurrentPose=preview?CharacterPose.Idle:CharacterPoseRules.Resolve(s.EffectiveState,laneDirection,s.ActiveSeconds<impactUntil);double time=0;
   double laneDur=runner==null?.28:Math.Max(.05,runner.Motion.LaneChangeSeconds);
   bool runLike=!preview&&(CurrentPose==CharacterPose.Run||(s.EffectiveState==RunState.Running&&Bindings.SameClip(CurrentPose,CharacterPose.Run)));
   if(runLike)time=runner==null?s.ActiveSeconds:(runner.Motion.UsesSpeedRamp?runCyclePhase*Bindings.Duration(CharacterPose.Run):runner.Motion.BaselineDistance/Bindings.RunCycleMetres*Bindings.Duration(CharacterPose.Run));
   else if(CurrentPose==CharacterPose.DoorExit)time=s.StateSeconds/1.8*Bindings.Duration(CurrentPose);
   else if(CurrentPose==CharacterPose.Fan)time=s.StateSeconds/RunContinueController.FanSeconds*Bindings.Duration(CurrentPose);
   else if(CurrentPose==CharacterPose.Defeat)time=Bindings.Duration(CurrentPose);
   else if(CurrentPose==CharacterPose.StepLeft||CurrentPose==CharacterPose.StepRight)time=(s.ActiveSeconds-laneBegan)/laneDur*Bindings.Duration(CurrentPose);
   else if(CurrentPose==CharacterPose.WetReaction)time=(s.ActiveSeconds-(impactUntil-.35))/.35*Bindings.Duration(CurrentPose);
   if(!preview&&s.EffectiveState!=RunState.Running)lean=0;
   // Lane change: turn into the move (diagonal run), bank a little and hop; visual only.
   float hop=0;if(!preview&&laneDirection!=0&&s.EffectiveState==RunState.Running){float p=Mathf.Clamp01((float)((s.ActiveSeconds-laneBegan)/laneDur));hop=.075f*Mathf.Sin(p*Mathf.PI);}
   if(!preview&&s.EffectiveState==RunState.Fan)hop=FanLift(s.StateSeconds);
   float shownLean=preview?0f:lean;
   Bindings.SetLean(-shownLean*maximumLaneRoll,shownLean*maximumLaneYaw,hop);
   SampledTime=time;Bindings.Sample(CurrentPose,time);if(!preview&&CurrentPose==CharacterPose.Run&&runner!=null)Bindings.ApplyStride(runner.Motion.BaselineDistance);
  }
  private void ApplyVisualSize(float blend)
  {
   var scale=authoredVisualScale*Mathf.Lerp(porchVisualScale,runningVisualScale,blend);
   if(visual!=null&&visual.Root!=null&&visual.Root.localScale!=scale)visual.Root.localScale=scale;
   var umbrellaPosition=authoredUmbrellaPosition+Vector3.up*(runningUmbrellaLift*blend);
   if(umbrellaVisualPivot!=null&&umbrellaVisualPivot.localPosition!=umbrellaPosition)umbrellaVisualPivot.localPosition=umbrellaPosition;
  }
  private void RestoreVisualSize()
  {
   if(visual!=null&&visual.Root!=null)visual.Root.localScale=authoredVisualScale;
   if(umbrellaVisualPivot!=null)umbrellaVisualPivot.localPosition=authoredUmbrellaPosition;
  }
  /// <summary>2026-11-26b drying animation: the fan's air lifts the visual ~10 cm, floats with a gentle bob, then sets it down
  /// before the run resumes. Visual offset only (leanRoot); the player root, collider and camera target never move.</summary>
  public const float FanLiftMetres=.10f;
  public static float FanLift(double stateSeconds)
  {
   float t=(float)stateSeconds,total=(float)RunContinueController.FanSeconds;
   float up=Mathf.SmoothStep(0,1,t/.5f),down=1-Mathf.SmoothStep(0,1,(t-(total-.5f))/.45f);float envelope=Mathf.Clamp01(Mathf.Min(up,down));
   return envelope*(FanLiftMetres+.012f*Mathf.Sin(Mathf.Max(0,t-.5f)*7f));
  }
  private void LateUpdate(){if(Bindings!=null)Bindings.SolveGrip(gripTarget);}
 }
}
