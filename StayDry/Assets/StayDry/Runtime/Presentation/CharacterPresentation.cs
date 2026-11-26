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
  [SerializeField] private GameObject[] outfitPrefabs;
  private Guid observedRun;
  private int appliedGear=-1,laneDirection;private float lean;private double laneBegan,impactUntil,lastHealth;private bool replacing;
  public CharacterPose CurrentPose {get;private set;}
  public int GearMask {get;private set;}
  public CharacterVisualBindings Bindings {get;private set;}
  public double SampledTime {get;private set;}
  public float GripError=>Bindings==null||Bindings.Hand==null||gripTarget==null?float.PositiveInfinity:Vector3.Distance(Bindings.Hand.position,gripTarget.position);
  private void OnEnable()
  {
   if(session==null||visual==null)return;session.Session.RunStarted+=NewRun;session.Session.StateChanged+=Phase;session.CompletedStep+=Step;visual.Changed+=VisualChanged;if(boosts!=null)boosts.Changed+=PreparationChanged;if(health!=null){health.Changed+=HealthChanged;lastHealth=health.State.Current;}
   if(observedRun!=session.Session.RunId){observedRun=session.Session.RunId;laneDirection=0;laneBegan=impactUntil=0;}
   GearMask=session.Loadout==null?0:session.Loadout.Mask&7;ShowGear();Recache();Sample();
  }
  private void OnDisable(){if(session!=null){session.Session.RunStarted-=NewRun;session.Session.StateChanged-=Phase;session.CompletedStep-=Step;}if(visual!=null)visual.Changed-=VisualChanged;if(boosts!=null)boosts.Changed-=PreparationChanged;if(health!=null)health.Changed-=HealthChanged;}
  private void NewRun(Guid id){observedRun=id;GearMask=session.Loadout==null?0:session.Loadout.Mask&7;laneDirection=0;laneBegan=impactUntil=0;ShowGear();Sample();}
  private void Phase(RunState phase){if(phase==RunState.Ready)ShowGear();Sample();}
  private void PreparationChanged(){if(session.Session.State==RunState.Ready){ShowGear();Sample();}}
  private void HealthChanged(){double current=health.State.Current;if(session.Session.State==RunState.Running&&current>0&&lastHealth-current>=2)impactUntil=session.Session.ActiveSeconds+.35;lastHealth=current;}
  private void ShowGear()
  {
   if(visual==null||outfitPrefabs==null||outfitPrefabs.Length!=8)return;int mask=session.Session.State==RunState.Ready&&boosts!=null&&boosts.IsOpen?boosts.Selection.Mask&7:GearMask;if(appliedGear==mask)return;var prefab=outfitPrefabs[CharacterPoseRules.OutfitIndex(mask)];if(prefab==null)return;replacing=true;try{visual.Replace(prefab);appliedGear=mask;Recache();}finally{replacing=false;}
  }
  private void VisualChanged(){if(!replacing){Recache();Sample();}}
  private void Recache(){Bindings=visual==null||visual.CurrentVisual==null?null:visual.CurrentVisual.GetComponent<CharacterVisualBindings>();}
  private void Step(RunStep step)
  {
   if(step.State==RunState.Running&&step.ActiveDeltaSeconds>0&&runner!=null){double dx=runner.transform.position.x-runner.PreviousX;int direction=Math.Abs(dx)>.00001?Math.Sign(dx):0;float leanTarget=Mathf.Clamp((float)(dx/step.ActiveDeltaSeconds)/3.9f,-1,1);lean+=(leanTarget-lean)*(1-Mathf.Exp(-16*(float)step.ActiveDeltaSeconds));if(direction!=laneDirection){laneDirection=direction;laneBegan=step.ActiveSeconds-step.ActiveDeltaSeconds;}}
   Sample();
  }
  private void Sample()
  {
   if(session==null||Bindings==null)return;var s=session.Session;CurrentPose=CharacterPoseRules.Resolve(s.EffectiveState,laneDirection,s.ActiveSeconds<impactUntil);double time=0;
   bool runLike=CurrentPose==CharacterPose.Run||(s.EffectiveState==RunState.Running&&Bindings.SameClip(CurrentPose,CharacterPose.Run));
   if(runLike)time=runner==null?s.ActiveSeconds:runner.Motion.BaselineDistance/Bindings.RunCycleMetres*Bindings.Duration(CharacterPose.Run);
   else if(CurrentPose==CharacterPose.DoorExit)time=s.StateSeconds/1.8*Bindings.Duration(CurrentPose);
   else if(CurrentPose==CharacterPose.Fan)time=s.StateSeconds/RunContinueController.FanSeconds*Bindings.Duration(CurrentPose);
   else if(CurrentPose==CharacterPose.Defeat)time=Bindings.Duration(CurrentPose);
   else if(CurrentPose==CharacterPose.StepLeft||CurrentPose==CharacterPose.StepRight)time=(s.ActiveSeconds-laneBegan)/.28*Bindings.Duration(CurrentPose);
   else if(CurrentPose==CharacterPose.WetReaction)time=(s.ActiveSeconds-(impactUntil-.35))/.35*Bindings.Duration(CurrentPose);
   if(s.EffectiveState!=RunState.Running)lean=0;
   // Lane change: turn into the move (diagonal run), bank a little and hop; visual only.
   float hop=0;if(laneDirection!=0&&s.EffectiveState==RunState.Running){float p=Mathf.Clamp01((float)((s.ActiveSeconds-laneBegan)/.28));hop=.075f*Mathf.Sin(p*Mathf.PI);}
   if(s.EffectiveState==RunState.Fan)hop=FanLift(s.StateSeconds);
   Bindings.SetLean(-lean*8,lean*28,hop);
   SampledTime=time;Bindings.Sample(CurrentPose,time);if(CurrentPose==CharacterPose.Run&&runner!=null)Bindings.ApplyStride(runner.Motion.BaselineDistance);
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
