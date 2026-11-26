using UnityEngine;
namespace StayDry.Run
{
 /// <summary>Cosmetic continue fan (2026-11-26b): stands in front of the runner, faces back at them and spins its rotor from phase time.
 /// Pure presentation; the fan phase timing, health and protection stay in RunContinueController.</summary>
 [DisallowMultipleComponent]
 public sealed class FanRig:MonoBehaviour
 {
  /// <summary>Fan base position relative to the runner root (in front and slightly to the right so the umbrella does not hide it).</summary>
  public static readonly Vector3 Offset=new Vector3(1.05f,0,1.7f);
  /// <summary>Height of the rotor centre above the ground for the scaled model.</summary>
  public const float HeadHeight=1.3f;
  [SerializeField] private Transform rotor;
  [SerializeField] private float degreesPerSecond=1080;
  public Transform Rotor=>rotor;
  public static Vector3 BaseFor(Vector3 runner)=>runner+Offset;
  public static Vector3 HeadFor(Vector3 runner)=>runner+Offset+Vector3.up*HeadHeight;
  /// <summary>Faces the fan front (+z of the model) at the runner.</summary>
  public static Quaternion FacingFor(Vector3 runner){var d=-Offset;d.y=0;return Quaternion.LookRotation(d.normalized,Vector3.up);}
  /// <summary>Spin with a short spin-up; seconds is fan phase time, so pause freezes it.</summary>
  public void Pose(double seconds)
  {
   if(rotor==null)return;float t=Mathf.Max(0,(float)seconds);float turns=t<.4f?t*t/.8f:t-.2f;
   rotor.localRotation=Quaternion.Euler(0,0,-turns*degreesPerSecond);
  }
 }
}
