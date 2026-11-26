using UnityEngine;
using UnityEngine.InputSystem;

namespace StayDry.Health
{
    /// <summary>Explicit development-only damage source, removed/hidden in release. No rain/traffic simulation.</summary>
    [DefaultExecutionOrder(-100)]
    public sealed class HealthPreviewControls : MonoBehaviour
    {
        [SerializeField] private RunHealthController health;
        [SerializeField] private GameObject panel;
        private void Start(){if(!Debug.isDebugBuild&&panel!=null)panel.SetActive(false);}
        private void Update()
        {
            if(!Debug.isDebugBuild)return;
            var keyboard=Keyboard.current;if(keyboard==null)return;
            if(keyboard.hKey.wasPressedThisFrame)Damage25();
            if(keyboard.kKey.wasPressedThisFrame)Soak();
        }
        public void Damage25(){if(Debug.isDebugBuild&&health!=null)health.ApplyDamage(25);}
        public void Soak(){if(Debug.isDebugBuild&&health!=null)health.ApplyDamage(health.State.Current);}
    }
}
