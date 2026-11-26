using UnityEngine;
namespace StayDry.Presentation
{
    /// <summary>Cosmetic only: shows one random direct child each time the pooled object is enabled.</summary>
    [DisallowMultipleComponent]
    public sealed class RandomVariant : MonoBehaviour
    {
        private static System.Random rng = new System.Random(20261126);
        public int Current { get; private set; } = -1;
        private void OnEnable() => Pick(rng.Next(Mathf.Max(1, transform.childCount)));
        public void Pick(int index)
        {
            int n = transform.childCount; if (n == 0) return;
            Current = ((index % n) + n) % n;
            for (int i = 0; i < n; i++) transform.GetChild(i).gameObject.SetActive(i == Current);
        }
    }
}
