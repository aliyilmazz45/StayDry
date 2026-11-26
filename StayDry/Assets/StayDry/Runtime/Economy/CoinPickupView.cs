using StayDry.Presentation;
using UnityEngine;
namespace StayDry.Economy
{
    [DisallowMultipleComponent,RequireComponent(typeof(VisualSlot))]
    public sealed class CoinPickupView : MonoBehaviour
    {
        public VisualSlot Visual=>GetComponent<VisualSlot>();
    }
}
