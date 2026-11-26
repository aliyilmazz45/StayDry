using StayDry.Run;
using UnityEngine;

namespace StayDry.Runner
{
    public sealed class RunnerMovementPanel : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunnerController runner;
        [SerializeField] private UnityEngine.UI.Text readout;
        private float refresh;
        private void Update()
        {
            if(session==null||runner==null||runner.Motion==null||readout==null)return;
            refresh-=Time.unscaledDeltaTime;if(refresh>0)return;refresh=.1f;
            var motion=runner.Motion;
            string state=session.Session.State==RunState.Paused?"DURAKLATILDI":"KOŞU TESTİ";
            readout.text=$"{state}   {motion.FurthestDistance:F1} m\nŞerit {motion.CurrentLane+1}/3   İleri/geri {motion.Offset:+0.00;-0.00;0.00} m\nSol alanlar / WASD · Q/E: şemsiye · Boşluk: duraklat";
            if(motion.Distance>=100)readout.text+="\nKısa test sokağının sonu — yeniden başlat.";
        }
    }
}
