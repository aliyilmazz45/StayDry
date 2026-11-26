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
  [SerializeField]private RectTransform safeArea;
  [Tooltip("Gameplay HUD groups hidden while a full menu is open (presentation only).")]
  [SerializeField]private CanvasGroup[] gameplayGroups;
  [Tooltip("Boost sheet group kept invisible under the home/settings screens.")]
  [SerializeField]private CanvasGroup preparationGroup;
  [SerializeField]private RectTransform[] cards;
  [SerializeField]private UnityEngine.UI.Text balance,playLabel,settingsStatus,soundLabel,hapticsLabel,hint;
  [SerializeField]private UnityEngine.UI.Slider volume;
  private bool syncing;private bool backHome;
  public bool HomeOpen{get;private set;}public bool SettingsOpen{get;private set;}
  private void OnEnable(){if(session==null)return;session.Session.StateChanged+=Phase;if(profile!=null)profile.Changed+=Refresh;if(boosts!=null)boosts.Changed+=Refresh;HomeOpen=session.Session.State==RunState.Ready&&!SettingsOpen;session.SetMenuBlock(this,HomeOpen||SettingsOpen);Refresh();}
  private void OnDisable(){if(session!=null){session.Session.StateChanged-=Phase;session.SetMenuBlock(this,false);}if(profile!=null)profile.Changed-=Refresh;if(boosts!=null)boosts.Changed-=Refresh;}
  private void Phase(RunState s){Refresh();}
  public void Play(){if(!HomeOpen||SettingsOpen||session==null)return;HomeOpen=false;session.SetMenuBlock(this,false);if(session.Session.State==RunState.Paused)session.Resume();else if(boosts!=null)boosts.OpenPreparation();Refresh();}
  public void Home(){if(session==null||SettingsOpen||(shop!=null&&shop.IsOpen))return;if(session.Session.CanCancelEntry&&boosts!=null)boosts.CancelEntry();if(boosts!=null&&boosts.CanCancel)boosts.CancelPreparation();if(session.Session.State==RunState.Lost)session.ShowResults();session.Pause();HomeOpen=true;session.SetMenuBlock(this,true);Refresh();}
  public void OpenSettings(){if(session==null||SettingsOpen||(shop!=null&&shop.IsOpen))return;backHome=HomeOpen;session.Pause();SettingsOpen=true;session.SetMenuBlock(this,true);Refresh();}
  public void CloseSettings(){if(!SettingsOpen)return;SettingsOpen=false;HomeOpen=backHome;session.SetMenuBlock(this,HomeOpen);Refresh();}
  public void Resume(){if(HomeOpen||SettingsOpen||(boosts!=null&&boosts.IsOpen))return;session.Resume();Refresh();}
  public void NewRun(){if(HomeOpen||SettingsOpen)return;if(boosts!=null)boosts.OpenPreparation();Refresh();}
  public void ToggleSound(){if(profile?.Store==null||!SettingsOpen)return;var p=profile.Store.Current;profile.SetPreferences(!p.sound,p.volume,p.haptics);}
  public void ToggleHaptics(){if(profile?.Store==null||!SettingsOpen)return;var p=profile.Store.Current;profile.SetPreferences(p.sound,p.volume,!p.haptics);}
  public void SetVolume(float value){if(syncing||!SettingsOpen||profile?.Store==null)return;var p=profile.Store.Current;profile.SetPreferences(p.sound,Mathf.Clamp01(value),p.haptics);}
  private void Update(){Refresh();if(safeArea!=null&&Screen.width>0&&Screen.height>0){var s=Screen.safeArea;safeArea.anchorMin=new Vector2(s.xMin/Screen.width,s.yMin/Screen.height);safeArea.anchorMax=new Vector2(s.xMax/Screen.width,s.yMax/Screen.height);safeArea.offsetMin=safeArea.offsetMax=Vector2.zero;if(cards!=null)foreach(var c in cards)if(c!=null)c.localScale=Vector3.one*Mathf.Max(.1f,Mathf.Min(1,Mathf.Min((safeArea.rect.width-24)/500,(safeArea.rect.height-24)/680)));}}
  private void Refresh()
  {
   if(session==null)return;var s=session.Session;bool prep=boosts!=null&&boosts.IsOpen,shopping=shop!=null&&shop.IsOpen;
   if(resultsNavigation!=null)resultsNavigation.SetActive(s.State==RunState.Results&&!prep&&!HomeOpen&&!SettingsOpen);
   if(preparationNavigation!=null)preparationNavigation.SetActive(prep&&!shopping&&!HomeOpen&&!SettingsOpen);
   if(homePanel!=null)homePanel.SetActive(HomeOpen&&!SettingsOpen);if(settingsPanel!=null)settingsPanel.SetActive(SettingsOpen);if(pausePanel!=null)pausePanel.SetActive(s.State==RunState.Paused&&!HomeOpen&&!SettingsOpen&&!prep&&!shopping);
   if(playLabel!=null)playLabel.text=s.State==RunState.Paused?"DEVAM ET":"OYNA";
   bool menu=HomeOpen||SettingsOpen||prep||shopping;
   if(gameplayGroups!=null)foreach(var g in gameplayGroups)if(g!=null){g.alpha=menu?0:1;g.blocksRaycasts=!menu;g.interactable=!menu;}
   if(preparationGroup!=null){bool hide=HomeOpen||SettingsOpen;preparationGroup.alpha=hide?0:1;preparationGroup.blocksRaycasts=!hide;preparationGroup.interactable=!hide;}
   if(profile?.Store!=null){var p=profile.Store.Current;if(balance!=null)balance.text=$"{p.gold} ALTIN   ·   {p.gems} ELMAS";if(soundLabel!=null)soundLabel.text=p.sound?"Ses: açık":"Ses: kapalı";if(hapticsLabel!=null)hapticsLabel.text=p.haptics?"Titreşim: açık":"Titreşim: kapalı";if(settingsStatus!=null)settingsStatus.text=string.IsNullOrEmpty(profile.Message)?"Ayarlar bu cihazda saklanır.\nPC'de titreşim önizlemesi yoktur.":profile.Message;if(volume!=null){syncing=true;volume.SetValueWithoutNotify(p.volume);syncing=false;}}
   bool showHint=s.State==RunState.Running&&!HomeOpen&&!SettingsOpen&&s.ActiveSeconds<12;if(hintPanel!=null)hintPanel.SetActive(showHint);if(hint!=null)hint.text=s.ActiveSeconds<5?"SAĞA / SOLA KAYDIR\nHer kaydırma bir şerit":"SU GELDİĞİ YÖNE ŞEMSİYE\nSağ alttaki barı sürükle";
  }
 }
}
