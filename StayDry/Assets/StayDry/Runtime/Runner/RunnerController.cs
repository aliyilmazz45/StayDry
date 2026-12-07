using System;
using StayDry.Run;
using StayDry.Presentation;
using UnityEngine;

namespace StayDry.Runner
{
    [DisallowMultipleComponent,RequireComponent(typeof(CharacterController))]
    public sealed class RunnerController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunnerTuning tuning=new RunnerTuning();
        [SerializeField] private VisualSlot visual;
        [SerializeField] private Transform cameraTarget;
        [SerializeField] private Transform umbrellaPivot;
        [SerializeField] private bool useSpeedRamp;
        [SerializeField] private bool allowLongitudinalInput=true;
        [Tooltip("Use a unit gameplay root so camera, porch offsets and collisions stay in metres. Set character size on CharacterPresentation.")]
        [SerializeField] private bool normalizeRootScale=true;
        public bool AllowsLongitudinalInput=>allowLongitudinalInput;
        private RunSessionController boundSession;
        private CharacterController body;
        private RunnerMotion motion;
        private Vector3 spawnPosition;
        private Vector2 moveInput;
        private double originDistance;
        public RunnerMotion Motion=>motion;
        public Transform CameraTarget=>cameraTarget;
        public Transform UmbrellaPivot=>umbrellaPivot;
        public VisualSlot Visual=>visual;
        public double OriginDistance=>originDistance;
        public double PreviousX {get;private set;}
        public double PreviousDistance {get;private set;}

        private void Awake(){if(normalizeRootScale)transform.localScale=Vector3.one;body=GetComponent<CharacterController>();spawnPosition=transform.position;motion=new RunnerMotion(tuning,useSpeedRamp);}
        private void OnEnable(){Bind();if(visual!=null)visual.Changed+=RefreshAnimation;}
        private void OnDisable(){Unbind();moveInput=Vector2.zero;if(visual!=null)visual.Changed-=RefreshAnimation;}
        public void SetSession(RunSessionController source){Unbind();session=source;if(isActiveAndEnabled)Bind();}
        public void SetMoveInput(Vector2 input){if(!allowLongitudinalInput)input.y=0;moveInput=Vector2.ClampMagnitude(input,1);}
        public bool RequestLaneStep(int direction)=>session!=null&&session.Session.State==RunState.Running&&motion.RequestLaneStep(direction);
        public void CancelLaneSteps()=>motion?.CancelLaneRequest();

        private void Bind()
        {
            if(session==null||boundSession!=null)return;
            boundSession=session;boundSession.Stepped+=Step;
            boundSession.Session.RunStarted+=ResetRun;boundSession.Session.StateChanged+=OnStateChanged;
            RefreshAnimation();
        }
        private void Unbind()
        {
            if(boundSession==null)return;
            boundSession.Stepped-=Step;boundSession.Session.RunStarted-=ResetRun;boundSession.Session.StateChanged-=OnStateChanged;boundSession=null;
        }
        private void Step(RunStep step)
        {
            if(step.ActiveDeltaSeconds<=0||session==null||session.Session.State!=RunState.Running)return;
            PreviousX=transform.position.x;PreviousDistance=originDistance+transform.position.z;
            motion.Advance(step.ActiveDeltaSeconds,moveInput.x,moveInput.y);
            var desired=spawnPosition+new Vector3((float)motion.X,0,(float)(motion.Distance-originDistance));
            Vector3 delta=desired-transform.position;delta.y=-2f*(float)step.ActiveDeltaSeconds;
            body.Move(delta);
        }
        private void ResetRun(Guid id)
        {
            motion=new RunnerMotion(tuning,useSpeedRamp);originDistance=0;moveInput=Vector2.zero;PreviousX=spawnPosition.x;PreviousDistance=spawnPosition.z;Teleport(spawnPosition);
        }
        private void OnStateChanged(RunState state)
        {
            if(state==RunState.Ready){motion=new RunnerMotion(tuning,useSpeedRamp);originDistance=0;moveInput=Vector2.zero;PreviousX=spawnPosition.x;PreviousDistance=spawnPosition.z;Teleport(spawnPosition);}
            else if(state!=RunState.Running){moveInput=Vector2.zero;motion?.CancelLaneRequest();}
            RefreshAnimation();
        }
        private void RefreshAnimation(){if(visual!=null)visual.SetAnimationPlaying(session!=null&&session.Session.State==RunState.Running);}
        private void Teleport(Vector3 position){bool enabled=body.enabled;body.enabled=false;transform.position=position;body.enabled=enabled;}
        public void ApplyOriginShift(double metres)
        {
            if(double.IsNaN(metres)||double.IsInfinity(metres))throw new ArgumentOutOfRangeException(nameof(metres));
            originDistance+=metres;Teleport(transform.position-Vector3.forward*(float)metres);
        }
    }
}
