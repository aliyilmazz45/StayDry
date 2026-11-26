using UnityEngine;
using StayDry.Splash;
namespace StayDry.Presentation
{
    /// <summary>Cosmetic rain ripples on a puddle, advanced only by the shared active clock.</summary>
    [DisallowMultipleComponent]
    public sealed class PuddleRipples : MonoBehaviour
    {
        [SerializeField] private ParticleSystem ripples;
        private PuddleController puddle;
        private double last = -1;
        private void OnEnable()
        {
            puddle = GetComponentInParent<PuddleController>(); last = -1;
            if (ripples != null) { var m = ripples.main; m.playOnAwake = false; ripples.Clear(true); ripples.Play(true); ripples.Pause(true); }
        }
        private void LateUpdate()
        {
            if (ripples == null || puddle == null || puddle.World == null) return;
            double now = puddle.World.ActiveSeconds;
            if (last < 0 || now < last || now - last > 1) { last = now; return; }
            float dt = (float)(now - last); last = now;
            if (dt > 0) ripples.Simulate(dt, true, false, false);
        }
    }
}
