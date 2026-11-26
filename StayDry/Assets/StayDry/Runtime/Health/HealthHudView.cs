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

        private void OnEnable()
        {
            if(health!=null)health.Changed+=Refresh;
            if(coins!=null)coins.Changed+=Refresh;
            if(session!=null)session.Session.StateChanged+=OnStateChanged;
            Refresh();
        }
        private void OnDisable()
        {
            if(health!=null)health.Changed-=Refresh;
            if(coins!=null)coins.Changed-=Refresh;
            if(session!=null)session.Session.StateChanged-=OnStateChanged;
        }
        private void OnStateChanged(RunState state)=>Refresh();
        private void Update()
        {
            if(safeArea!=null&&Screen.width>0&&Screen.height>0)
            {
                var safe=Screen.safeArea;
                safeArea.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);
                safeArea.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);
                safeArea.offsetMin=safeArea.offsetMax=Vector2.zero;
            }
            refresh-=Time.unscaledDeltaTime;if(refresh>0)return;refresh=.1f;Refresh();
        }
        private void Refresh()
        {
            if(health==null||session==null||runner==null||healthText==null)return;
            var h=health.State;var phase=session.Session.State;float dry=(float)(1-h.Wetness01);
            healthText.text=$"{h.Current:0} / {h.Capacity:0}";
            wetnessText.text=$"%{h.Wetness01*100:0} ISLAK";
            distanceText.text=$"{(runner.Motion==null?0:runner.Motion.FurthestDistance):0} m";
            if(coinText!=null)coinText.text=$"{(coins==null?0:coins.Wallet.Balance)}";
            fill.anchorMax=new Vector2(dry,1);fillImage.color=Color.Lerp(new Color(.9f,.25f,.22f),new Color(.15f,.78f,.77f),dry);
            stateText.text=phase==RunState.Paused?"DURAKLATILDI":phase==RunState.Lost?"KAYIP":phase==RunState.Results?"SONUÇ":phase==RunState.Running?"KOŞUYOR":"HAZIR";
            pauseText.text="II";
            bool ended=phase==RunState.Lost||phase==RunState.Results;
            if(lossOverlay.activeSelf!=ended)lossOverlay.SetActive(ended);
            if(ended)
            {
                lossTitle.text=phase==RunState.Lost?"TAMAMEN ISLANDIN":"KOŞU SONUCU";
                lossBody.text=$"En uzak mesafe: {(runner.Motion==null?0:runner.Motion.FurthestDistance):0.0} m\nCan {h.Current:0.#}/{h.Capacity:0.#} · %{h.Wetness01*100:0} ıslak";
                if(coins!=null)lossBody.text+=$"\nAltın: {coins.Wallet.Balance}";
                resultsButton.SetActive(phase==RunState.Lost);
            }
        }
        public void TogglePause(){if(commands!=null)commands.TogglePause();}
        public void RestartRun(){if(commands!=null)commands.RestartRun();}
        public void ShowResults(){if(session!=null)session.ShowResults();}
    }
}
