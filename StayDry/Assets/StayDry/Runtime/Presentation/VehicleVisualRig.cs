using UnityEngine;
namespace StayDry.Presentation
{
    /// <summary>Cosmetic vehicle motion: wheel spin from travelled distance, small body bob/pitch. No gameplay state.</summary>
    [DisallowMultipleComponent]
    public sealed class VehicleVisualRig : MonoBehaviour
    {
        [SerializeField] private float wheelRadius = .3f;
        [SerializeField] private float bobAmplitude = .025f;
        [SerializeField] private Transform body;
        private Transform[] wheels;
        private Vector3 lastPosition, bodyHome;
        private float travelled, phase;
        private bool primed;
        private void Awake() { Collect(); }
        private void OnEnable() { primed = false; if (wheels == null) Collect(); phase = Random.value * 10; }
        public void Collect()
        {
            var list = new System.Collections.Generic.List<Transform>(4);
            foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name.StartsWith("wheel")) list.Add(t);
            wheels = list.ToArray(); if (body != null) bodyHome = body.localPosition;
            phase = Random.value * 10;
        }
        private void LateUpdate()
        {
            var p = transform.position;
            if (!primed) { lastPosition = p; primed = true; return; }
            float step = new Vector2(p.x - lastPosition.x, p.z - lastPosition.z).magnitude;
            if (step > 5) step = 0; // origin shift or pool teleport
            lastPosition = p; travelled += step;
            float angle = step / Mathf.Max(.05f, wheelRadius) * Mathf.Rad2Deg;
            foreach (var w in wheels) if (w != null && w.gameObject.activeInHierarchy) w.Rotate(Vector3.right, angle, Space.Self);
            if (body != null && step > 0) body.localPosition = bodyHome + Vector3.up * (bobAmplitude * Mathf.Sin(travelled * 2.1f + phase) + bobAmplitude * .5f * Mathf.Sin(travelled * 5.3f));
        }
    }
}
