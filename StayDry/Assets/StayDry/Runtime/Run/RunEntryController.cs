using System;
using System.Collections.Generic;
using UnityEngine;
using StayDry.Equipment;
using StayDry.Runner;
using StayDry.Splash;
namespace StayDry.Run
{
    public sealed class RunEntryController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunBoostController boosts;
        [SerializeField] private RunnerController runner;
        [SerializeField] private Transform visualRoot,umbrellaPivot,openCanopyRoot,doorHinge;
        [SerializeField] private GameObject closedUmbrella,stage;
        [SerializeField] private SplashWorldController splash;
        [SerializeField] private Component[] runVisualOwners;
        [Header("House exit (cosmetic, opt-in)")]
        [SerializeField] private bool stageInReady;
        [SerializeField,Min(0)] private float exitDistance=7f;
        [SerializeField,Min(.1f)] private float exitSpeed=4.6f;
        /// <summary>Visual-only travel back from the start line: run out of the door with a short acceleration.</summary>
        public double ExitOffset(double t){if(!stageInReady)return 1.6*(1-EntryPose.At(t).Walk01);double a=.35,v=exitSpeed,s=t<=a?v*t*t/(2*a):v*(a*.5+(t-a));return Math.Max(0,exitDistance-s);}
        private Vector3 visualHome,pivotHome,canopyScale,stageHome;
        private Quaternion doorHome;
        private bool cached;
        private bool hidingRunVisuals;
        private readonly List<Renderer> previewRenderers=new List<Renderer>();
        public RunSessionController Clock=>session;
        private bool Bound=>session!=null&&boosts!=null&&visualRoot!=null&&umbrellaPivot!=null&&openCanopyRoot!=null&&doorHinge!=null&&closedUmbrella!=null&&stage!=null;
        private bool ShowingPorchPreview=>stageInReady&&cached&&Bound&&(session.Session.EffectiveState==RunState.Ready||(boosts!=null&&boosts.IsOpen));
        private void Awake(){if(Bound){visualHome=visualRoot.localPosition;pivotHome=umbrellaPivot.localPosition;canopyScale=openCanopyRoot.localScale;doorHome=doorHinge.localRotation;stageHome=stage.transform.localPosition;cached=true;}}
        private void OnEnable(){if(session==null)return;session.Stepped+=Step;session.Session.StateChanged+=Phase;if(boosts!=null)boosts.Changed+=OnBoostsChanged;Phase(session.Session.State);}
        private void OnDisable(){if(session!=null){session.Stepped-=Step;session.Session.StateChanged-=Phase;if(session.Session.CanCancelEntry)session.Pause();}if(boosts!=null)boosts.Changed-=OnBoostsChanged;SetRunVisualsHidden(false);Restore();}
        private void OnBoostsChanged(){if(session!=null)Phase(session.Session.State);}
        private void Restore()
        {
            if(!cached)return;
            if(visualRoot!=null)visualRoot.localPosition=visualHome;
            if(umbrellaPivot!=null)umbrellaPivot.localPosition=pivotHome;
            if(openCanopyRoot!=null){openCanopyRoot.localScale=canopyScale;openCanopyRoot.gameObject.SetActive(true);}
            if(closedUmbrella!=null)closedUmbrella.SetActive(false);
            if(stage!=null){stage.transform.localPosition=stageHome;stage.SetActive(false);}
            if(doorHinge!=null)doorHinge.localRotation=doorHome;
            if(runner!=null&&runner.Visual!=null)runner.Visual.SetAnimationPlaying(session!=null&&session.Session.State==RunState.Running);
        }
        private void Phase(RunState phase)
        {
            bool porch=ShowingPorchPreview&&!session.Session.CanCancelEntry;
            SetRunVisualsHidden(porch&&session.Session.EffectiveState!=RunState.Ready);
            if(session.Session.CanCancelEntry&&cached&&Bound)Render();else if(porch)RenderReady();else Restore();
        }
        private void SetRunVisualsHidden(bool hidden)
        {
            if(hidingRunVisuals==hidden)return;
            hidingRunVisuals=hidden;
            if(!hidden)
            {
                foreach(var renderer in previewRenderers)
                    if(renderer!=null)renderer.forceRenderingOff=false;
                previewRenderers.Clear();
                return;
            }

            // The run remains suspended so cancel can restore the same particles and hazards.
            if(splash!=null)splash.VisitRunRenderers(HideRenderer);
            if(runVisualOwners!=null)
                foreach(var owner in runVisualOwners)
                    if(owner!=null)
                        foreach(var renderer in owner.GetComponentsInChildren<Renderer>())
                            HideRenderer(renderer);
        }
        private void HideRenderer(Renderer renderer)
        {
            if(renderer.forceRenderingOff)return;
            renderer.forceRenderingOff=true;
            previewRenderers.Add(renderer);
        }
        private void RenderReady()
        {
            float anchorX=0f,anchorZ=0f;
            if(session.Session.EffectiveState!=RunState.Ready&&runner!=null)
            {
                anchorX=runner.transform.position.x;
                anchorZ=runner.transform.position.z;
            }
            stage.transform.localPosition=stageHome+Vector3.forward*anchorZ;
            stage.SetActive(true);
            var offset=new Vector3(-anchorX,0,-exitDistance);
            visualRoot.localPosition=visualHome+offset;umbrellaPivot.localPosition=pivotHome+offset;
            doorHinge.localRotation=doorHome*Quaternion.Euler(0,-85,0);openCanopyRoot.gameObject.SetActive(false);closedUmbrella.SetActive(true);
            closedUmbrella.transform.position=umbrellaPivot.position;closedUmbrella.transform.rotation=stageInReady?umbrellaPivot.rotation*Quaternion.Euler(180,0,0):umbrellaPivot.rotation;
        }
        private void LateUpdate(){if((ShowingPorchPreview||(cached&&Bound&&session.Session.CanCancelEntry))&&closedUmbrella.activeSelf){closedUmbrella.transform.position=umbrellaPivot.position;closedUmbrella.transform.rotation=stageInReady?umbrellaPivot.rotation*Quaternion.Euler(180,0,0):umbrellaPivot.rotation;}}
        private void Render()
        {
            stage.transform.localPosition=stageHome;
            var pose=EntryPose.At(session.Session.StateSeconds);stage.SetActive(true);double t=session.Session.StateSeconds;var offset=Vector3.back*(float)ExitOffset(t);visualRoot.localPosition=visualHome+offset;umbrellaPivot.localPosition=pivotHome+offset;
            float door=stageInReady?(float)(1-Smooth01((t-.9)/.5)):(float)pose.Door01;doorHinge.localRotation=doorHome*Quaternion.Euler(0,-85*door,0);
            closedUmbrella.SetActive(pose.Canopy01<.02);openCanopyRoot.gameObject.SetActive(pose.Canopy01>=.02);float width=(float)Mathf.Lerp(.08f,1,(float)pose.Canopy01);openCanopyRoot.localScale=Vector3.Scale(canopyScale,new Vector3(width,1,width));
            closedUmbrella.transform.position=umbrellaPivot.position;closedUmbrella.transform.rotation=stageInReady?umbrellaPivot.rotation*Quaternion.Euler(180,0,0):umbrellaPivot.rotation;
            if(runner!=null&&runner.Visual!=null)runner.Visual.SetAnimationPlaying(session.Session.State==RunState.Entering&&pose.Walk01<1);
        }
        private static double Smooth01(double x){x=Math.Max(0,Math.Min(1,x));return x*x*(3-2*x);}
        private void Step(RunStep step)
        {
            if(step.State!=RunState.Entering||session.Session.State!=RunState.Entering)return;
            if(!Bound||!cached){boosts?.CancelEntry("Giriş görünümü hazır değil. Tekrar deneyin.");return;}
            Render();if(EntryPose.At(session.Session.StateSeconds).Finished)Finish();
        }
        private bool Finish()
        {
            session.CompleteEntry();if(session.Session.State==RunState.Running){Restore();return true;}
            boosts.CancelEntry(boosts.StartFailureReason);return false;
        }
        public bool Skip()=>isActiveAndEnabled&&Bound&&cached&&session.Session.State==RunState.Entering&&Finish();
        public bool Cancel()=>isActiveAndEnabled&&boosts!=null&&boosts.CancelEntry();
        public void TogglePause(){if(session==null||!session.Session.CanCancelEntry)return;if(session.Session.State==RunState.Paused)session.Resume();else session.Pause();}
    }
}
