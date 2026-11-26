using UnityEngine;
namespace StayDry.Tests
{
    public sealed class PoolActivationProbe : MonoBehaviour
    {
        public static int Enables;
        private void OnEnable()=>Enables++;
    }
}
