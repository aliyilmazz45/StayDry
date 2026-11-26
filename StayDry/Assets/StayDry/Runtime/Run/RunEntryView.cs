using UnityEngine;
namespace StayDry.Run
{
    public sealed class RunEntryView : MonoBehaviour
    {
        [SerializeField] private RunEntryController entry;
        [SerializeField] private RunSessionController session;
        [SerializeField] private GameObject panel;
        [SerializeField] private RectTransform safeArea;
        [SerializeField] private UnityEngine.UI.Text status,pauseText;
        [SerializeField] private UnityEngine.UI.Button skipButton;
        private void OnEnable(){if(session!=null)session.Session.StateChanged+=Phase;Refresh();}
        private void OnDisable(){if(session!=null)session.Session.StateChanged-=Phase;}
        private void Phase(RunState state)=>Refresh();
        private void Update()
        {
            if(safeArea!=null&&Screen.width>0&&Screen.height>0){var safe=Screen.safeArea;safeArea.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);safeArea.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);safeArea.offsetMin=safeArea.offsetMax=Vector2.zero;}Refresh();
        }
        private void Refresh()
        {
            if(panel==null)return;bool active=session!=null&&entry!=null&&session.Session.CanCancelEntry;panel.SetActive(active);if(!active)return;
            bool paused=session.Session.State==RunState.Paused;string text=paused?"GİRİŞ DURAKLATILDI":session.Session.StateSeconds<1?"KAPIDAN ÇIKIŞ":"ŞEMSİYE AÇILIYOR";if(status.text!=text)status.text=text;
            skipButton.interactable=!paused;pauseText.text=paused?"Devam et":"Duraklat";
        }
        public void Skip(){entry.Skip();Refresh();}
        public void Cancel(){entry.Cancel();Refresh();}
        public void TogglePause(){entry.TogglePause();Refresh();}
    }
}
