using System;
using UnityEngine;
namespace StayDry.Presentation
{
 [DisallowMultipleComponent]
 public sealed class CharacterVisualBindings:MonoBehaviour
 {
  [SerializeField] private GameObject animationRoot;
  [SerializeField] private AnimationClip[] clips;
  [SerializeField] private Transform upperArm,forearm,hand;
  [SerializeField] private Transform pelvis,leftThigh,leftShin,leftFoot,rightThigh,rightShin,rightFoot;
  [SerializeField,Min(0)] private float runCycleMetres;
  [SerializeField] private Vector3 gripHandEuler=new Vector3(0,0,90);
  [SerializeField] private Transform leanRoot;
  [SerializeField,Min(0)] private float groundOffset;
  /// <summary>Metres travelled per run clip loop; 0 keeps the shared stride rule.</summary>
  public double RunCycleMetres=>runCycleMetres>0?runCycleMetres:CharacterStrideRules.CycleMetres;
  public bool SameClip(CharacterPose a,CharacterPose b)=>clips!=null&&(int)a<clips.Length&&(int)b<clips.Length&&clips[(int)a]!=null&&clips[(int)a]==clips[(int)b];
  /// <summary>Cosmetic lean of the visual only (degrees); never touches gameplay roots.</summary>
  public void SetLean(float roll,float yaw){SetLean(roll,yaw,0);}
  public void SetLean(float roll,float yaw,float lift){if(leanRoot==null)return;leanRoot.localRotation=Quaternion.Euler(0,yaw,roll);leanRoot.localPosition=new Vector3(0,groundOffset+lift,0);}
  private bool strideCached;private Vector3 pelvisPosition,leftFootPosition,rightFootPosition;private Quaternion leftFootRotation,rightFootRotation;private float pelvisDrop;
  private bool cached;private Vector3 rootPosition,rootScale;private Quaternion rootRotation;
  public Transform Hand=>hand;
  public bool HasGrip=>upperArm!=null&&forearm!=null&&hand!=null;
  public bool HasStride=>pelvis!=null&&leftThigh!=null&&leftShin!=null&&leftFoot!=null&&rightThigh!=null&&rightShin!=null&&rightFoot!=null;
  public double Duration(CharacterPose pose)=>clips==null||(int)pose>=clips.Length||clips[(int)pose]==null?0:clips[(int)pose].length;
  private void Cache()
  {
   if(cached||animationRoot==null)return;
   cached=true;
   var t=animationRoot.transform;
   rootPosition=t.localPosition;rootScale=t.localScale;rootRotation=t.localRotation;
   // Generic clips require an Animator when sampled in a Player build.
   // Its controller stays disabled because the shared run clock owns sampling.
   var samplingAnimator=animationRoot.GetComponent<Animator>();
   if(samplingAnimator==null)samplingAnimator=animationRoot.AddComponent<Animator>();
   samplingAnimator.applyRootMotion=false;
   samplingAnimator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
   samplingAnimator.enabled=false;
   CacheStride();
   foreach(var a in animationRoot.GetComponentsInChildren<Animator>(true)){a.applyRootMotion=false;a.enabled=false;}
  }
  private void CacheStride()
  {
   if(strideCached||!HasStride)return;strideCached=true;pelvisPosition=pelvis.localPosition;
   leftFootPosition=transform.InverseTransformPoint(leftFoot.position);rightFootPosition=transform.InverseTransformPoint(rightFoot.position);
   leftFootRotation=Quaternion.Inverse(transform.rotation)*leftFoot.rotation;rightFootRotation=Quaternion.Inverse(transform.rotation)*rightFoot.rotation;
   // Reserve horizontal reach for a real stance. Only the visual pelvis moves; no gameplay root changes.
   pelvisDrop=Mathf.Max(ReachDrop(leftThigh,leftShin,leftFoot),ReachDrop(rightThigh,rightShin,rightFoot));
  }
  private float ReachDrop(Transform thigh,Transform shin,Transform foot)
  {
   float length=Vector3.Distance(thigh.position,shin.position)+Vector3.Distance(shin.position,foot.position);
   float reach=(float)(CharacterStrideRules.CycleMetres*CharacterStrideRules.StanceFraction*.5)+.035f;
   float vertical=Vector3.Dot(thigh.position-foot.position,transform.up);
   return Mathf.Max(.045f,vertical-Mathf.Sqrt(Mathf.Max(.01f,length*length*.94f-reach*reach))+.015f);
  }
  public void ApplyStride(double logicalDistance)
  {
   Cache();CacheStride();if(!strideCached||double.IsNaN(logicalDistance)||double.IsInfinity(logicalDistance))return;
   pelvis.localPosition=pelvisPosition;pelvis.position-=transform.up*pelvisDrop;
   Plant(leftThigh,leftShin,leftFoot,leftFootPosition,leftFootRotation,logicalDistance,0);
   Plant(rightThigh,rightShin,rightFoot,rightFootPosition,rightFootRotation,logicalDistance,1);
  }
  private void Plant(Transform thigh,Transform shin,Transform foot,Vector3 neutral,Quaternion rotation,double distance,int side)
  {
   Vector3 offset=CharacterStrideRules.FootOffset(distance,side,CharacterStrideRules.CycleMetres,CharacterStrideRules.StanceFraction,CharacterStrideRules.SwingHeight);
   Vector3 target=transform.TransformPoint(neutral)+transform.forward*offset.z+transform.up*offset.y;
   Vector3 a=thigh.position,b=shin.position,c=foot.position;float first=Vector3.Distance(a,b),second=Vector3.Distance(b,c);if(first<1e-5f||second<1e-5f)return;
   Vector3 direction=target-a;float reach=direction.magnitude;if(reach<1e-5f)return;direction/=reach;reach=Mathf.Clamp(reach,Mathf.Abs(first-second)+.0001f,first+second-.0001f);
   Vector3 bend=Vector3.ProjectOnPlane(transform.forward,direction);if(bend.sqrMagnitude<1e-8f)bend=Vector3.ProjectOnPlane(transform.up,direction);bend.Normalize();
   float cosine=Mathf.Clamp((first*first+reach*reach-second*second)/(2*first*reach),-1,1);
   Vector3 knee=a+direction*(cosine*first)+bend*(Mathf.Sqrt(Mathf.Max(0,1-cosine*cosine))*first),ankle=a+direction*reach;
   thigh.rotation=Quaternion.FromToRotation(b-a,knee-a)*thigh.rotation;shin.rotation=Quaternion.FromToRotation(foot.position-shin.position,ankle-shin.position)*shin.rotation;
   double phase=CharacterStrideRules.Phase(distance,side,CharacterStrideRules.CycleMetres);float pitch=phase<CharacterStrideRules.StanceFraction?0:(float)(-25*Math.Sin(Math.PI*(phase-CharacterStrideRules.StanceFraction)/(1-CharacterStrideRules.StanceFraction)));
   foot.rotation=Quaternion.AngleAxis(pitch,transform.right)*transform.rotation*rotation;
  }
  public bool Sample(CharacterPose pose,double time)
  {
   Cache();if(!cached||clips==null||(int)pose>=clips.Length||clips[(int)pose]==null)return false;var clip=clips[(int)pose];if(clip.length<=0)return false;
   bool loop=pose==CharacterPose.Run||pose==CharacterPose.Idle;float t=loop?(float)(Math.Max(0,time)%clip.length):(float)Math.Min(Math.Max(0,time),Math.Max(0,clip.length-.00001));
   clip.SampleAnimation(animationRoot,t);var root=animationRoot.transform;root.localPosition=rootPosition;root.localRotation=rootRotation;root.localScale=rootScale;return true;
  }
  public void SolveGrip(Transform target)
  {
   if(!HasGrip||target==null)return;Vector3 a=upperArm.position,b=forearm.position,c=hand.position;float first=Vector3.Distance(a,b),second=Vector3.Distance(b,c);if(first<1e-5f||second<1e-5f)return;
   Vector3 direction=target.position-a;float distance=direction.magnitude;if(distance<1e-5f)return;direction/=distance;distance=Mathf.Clamp(distance,Mathf.Abs(first-second)+.0001f,first+second-.0001f);
   Vector3 bend=Vector3.ProjectOnPlane(b-a,direction);if(bend.sqrMagnitude<1e-8f)bend=Vector3.Cross(direction,Vector3.forward);if(bend.sqrMagnitude<1e-8f)bend=Vector3.Cross(direction,Vector3.up);bend.Normalize();
   float cosine=Mathf.Clamp((first*first+distance*distance-second*second)/(2*first*distance),-1,1);Vector3 desiredB=a+direction*(cosine*first)+bend*(Mathf.Sqrt(Mathf.Max(0,1-cosine*cosine))*first);Vector3 desiredC=a+direction*distance;
   upperArm.rotation=Quaternion.FromToRotation(b-a,desiredB-a)*upperArm.rotation;forearm.rotation=Quaternion.FromToRotation(hand.position-forearm.position,desiredC-forearm.position)*forearm.rotation;hand.rotation=target.rotation*Quaternion.Euler(gripHandEuler);
  }
 }
}
