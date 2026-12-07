using UnityEngine;
using StayDry.Equipment;
using StayDry.Persistence;
using StayDry.Shop;
using StayDry.Runner;
namespace StayDry.Run
{
 [DisallowMultipleComponent,DefaultExecutionOrder(600)]
 public sealed class RunFlowController:MonoBehaviour
 {
  [SerializeField]private RunSessionController session;
  [SerializeField]private RunBoostController boosts;
  [SerializeField]private PlayerProfileController profile;
  [SerializeField]private RunShopController shop;
  [SerializeField]private RunnerController runner;
  [SerializeField]private GameObject homePanel,settingsPanel,pausePanel,hintPanel,preparationNavigation,resultsNavigation;
  [SerializeField]private GameObject resumeCountdownPanel;
  [SerializeField]private UnityEngine.UI.Text resumeCountdownText,resumeCountdownCaption;
  [SerializeField,Min(0)]private float resumeCountdownDuration=3f;
  [SerializeField]private RectTransform safeArea;
  [Tooltip("Gameplay HUD groups hidden while a full menu is open (presentation only).")]
  [SerializeField]private CanvasGroup[] gameplayGroups;
  [Tooltip("Boost sheet group kept invisible under the home/settings screens.")]
  [SerializeField]private CanvasGroup preparationGroup;
  [SerializeField]private RectTransform[] cards;
  [SerializeField]private UnityEngine.UI.Text balance,playLabel,settingsStatus,soundLabel,hapticsLabel,hint;
  [SerializeField]private UnityEngine.UI.Slider volume;
  private bool syncing;private bool backHome;
  private float resumeCountdown;
  private int lastCountdownDigit=-1,lastScreenW,lastScreenH;
  private long lastProfileVersion=-1;
  private string lastProfileMsg;
  private Rect lastSafeArea;
  public bool HomeOpen{get;private set;}public bool SettingsOpen{get;private set;}
  public bool ResumeCountdownActive=>resumeCountdown>0f;
  public int ResumeCountdownSeconds=>resumeCountdown>0f?Mathf.CeilToInt(resumeCountdown):0;
  private void OnEnable(){if(session==null)return;session.Session.StateChanged+=Phase;if(profile!=null)profile.Changed+=Refresh;if(boosts!=null)boosts.Changed+=Refresh;resumeCountdown=0f;lastCountdownDigit=-1;lastProfileVersion=-1;if(hintPanel!=null)hintPanel.SetActive(false);HomeOpen=session.Session.State==RunState.Ready&&!SettingsOpen;session.SetMenuBlock(this,HomeOpen||SettingsOpen);Refresh();}
  private void OnDisable(){resumeCountdown=0f;lastCountdownDigit=-1;if(session!=null){session.Session.StateChanged-=Phase;session.SetMenuBlock(this,false);}if(profile!=null)profile.Changed-=Refresh;if(boosts!=null)boosts.Changed-=Refresh;}
  private void OnApplicationFocus(bool focused){if(!focused&&resumeCountdown>0f)CancelResumeCountdown();}
  private void Phase(RunState s){if(s!=RunState.Paused&&resumeCountdown>0f){resumeCountdown=0f;lastCountdownDigit=-1;session.SetMenuBlock(this,HomeOpen||SettingsOpen);}Refresh();}
  public void Play(){if(!HomeOpen||SettingsOpen||session==null)return;HomeOpen=false;session.SetMenuBlock(this,false);if(boosts!=null)boosts.OpenPreparation();Refresh();}
  public void Home(){if(session==null||SettingsOpen||(shop!=null&&shop.IsOpen))return;resumeCountdown=0f;lastCountdownDigit=-1;profile?.Flush();if(session.Session.CanCancelEntry&&boosts!=null)boosts.CancelEntry();if(boosts!=null&&boosts.IsOpen)boosts.CloseForHome();session.ReturnHome();HomeOpen=true;session.SetMenuBlock(this,true);Refresh();}
  public void OpenSettings(){if(session==null||SettingsOpen||(shop!=null&&shop.IsOpen))return;resumeCountdown=0f;lastCountdownDigit=-1;backHome=HomeOpen;session.Pause();SettingsOpen=true;session.SetMenuBlock(this,true);Refresh();}
  public void CloseSettings(){if(!SettingsOpen)return;SettingsOpen=false;HomeOpen=backHome;session.SetMenuBlock(this,HomeOpen);Refresh();}
  public void CancelResumeCountdown(){if(resumeCountdown<=0f)return;resumeCountdown=0f;lastCountdownDigit=-1;if(session!=null)session.SetMenuBlock(this,HomeOpen||SettingsOpen);Refresh();}
  public void Resume()
  {
   if(HomeOpen||SettingsOpen||(boosts!=null&&boosts.IsOpen)||session==null)return;
   if(session.Session.State!=RunState.Paused)return;
   if(resumeCountdown>0f)return;
   var eff=session.Session.EffectiveState;
   if(resumeCountdownDuration>0f&&(eff==RunState.Running||eff==RunState.Fan))
   {
    resumeCountdown=resumeCountdownDuration;lastCountdownDigit=-1;
    session.SetMenuBlock(this,true);
    Refresh();
    return;
   }
   session.Resume();Refresh();
  }
  public void NewRun(){if(HomeOpen||SettingsOpen)return;resumeCountdown=0f;lastCountdownDigit=-1;if(session!=null)session.SetMenuBlock(this,false);if(boosts!=null)boosts.OpenPreparation();Refresh();}
  public void ToggleSound(){if(profile?.Store==null||!SettingsOpen)return;var st=profile.Store;profile.SetPreferences(!st.Sound,st.Volume,st.Haptics);}
  public void ToggleHaptics(){if(profile?.Store==null||!SettingsOpen)return;var st=profile.Store;profile.SetPreferences(st.Sound,st.Volume,!st.Haptics);}
  public void SetVolume(float value){if(syncing||!SettingsOpen||profile?.Store==null)return;var st=profile.Store;profile.SetPreferences(st.Sound,Mathf.Clamp01(value),st.Haptics);}
  private void Update()
  {
   if(resumeCountdown>0f)
   {
    if(session==null||session.Session.State!=RunState.Paused||HomeOpen||SettingsOpen||(boosts!=null&&boosts.IsOpen))
    {
     CancelResumeCountdown();
    }
    else
    {
     resumeCountdown-=Mathf.Min(Time.unscaledDeltaTime,.1f);
     if(resumeCountdown<=0f)
     {
      resumeCountdown=0f;lastCountdownDigit=-1;
      session.SetMenuBlock(this,false);
      session.Resume();
      Refresh();
     }
     else
     {
      UpdateCountdownVisual();
     }
    }
   }
   if(safeArea!=null&&Screen.width>0&&Screen.height>0)
   {
    var s=Screen.safeArea;
    if(s!=lastSafeArea||Screen.width!=lastScreenW||Screen.height!=lastScreenH)
    {
     lastSafeArea=s;lastScreenW=Screen.width;lastScreenH=Screen.height;
     safeArea.anchorMin=new Vector2(s.xMin/Screen.width,s.yMin/Screen.height);safeArea.anchorMax=new Vector2(s.xMax/Screen.width,s.yMax/Screen.height);safeArea.offsetMin=safeArea.offsetMax=Vector2.zero;
     if(cards!=null)
     {
      float sc=Mathf.Max(.1f,Mathf.Min(1,Mathf.Min((safeArea.rect.width-24)/500,(safeArea.rect.height-24)/680)));
      var vec=Vector3.one*sc;
      for(int i=0;i<cards.Length;i++)if(cards[i]!=null)cards[i].localScale=vec;
     }
    }
   }
  }
  private void UpdateCountdownVisual()
  {
   if(resumeCountdownPanel!=null&&!resumeCountdownPanel.activeSelf)resumeCountdownPanel.SetActive(true);
   int digit=Mathf.Clamp(Mathf.CeilToInt(resumeCountdown),1,9);
   if(resumeCountdownText!=null)
   {
    if(digit!=lastCountdownDigit){lastCountdownDigit=digit;resumeCountdownText.text=digit.ToString();}
    float frac=resumeCountdown-Mathf.Floor(resumeCountdown);
    if(frac<=0.0001f)frac=1f;
    float pop=1f+.28f*Mathf.SmoothStep(0f,1f,Mathf.Clamp01((frac-.65f)/.35f));
    resumeCountdownText.rectTransform.localScale=Vector3.one*pop;
   }
   if(resumeCountdownCaption!=null&&resumeCountdownCaption.text!="HAZIR OL")resumeCountdownCaption.text="HAZIR OL";
  }
  private static void SetActiveIfChanged(GameObject go,bool active){if(go!=null&&go.activeSelf!=active)go.SetActive(active);}
  private void Refresh()
  {
   if(session==null)return;var s=session.Session;bool prep=boosts!=null&&boosts.IsOpen,shopping=shop!=null&&shop.IsOpen,counting=resumeCountdown>0f;
   SetActiveIfChanged(hintPanel,false);
   SetActiveIfChanged(resultsNavigation,s.State==RunState.Results&&!prep&&!HomeOpen&&!SettingsOpen);
   SetActiveIfChanged(preparationNavigation,prep&&!shopping&&!HomeOpen&&!SettingsOpen);
   SetActiveIfChanged(homePanel,HomeOpen&&!SettingsOpen);
   SetActiveIfChanged(settingsPanel,SettingsOpen);
   SetActiveIfChanged(pausePanel,s.State==RunState.Paused&&!counting&&!HomeOpen&&!SettingsOpen&&!prep&&!shopping);
   SetActiveIfChanged(resumeCountdownPanel,counting);
   if(counting)UpdateCountdownVisual();
   if(playLabel!=null&&playLabel.text!="OYNA")playLabel.text="OYNA";
   bool menu=HomeOpen||SettingsOpen||prep||shopping;
   if(gameplayGroups!=null)for(int i=0;i<gameplayGroups.Length;i++){var g=gameplayGroups[i];if(g==null)continue;float a=menu?0:1;bool inter=!menu&&!counting;if(g.alpha!=a)g.alpha=a;if(g.blocksRaycasts!=inter)g.blocksRaycasts=inter;if(g.interactable!=inter)g.interactable=inter;}
   if(preparationGroup!=null){bool hide=HomeOpen||SettingsOpen;float a=hide?0:1;if(preparationGroup.alpha!=a)preparationGroup.alpha=a;if(preparationGroup.blocksRaycasts==hide)preparationGroup.blocksRaycasts=!hide;if(preparationGroup.interactable==hide)preparationGroup.interactable=!hide;}
   if(profile?.Store!=null)
   {
    var st=profile.Store;
    if(st.Version!=lastProfileVersion||profile.Message!=lastProfileMsg)
    {
     lastProfileVersion=st.Version;lastProfileMsg=profile.Message;
     if(balance!=null)balance.text=st.BestDistance>=1.0?$"REKOR: {st.BestDistance:0} m  ·  {st.Gold} ALTIN  ·  {st.Gems} ELMAS":$"{st.Gold} ALTIN   ·   {st.Gems} ELMAS";
     if(soundLabel!=null)soundLabel.text=st.Sound?"Ses: açık":"Ses: kapalı";
     if(hapticsLabel!=null)hapticsLabel.text=st.Haptics?"Titreşim: açık":"Titreşim: kapalı";
     if(settingsStatus!=null)settingsStatus.text=string.IsNullOrEmpty(profile.Message)?"Ayarlar bu cihazda saklanır.\nPC'de titreşim önizlemesi yoktur.":profile.Message;
     if(volume!=null){syncing=true;volume.SetValueWithoutNotify(st.Volume);syncing=false;}
    }
   }
  }
 }
}
