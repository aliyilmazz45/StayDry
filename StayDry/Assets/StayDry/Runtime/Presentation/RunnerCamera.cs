using StayDry.Run;
using UnityEngine;

namespace StayDry.Presentation
{
    public sealed class RunnerCamera : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset=new Vector3(0,4,-7);
        [SerializeField] private float lookAhead=4;
        [SerializeField] private float response=9;
        [Tooltip("Share of the runner's sideways position the camera follows (1 = fully). Lower keeps both roads in view after a lane change.")]
        [SerializeField,Range(0,1)] private float lateralFollow=1;
        [SerializeField,Range(0,.6f)] private float referencePortraitAspect;
        private Vector3 Follow(Vector3 p)=>new Vector3(p.x*lateralFollow,p.y,p.z);
        [Header("Front intro (cosmetic, opt-in)")]
        [SerializeField] private bool introOrbit;
        [SerializeField] private Transform introFocus;
        [SerializeField] private Vector3 introOffset=new Vector3(1.3f,1.7f,4.6f);
        [SerializeField,Min(.1f)] private float introSeconds=1.7f;
        [SerializeField,Range(20,90)] private float introFieldOfView=52;
        [SerializeField] private Vector3 introLookOffset=new Vector3(0,-.2f,0);
        [SerializeField] private StayDry.Run.RunFlowController introFlow;
        [SerializeField] private StayDry.Equipment.RunBoostController introBoosts;
        [SerializeField] private Vector3 introSheetLookOffset=new Vector3(0,-2.9f,0);
        [SerializeField,Min(0)] private float introSideRadius=7f;
        [SerializeField,Min(0)] private float introRoofLift=5.3f;
        [Tooltip("Optional separate landing position above the porch before blending into the running camera.")]
        [SerializeField] private Vector3 introEndOffset;
        [SerializeField] private float introEndLookAhead=13f;
        [SerializeField,Range(20,110)] private float introEndFieldOfView=76f;
        [Header("Speed feel (cosmetic, opt-in)")]
        [SerializeField] private StayDry.Runner.RunnerController speedSource;
        [SerializeField,Range(0,20)] private float maxSpeedFovBonus;
        private float sheetBlend;
        private float introHandoffElapsed;
        private bool settlingIntro;
        private const float IntroHandoffSeconds=.42f;
        private double activeDelta;
        private bool pendingSnap,finishedIntroOrbit;
        private Camera view;private float baseFieldOfView,speedFovBonus;
        public bool InIntro {get;private set;}
        private bool SeparateIntroEnd=>introEndOffset.sqrMagnitude>.001f;
        private Vector3 IntroEndOffset=>SeparateIntroEnd?introEndOffset:offset;
        private float IntroEndLookAhead=>SeparateIntroEnd?introEndLookAhead:lookAhead;
        private float IntroEndFov=>SeparateIntroEnd?introEndFieldOfView:baseFieldOfView;
        private bool ShowingPreparation
        {
            get
            {
                if(introFlow!=null&&(introFlow.HomeOpen||introFlow.SettingsOpen))return false;
                return (introBoosts!=null&&introBoosts.IsOpen)||
                    (introFlow!=null&&session.Session.EffectiveState==RunState.Ready);
            }
        }
        private void Awake(){view=GetComponent<Camera>();if(view!=null)baseFieldOfView=view.fieldOfView;}
        private void OnEnable(){if(session!=null){session.Stepped+=OnStep;session.Session.RunStarted+=OnRunStarted;}}
        private void OnDisable(){if(session!=null){session.Stepped-=OnStep;session.Session.RunStarted-=OnRunStarted;}}
        private void Start()=>Snap();
        private void OnRunStarted(System.Guid id)=>pendingSnap=true;
        private void OnStep(RunStep step)=>activeDelta=step.ActiveDeltaSeconds;
        private bool IntroProgress(out float k)
        {
            k=0;if(!introOrbit||session==null||target==null)return false;var phase=session.Session.EffectiveState;
            if(phase==RunState.Ready||(introBoosts!=null&&introBoosts.IsOpen))return true;
            if(phase==RunState.Entering){k=Mathf.SmoothStep(0,1,(float)(session.Session.StateSeconds/introSeconds));return true;}
            return false;
        }
        private void LateUpdate()
        {
            double delta=activeDelta;
            activeDelta=0;
            if(IntroProgress(out float k))
            {
                bool enteringPreview=!InIntro&&ShowingPreparation&&session.Session.EffectiveState!=RunState.Ready;
                pendingSnap=false;InIntro=true;
                finishedIntroOrbit=k>=.999f;
                bool sheet=ShowingPreparation;
                sheetBlend=enteringPreview?(sheet?1f:0f):Mathf.MoveTowards(sheetBlend,sheet?1:0,Time.unscaledDeltaTime*3);
                PoseIntro(k);return;
            }
            if(InIntro)
            {
                InIntro=false;
                if(finishedIntroOrbit&&session.Session.EffectiveState==RunState.Running)
                {
                    introHandoffElapsed=0;
                    settlingIntro=true;
                    return;
                }
                Snap();
            }
            // RunStarted subscribers may reset the actor after this camera's callback.
            if(pendingSnap){pendingSnap=false;Snap();return;}
            if(target==null)return;
            if(delta<=0){if(!settlingIntro)SetFramedFov(baseFieldOfView+speedFovBonus);return;}
            // Forward motion is already continuous. Smooth only the lateral sway so
            // the portrait composition stays fixed as speed and frame duration change.
            Vector3 anchor=Follow(target.position);
            anchor.x=Mathf.Lerp(transform.position.x-offset.x,anchor.x,1-Mathf.Exp(-response*(float)delta));
            if(view!=null&&speedSource!=null&&speedSource.Motion!=null&&speedSource.Motion.UsesSpeedRamp&&maxSpeedFovBonus>0)
            {
                float u=Mathf.Clamp01((float)((speedSource.Motion.ForwardSpeed-RunSpeedProfiles.Player.Start)/System.Math.Max(.01,RunSpeedProfiles.Player.Maximum-RunSpeedProfiles.Player.Start)));
                speedFovBonus=Mathf.Lerp(speedFovBonus,maxSpeedFovBonus*u,1-Mathf.Exp(-4f*(float)delta));
            }
            float blend=1f;
            if(settlingIntro)
            {
                introHandoffElapsed+=Mathf.Min((float)delta,.05f);
                blend=Mathf.SmoothStep(0,1,introHandoffElapsed/IntroHandoffSeconds);
                settlingIntro=introHandoffElapsed<IntroHandoffSeconds;
            }
            transform.position=anchor+Vector3.Lerp(IntroEndOffset+Vector3.up*introRoofLift,offset,blend);
            transform.LookAt(anchor+Vector3.forward*Mathf.Lerp(IntroEndLookAhead,lookAhead,blend));
            SetFramedFov(Mathf.Lerp(IntroEndFov,baseFieldOfView+speedFovBonus,blend));
        }
        /// <summary>Raised arc from the porch to the follow line, then a short descent once the stage is gone.</summary>
        private void PoseIntro(float k)
        {
            Vector3 focus=introFocus==null?target.position:new Vector3(introFocus.position.x,target.position.y,introFocus.position.z);
            Vector3 center=Vector3.Lerp(focus,Follow(target.position),k);
            Vector3 endOffset=IntroEndOffset;
            float yaw0=Mathf.Atan2(introOffset.x,introOffset.z),yaw1=Mathf.Atan2(endOffset.x,endOffset.z);if(yaw1<yaw0)yaw1+=Mathf.PI*2;
            float r0=new Vector2(introOffset.x,introOffset.z).magnitude,r1=new Vector2(endOffset.x,endOffset.z).magnitude;
            float yaw=Mathf.Lerp(yaw0,yaw1,k);
            float sideRadius=Mathf.Lerp(r0,introSideRadius,k);
            float depthRadius=Mathf.Lerp(r0,r1,k);
            // Hold the raised view until RunEntryController removes the house so
            // both the camera and its view of the runner clear the roof.
            float roofClearance=Mathf.SmoothStep(0,1,(k-.30f)/.34f);
            float height=Mathf.Lerp(introOffset.y,endOffset.y,k)+introRoofLift*roofClearance;
            transform.position=k>=1?Follow(target.position)+endOffset+Vector3.up*introRoofLift:center+new Vector3(Mathf.Sin(yaw)*sideRadius,height,Mathf.Cos(yaw)*depthRadius);
            Vector3 startLook=focus+Vector3.Lerp(introLookOffset,introSheetLookOffset,Mathf.SmoothStep(0,1,sheetBlend));
            Vector3 chase=Vector3.Lerp(startLook,focus,Mathf.SmoothStep(0,1,k*3));
            transform.LookAt(Vector3.Lerp(chase,Follow(target.position)+Vector3.forward*IntroEndLookAhead,Mathf.SmoothStep(0,1,(k-.50f)/.50f)));
            SetFramedFov(Mathf.Lerp(introFieldOfView,IntroEndFov,k),k);
        }
        private void SetFramedFov(float verticalFov,float gameBlend=1f)
        {
            if(view==null)return;
            float aspect=view.aspect;
            if(aspect>0&&aspect<referencePortraitAspect)
            {
                float tangent=Mathf.Tan(verticalFov*Mathf.Deg2Rad*.5f);
                float widthScale=Mathf.Lerp(1f,referencePortraitAspect/aspect,gameBlend);
                verticalFov=2f*Mathf.Atan(tangent*widthScale)*Mathf.Rad2Deg;
            }
            if(!Mathf.Approximately(view.fieldOfView,verticalFov))view.fieldOfView=verticalFov;
        }
        public void Snap(){if(target!=null){speedFovBonus=0;settlingIntro=false;transform.position=Follow(target.position)+offset;transform.LookAt(Follow(target.position)+Vector3.forward*lookAhead);SetFramedFov(baseFieldOfView);}}
        public void ApplyOriginShift(float metres)=>transform.position-=Vector3.forward*metres;
    }
}
