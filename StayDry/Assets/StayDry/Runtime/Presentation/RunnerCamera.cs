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
        private Vector3 Follow(Vector3 p)=>new Vector3(p.x*lateralFollow,p.y,p.z);
        [Header("Front intro (cosmetic, opt-in)")]
        [SerializeField] private bool introOrbit;
        [SerializeField] private Transform introFocus;
        [SerializeField] private Vector3 introOffset=new Vector3(1.3f,1.7f,4.6f);
        [SerializeField,Min(.1f)] private float introSeconds=1.7f;
        [SerializeField,Range(20,90)] private float introFieldOfView=52;
        [SerializeField] private Vector3 introLookOffset=new Vector3(0,-.2f,0);
        [SerializeField] private StayDry.Run.RunFlowController introFlow;
        [SerializeField] private Vector3 introSheetLookOffset=new Vector3(0,-2.9f,0);
        private float sheetBlend;
        private double activeDelta;
        private bool pendingSnap;
        private Camera view;private float baseFieldOfView;
        public bool InIntro {get;private set;}
        private void Awake(){view=GetComponent<Camera>();if(view!=null)baseFieldOfView=view.fieldOfView;}
        private void OnEnable(){if(session!=null){session.Stepped+=OnStep;session.Session.RunStarted+=OnRunStarted;}}
        private void OnDisable(){if(session!=null){session.Stepped-=OnStep;session.Session.RunStarted-=OnRunStarted;}}
        private void Start()=>Snap();
        private void OnRunStarted(System.Guid id)=>pendingSnap=true;
        private void OnStep(RunStep step)=>activeDelta=step.ActiveDeltaSeconds;
        private bool IntroProgress(out float k)
        {
            k=0;if(!introOrbit||session==null||target==null)return false;var phase=session.Session.EffectiveState;
            if(phase==RunState.Ready)return true;
            if(phase==RunState.Entering){k=Mathf.SmoothStep(0,1,(float)(session.Session.StateSeconds/introSeconds));return true;}
            return false;
        }
        private void LateUpdate()
        {
            if(IntroProgress(out float k)){pendingSnap=false;InIntro=true;bool sheet=introFlow!=null&&!introFlow.HomeOpen&&!introFlow.SettingsOpen&&session.Session.EffectiveState==RunState.Ready;sheetBlend=Mathf.MoveTowards(sheetBlend,sheet?1:0,Time.unscaledDeltaTime*3);PoseIntro(k);return;}
            if(InIntro){InIntro=false;if(view!=null)view.fieldOfView=baseFieldOfView;}
            // RunStarted subscribers may reset the actor after this camera's callback.
            if(pendingSnap){pendingSnap=false;Snap();return;}
            if(target==null||activeDelta<=0)return;
            transform.position=Vector3.Lerp(transform.position,Follow(target.position)+offset,1-Mathf.Exp(-response*(float)activeDelta));
            transform.LookAt(Follow(target.position)+Vector3.forward*lookAhead);
        }
        /// <summary>Arc from a front view of the character (and the house behind) to the follow pose; k=1 equals the follow pose exactly.</summary>
        private void PoseIntro(float k)
        {
            Vector3 focus=introFocus==null?target.position:new Vector3(introFocus.position.x,target.position.y,introFocus.position.z);
            Vector3 center=Vector3.Lerp(focus,Follow(target.position),k);
            float yaw0=Mathf.Atan2(introOffset.x,introOffset.z),yaw1=Mathf.Atan2(offset.x,offset.z);if(yaw1<yaw0)yaw1+=Mathf.PI*2;
            float r0=new Vector2(introOffset.x,introOffset.z).magnitude,r1=new Vector2(offset.x,offset.z).magnitude;
            float yaw=Mathf.Lerp(yaw0,yaw1,k),r=Mathf.Lerp(r0,r1,k),h=Mathf.Lerp(introOffset.y,offset.y,k)+Mathf.Sin(k*Mathf.PI)*1.4f;
            transform.position=center+new Vector3(Mathf.Sin(yaw)*r,h,Mathf.Cos(yaw)*r);
            Vector3 startLook=focus+Vector3.Lerp(introLookOffset,introSheetLookOffset,Mathf.SmoothStep(0,1,sheetBlend));Vector3 chase=Vector3.Lerp(startLook,focus,Mathf.Clamp01(k*3));transform.LookAt(Vector3.Lerp(chase,Follow(target.position)+Vector3.forward*lookAhead,Mathf.SmoothStep(0,1,(k-.55f)/.45f)));
            if(view!=null)view.fieldOfView=Mathf.Lerp(introFieldOfView,baseFieldOfView,k);
        }
        public void Snap(){if(target!=null){transform.position=Follow(target.position)+offset;transform.LookAt(Follow(target.position)+Vector3.forward*lookAhead);}}
        public void ApplyOriginShift(float metres)=>transform.position-=Vector3.forward*metres;
    }
}
