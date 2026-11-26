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
        private EncounterPlan plan;
        public bool CanPresent
        {
            get
            {
                if(!isActiveAndEnabled||text==null||panel==null||!text.isActiveAndEnabled||text.font==null||text.color.a<.95f||Screen.width<=0||Screen.height<=0)return false;
                var canvas=text.canvas;if(canvas==null||!canvas.isActiveAndEnabled||canvas.renderMode!=RenderMode.ScreenSpaceOverlay)return false;
                if(text.fontSize*canvas.scaleFactor<9)return false;
                foreach(var group in text.GetComponentsInParent<CanvasGroup>(true))if(group!=panel&&group.enabled&&group.alpha<.95f)return false;
                var rect=text.rectTransform;rect.GetWorldCorners(corners);var safe=Screen.safeArea;
                if(rect.rect.width<80||rect.rect.height<30)return false;
                foreach(var p in corners)if(p.x<safe.xMin-1||p.x>safe.xMax+1||p.y<safe.yMin-1||p.y>safe.yMax+1)return false;
                return true;
            }
        }
        public bool IsShowing(EncounterPlan value)=>CanPresent&&panel.alpha>=.95f&&object.ReferenceEquals(plan,value);
        public void Show(EncounterPlan value){plan=value;Refresh();}
        public void Clear(){plan=null;if(panel!=null)panel.alpha=0;}
        private void Update()=>Refresh();
        private void Refresh()
        {
            if(panel==null||text==null||session==null)return;
            bool visible=plan!=null&&session.Session.ActiveSeconds<=plan.LeaseEndAt&&session.Session.State!=RunState.Lost&&session.Session.State!=RunState.Results;
            panel.alpha=visible?1:0;if(!visible)return;
            int side=TrafficRules.Side(plan.Pattern);string direction=side<0?"SOL":side>0?"SAĞ":"İKİ TARAF";
            string vehicle=TrafficRules.Kind(plan.Pattern)==StayDry.Splash.VehicleKind.Motorcycle?"MOTOR":TrafficRules.Kind(plan.Pattern)==StayDry.Splash.VehicleKind.Car?"OTOMOBİL":"MİNİBÜS";
            double remaining=System.Math.Max(0,plan.WaveAt-session.Session.ActiveSeconds);
            text.text=$"{direction} · {vehicle}\n"+(remaining>0?$"SUYA GİRİŞ {remaining:0.0} sn":"SU DALGASI");
        }
    }
}
