using StayDry.Run;
using StayDry.Runner;
using StayDry.Economy;
using UnityEngine;

namespace StayDry.Health
{
    public sealed class HealthHudView : MonoBehaviour
    {
        [SerializeField] private RunHealthController health;
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunnerController runner;
        [SerializeField] private RunnerKeyboardInput commands;
        [SerializeField] private RunCoinController coins;
        [SerializeField] private StayDry.Persistence.PlayerProfileController profile;
        [SerializeField] private StayDry.Splash.SplashWorldController splash;
        [SerializeField] private UnityEngine.UI.Text coinText;
        [SerializeField] private RectTransform safeArea;
        [SerializeField] private RectTransform fill;
        [SerializeField] private UnityEngine.UI.Image fillImage;
        [SerializeField] private UnityEngine.UI.Text healthText;
        [SerializeField] private UnityEngine.UI.Text wetnessText;
        [SerializeField] private UnityEngine.UI.Text distanceText;
        [SerializeField] private UnityEngine.UI.Text stateText;
        [SerializeField] private UnityEngine.UI.Text pauseText;
        [SerializeField] private GameObject lossOverlay;
        [SerializeField] private UnityEngine.UI.Text lossTitle;
        [SerializeField] private UnityEngine.UI.Text lossBody;
        [SerializeField] private GameObject resultsButton;
        private float refresh;
        private Rect lastSafe;
        private int lastW,lastH;
        private int lastHp=-1,lastCap=-1,lastWet=-1,lastDist=-1;
        private long lastCoins=-1;
        private RunState lastPhase=(RunState)(-1);
        private float lastDry=-1;
        private string lastHitCause="";

        private void OnEnable()
        {
            if(health!=null)health.Changed+=Refresh;
            if(coins!=null)coins.Changed+=Refresh;
            if(profile!=null)profile.Changed+=OnProfileChanged;
            if(splash!=null)splash.ContactResolved+=OnContact;
            if(session!=null){session.Session.StateChanged+=OnStateChanged;session.Session.RunStarted+=OnRunStarted;}
            lastHp=-1;lastPhase=(RunState)(-1);
            Refresh();
        }
        private void OnDisable()
        {
            if(health!=null)health.Changed-=Refresh;
            if(coins!=null)coins.Changed-=Refresh;
            if(profile!=null)profile.Changed-=OnProfileChanged;
            if(splash!=null)splash.ContactResolved-=OnContact;
            if(session!=null){session.Session.StateChanged-=OnStateChanged;session.Session.RunStarted-=OnRunStarted;}
        }
        private void OnRunStarted(System.Guid id){lastHitCause="";lastPhase=(RunState)(-1);}
        private void OnContact(StayDry.Splash.SplashWave wave,StayDry.Splash.WaveHit hit,double applied,double multiplier){if(applied>0)lastHitCause=ReturnLoopSummary.FormatHitCause(wave.Kind,wave.SourceSide);}
        private void OnProfileChanged(){if(session!=null&&(session.Session.State==RunState.Lost||session.Session.State==RunState.Results)){lastPhase=(RunState)(-1);Refresh();}}
        private void OnStateChanged(RunState state){if(state==RunState.Ready)lastHitCause="";Refresh();}
        private void Update()
        {
            if(safeArea!=null&&Screen.width>0&&Screen.height>0)
            {
                var safe=Screen.safeArea;
                if(safe!=lastSafe||Screen.width!=lastW||Screen.height!=lastH)
                {
                    lastSafe=safe;lastW=Screen.width;lastH=Screen.height;
                    safeArea.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);
                    safeArea.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);
                    safeArea.offsetMin=safeArea.offsetMax=Vector2.zero;
                }
            }
            refresh-=Time.unscaledDeltaTime;if(refresh>0)return;refresh=.1f;Refresh();
        }
        private void Refresh()
        {
            if(health==null||session==null||runner==null||healthText==null)return;
            var h=health.State;var phase=session.Session.State;float dry=(float)(1-h.Wetness01);
            int hp=(int)System.Math.Round(h.Current),cap=(int)System.Math.Round(h.Capacity),wet=(int)System.Math.Round(h.Wetness01*100);
            int dist=runner.Motion==null?0:(int)System.Math.Round(runner.Motion.FurthestDistance);
            long bal=coins==null?0:coins.Wallet.Balance;
            if(hp!=lastHp||cap!=lastCap){lastHp=hp;lastCap=cap;healthText.text=$"{h.Current:0} / {h.Capacity:0}";}
            if(wet!=lastWet){lastWet=wet;wetnessText.text=$"%{h.Wetness01*100:0} ISLAK";}
            if(dist!=lastDist){lastDist=dist;distanceText.text=$"{dist} m";}
            if(coinText!=null&&bal!=lastCoins){lastCoins=bal;coinText.text=bal.ToString();}
            if(Mathf.Abs(dry-lastDry)>.0005f){lastDry=dry;fill.anchorMax=new Vector2(dry,1);fillImage.color=Color.Lerp(new Color(.9f,.25f,.22f),new Color(.15f,.78f,.77f),dry);}
            if(phase!=lastPhase)
            {
                lastPhase=phase;
                stateText.text=phase==RunState.Paused?"DURAKLATILDI":phase==RunState.Lost?"KAYIP":phase==RunState.Results?"SONUÇ":phase==RunState.Running?"KOŞUYOR":"HAZIR";
                pauseText.text="II";
                bool ended=phase==RunState.Lost||phase==RunState.Results;
                if(lossOverlay.activeSelf!=ended)lossOverlay.SetActive(ended);
                if(ended)
                {
                    double runDist=runner.Motion==null?0:runner.Motion.FurthestDistance;
                    double bestDist=profile!=null?System.Math.Max(profile.BestDistance,runDist):runDist;
                    bool isNew=profile!=null&&profile.LastRunWasNewRecord;
                    lossTitle.text=phase==RunState.Lost?"TAMAMEN ISLANDIN":(isNew?"YENİ REKOR!":"KOŞU SONUCU");
                    var body=new System.Text.StringBuilder(160);
                    if(profile!=null&&profile.Store!=null)
                    {
                        var saved=profile.Store.Current;
                        body.Append(ReturnLoopSummary.FormatDistanceRecord(runDist,bestDist,isNew));
                        long runGold=coins==null?0:coins.Wallet.Balance;
                        body.Append($"\nBu koşu: +{runGold} altın  ·  Toplam: {saved.gold} altın");
                        if(!string.IsNullOrEmpty(lastHitCause))body.Append($"\nSon darbe: {lastHitCause}");
                        body.Append('\n').Append(ReturnLoopSummary.FormatCosmeticGoal(saved.gold,saved.unlocked));
                    }
                    else
                    {
                        body.Append($"En uzak mesafe: {runDist:0.0} m\nCan {h.Current:0.#}/{h.Capacity:0.#} · %{h.Wetness01*100:0} ıslak");
                        if(coins!=null)body.Append($"\nAltın: {coins.Wallet.Balance}");
                    }
                    lossBody.text=body.ToString();
                    resultsButton.SetActive(phase==RunState.Lost);
                }
            }
        }
        public void TogglePause(){if(commands!=null)commands.TogglePause();}
        public void RestartRun(){if(commands!=null)commands.RestartRun();}
        public void ShowResults(){if(session!=null)session.ShowResults();}
    }
}
