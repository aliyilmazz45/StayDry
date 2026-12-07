using System.Collections.Generic;
using UnityEngine;
using StayDry.Run;
namespace StayDry.Traffic
{
    public sealed class EncounterWarningView : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private UnityEngine.UI.Text text;
        [SerializeField] private CanvasGroup panel;
        private readonly Vector3[] corners=new Vector3[4];
        private readonly List<CanvasGroup> parentGroups=new List<CanvasGroup>(4);
        private EncounterPlan plan,nextPlan;
        private long lastPlanIdx=-1,lastNextIdx=-1;
        private int lastTenths=-999;
        public bool CanPresent
        {
            get
            {
                if(!isActiveAndEnabled||text==null||panel==null||!text.isActiveAndEnabled||text.font==null||text.color.a<.95f||Screen.width<=0||Screen.height<=0)return false;
                var canvas=text.canvas;if(canvas==null||!canvas.isActiveAndEnabled||canvas.renderMode!=RenderMode.ScreenSpaceOverlay)return false;
                if(text.fontSize*canvas.scaleFactor<9)return false;
                parentGroups.Clear();text.GetComponentsInParent(true,parentGroups);
                for(int i=0;i<parentGroups.Count;i++){var group=parentGroups[i];if(group!=panel&&group.enabled&&group.alpha<.95f)return false;}
                var rect=text.rectTransform;rect.GetWorldCorners(corners);var safe=Screen.safeArea;
                if(rect.rect.width<80||rect.rect.height<30)return false;
                for(int i=0;i<4;i++){var p=corners[i];if(p.x<safe.xMin-1||p.x>safe.xMax+1||p.y<safe.yMin-1||p.y>safe.yMax+1)return false;}
                return true;
            }
        }
        public bool IsShowing(EncounterPlan value)=>CanPresent&&panel.alpha>=.95f&&object.ReferenceEquals(plan,value);
        private void OnEnable(){if(session!=null)session.Session.StateChanged+=OnStateChanged;lastPlanIdx=-1;Refresh();}
        private void OnDisable(){if(session!=null)session.Session.StateChanged-=OnStateChanged;}
        private void OnStateChanged(RunState state)=>Refresh();
        public void Show(EncounterPlan value,EncounterPlan secondary=null){plan=value;nextPlan=secondary;Refresh();}
        public void Clear(){plan=null;nextPlan=null;lastPlanIdx=-1;lastNextIdx=-1;lastTenths=-999;if(panel!=null)panel.alpha=0;}
        private void Update()=>Refresh();
        private static string FormatTag(TrafficPattern p)
        {
            int side=TrafficRules.Side(p);string direction=side<0?"SOL":side>0?"SAĞ":"İKİ TARAF";
            string vehicle=TrafficRules.Kind(p)==StayDry.Splash.VehicleKind.Motorcycle?"MOTOR":TrafficRules.Kind(p)==StayDry.Splash.VehicleKind.Car?"OTOMOBİL":"MİNİBÜS";
            return $"{direction} · {vehicle}";
        }
        private void Refresh()
        {
            if(panel==null||text==null||session==null)return;
            var st=session.Session.State;
            double now=session.Session.ActiveSeconds;
            bool visible=plan!=null&&now<=plan.LeaseEndAt&&st!=RunState.Paused&&st!=RunState.Ready&&st!=RunState.Lost&&st!=RunState.Results;
            float targetAlpha=visible?1:0;
            if(panel.alpha!=targetAlpha)panel.alpha=targetAlpha;
            if(!visible)return;
            double remaining=System.Math.Max(0,plan.WaveAt-now);
            int tenths=remaining>0?(int)System.Math.Round(remaining*10):-1;
            long nextIdx=nextPlan!=null&&now<=nextPlan.WaterEndAt?nextPlan.Index:-1;
            if(plan.Index==lastPlanIdx&&nextIdx==lastNextIdx&&tenths==lastTenths)return;
            lastPlanIdx=plan.Index;lastNextIdx=nextIdx;lastTenths=tenths;
            string line1=$"{FormatTag(plan.Pattern)} · "+(remaining>0?$"{remaining:0.0} sn":"DALGA!");
            string line2=nextIdx>=0?$"SONRAKİ: {FormatTag(nextPlan.Pattern)}":(remaining>0?"SUYA GİRİŞ":"SU DALGASI");
            text.text=line1+"\n"+line2;
        }
    }
}
