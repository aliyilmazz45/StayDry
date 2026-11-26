using UnityEngine;

namespace StayDry.Run
{
    /// <summary>Development-only S02 scene readout; not the game's final HUD or continue purchase UI.</summary>
    public sealed class RunSessionCheckPanel : MonoBehaviour
    {
        [SerializeField] private RunSessionController controller;
        [SerializeField] private UnityEngine.UI.Text statusText;
        private float refreshDelay;

        private void Update()
        {
            if (controller == null || statusText == null) return;
            refreshDelay -= Time.unscaledDeltaTime;
            if (refreshDelay > 0) return;
            refreshDelay = .1f;
            var s = controller.Session;
            statusText.text = $"Durum: {Label(s.State)}\nAktif koşu: {s.ActiveSeconds:F2} sn\nDurum süresi: {s.StateSeconds:F2} sn\nKoşu: {s.RunNumber}\nDevam hakkı: {(s.ContinueUsed ? "kullanıldı" : "kullanılmadı")}";
        }

        private static string Label(RunState state)
        {
            switch (state)
            {
                case RunState.Ready: return "Hazır";
                case RunState.Entering: return "Giriş";
                case RunState.Running: return "Koşuyor";
                case RunState.Paused: return "Duraklatıldı";
                case RunState.Lost: return "Kayıp";
                case RunState.Fan: return "Fanla kuruma";
                case RunState.Results: return "Sonuç";
                default: return "Bilinmeyen";
            }
        }
    }
}
