using UnityEngine;
using StayDry.Runner;
namespace StayDry.Run
{
 public sealed class RunContinueView:MonoBehaviour
 {
  [SerializeField] private RunContinueController flow;
  [SerializeField] private RunnerController runner;
  [SerializeField] private RectTransform safeArea,card,fanCard,progressFill;
  [SerializeField] private GameObject choice,fanPanel,fanModel;
  [SerializeField] private UnityEngine.UI.Text status,fanText,pauseText,protectionText;
  [SerializeField] private UnityEngine.UI.Button continueButton;
  private FanRig rig;
  private void Update()
  {
   if(flow==null||flow.Clock==null||choice==null)return;var session=flow.Clock.Session;bool fan=flow.FanActive;
   choice.SetActive(session.State==RunState.Lost&&!session.ContinueUsed);fanPanel.SetActive(fan);if(fanModel!=null){fanModel.SetActive(fan);if(fan&&runner!=null){var p=runner.transform.position;fanModel.transform.SetPositionAndRotation(FanRig.BaseFor(p),FanRig.FacingFor(p)*Quaternion.Euler(0,0,Mathf.Sin((float)session.StateSeconds*30)*.6f));if(rig==null)rig=fanModel.GetComponent<FanRig>();if(rig!=null)rig.Pose(session.StateSeconds);}}
   continueButton.interactable=flow.CanContinue;status.text=string.IsNullOrEmpty(flow.Message)?$"Elmas: {flow.Gems} · {(flow.Gems>0?"Devam etmek isteğe bağlıdır.":"Yeterli elmas yok; koşuyu bitirebilirsin.")}":flow.Message;
   fanText.text=$"FAN · %{flow.Progress*100:0} KURU\n{(session.State==RunState.Paused?"DURAKLATILDI":"100 cana dönüyorsun")}";pauseText.text=session.State==RunState.Paused?"Devam et":"Duraklat";progressFill.anchorMax=new Vector2((float)flow.Progress,1);
   double remaining=flow.Health.ProtectionRemaining;protectionText.gameObject.SetActive(!fan&&remaining>0&&session.EffectiveState==RunState.Running);protectionText.text=$"KORUMA · {remaining:0.0} sn";
   if(Screen.width>0&&Screen.height>0){var safe=Screen.safeArea;safeArea.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);safeArea.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);safeArea.offsetMin=safeArea.offsetMax=Vector2.zero;float scale=Mathf.Max(.1f,Mathf.Min(1,Mathf.Min((safeArea.rect.width-24)/500,(safeArea.rect.height-24)/700)));card.localScale=fanCard.localScale=Vector3.one*scale;fanCard.anchoredPosition=new Vector2(0,185*scale);}
  }
  private void OnDisable(){if(fanModel!=null)fanModel.SetActive(false);}
  public void Continue(){if(flow!=null)flow.TryContinue();}
  public void Results(){if(flow!=null)flow.Clock.ShowResults();}
  public void TogglePause(){if(flow==null)return;var s=flow.Clock;if(s.Session.State==RunState.Paused)s.Resume();else s.Pause();}
 }
}
