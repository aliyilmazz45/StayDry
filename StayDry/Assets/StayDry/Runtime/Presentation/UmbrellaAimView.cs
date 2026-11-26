using StayDry.Umbrella;
using UnityEngine;

namespace StayDry.Presentation
{
    /// <summary>Presentation follows the single timed/protection authority, never raw pointer intent.</summary>
    public sealed class UmbrellaAimView : MonoBehaviour
    {
        [SerializeField] private UmbrellaController umbrella;
        [SerializeField] private Transform tiltPivot;
        [SerializeField,Range(0,80)] private float maximumAngle=50;
        public Transform TiltPivot=>tiltPivot;
        private void LateUpdate(){if(tiltPivot!=null)tiltPivot.localRotation=Quaternion.Euler(0,0,-maximumAngle*(umbrella==null?0:umbrella.VisualAxis));}
        private void OnDisable(){if(tiltPivot!=null)tiltPivot.localRotation=Quaternion.identity;}
    }
}
