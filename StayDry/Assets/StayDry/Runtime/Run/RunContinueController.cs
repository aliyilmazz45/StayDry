using UnityEngine;
using StayDry.Persistence;
using StayDry.Health;
using StayDry.Input;
using StayDry.Umbrella;
using StayDry.Equipment;
using StayDry.Traffic;
using StayDry.Splash;
using StayDry.World;
namespace StayDry.Run
{
 public sealed class RunContinueController:MonoBehaviour
 {
  [SerializeField] private RunSessionController session;
  [SerializeField] private PlayerProfileController profile;
  [SerializeField] private RunHealthController health;
  [SerializeField] private RunInputRouter input;
  [SerializeField] private UmbrellaController umbrella;
  [SerializeField] private RunBoostController boosts;
  [SerializeField] private TrafficController traffic;
  [SerializeField] private SplashWorldController splash;
  [SerializeField] private EndlessWorldController world;
  [SerializeField] private EncounterDirectorController director;
  [SerializeField] private bool requireWorldBindings=true;
  public const double FanSeconds=2.5,ProtectionSeconds=2;
  private bool busy;
  public double Progress=>session==null?0:System.Math.Min(1,session.Session.StateSeconds/FanSeconds);
  public RunSessionController Clock=>session;
  public RunHealthController Health=>health;
  public int Gems=>profile==null||profile.Store==null?0:profile.Store.Current.gems;
  public bool FanActive=>session!=null&&session.Session.EffectiveState==RunState.Fan;
  private bool Bound=>session!=null&&profile!=null&&health!=null&&input!=null&&umbrella!=null&&boosts!=null&&health.isActiveAndEnabled&&profile.isActiveAndEnabled&&input.isActiveAndEnabled&&umbrella.isActiveAndEnabled&&(!requireWorldBindings||(traffic!=null&&traffic.isActiveAndEnabled&&splash!=null&&splash.isActiveAndEnabled&&world!=null&&world.isActiveAndEnabled&&director!=null&&director.isActiveAndEnabled));
  private void OnEnable(){if(session==null)return;session.BindContinueOwner(this);session.CompletedStep+=Step;session.Session.StateChanged+=Phase;Phase(session.Session.State);}
  private void OnDisable(){if(session!=null){session.CompletedStep-=Step;session.Session.StateChanged-=Phase;if(session.Session.State==RunState.Fan)session.Pause();}}
  private void Phase(RunState state){if(state==RunState.Lost&&session.Session.ContinueUsed)session.ShowResults();}
  private void Step(RunStep step){if(session.Session.State!=RunState.Fan)return;if(!Bound){session.Pause();return;}health.SetFanProgress(Progress);if(Progress>=1)TryCompleteFan();}
  public bool TryCompleteFan(){if(busy||!Bound||session.Session.State!=RunState.Fan||session.Session.StateSeconds+1e-9<FanSeconds)return false;busy=true;try{input.ResetInputs();umbrella.ResetForContinue();health.FinishFan(ProtectionSeconds);return session.ExitPaidFan(this);}finally{busy=false;}}
  public string Message {get;private set;}="";
  public bool CanContinue=>isActiveAndEnabled&&!busy&&Bound&&session.Session.State==RunState.Lost&&!session.Session.ContinueUsed&&health.State.IsDepleted&&health.RunId==session.Session.RunId&&profile.Store!=null&&profile.Store.Current.gems>0&&!profile.Store.Current.continueUsed;
  public bool TryContinue()
  {
   if(!CanContinue)return false;busy=true;
   try{if(!profile.SpendContinue(session.Session.RunId)){Message=profile.Message;return false;}if(!session.EnterPaidFan(this))throw new System.InvalidOperationException("Paid fan transition failed");boosts.CloseForContinue();input.ResetInputs();umbrella.ResetForContinue();if(traffic!=null)traffic.ClearForContinue();if(splash!=null)splash.ClearForContinue();if(world!=null)world.ClearForContinue();if(director!=null)director.ClearForContinue();health.SetFanProgress(0);Message="";return true;}finally{busy=false;}
  }
 }
}
