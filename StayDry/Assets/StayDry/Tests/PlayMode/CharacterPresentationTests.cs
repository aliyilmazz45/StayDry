using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Run;
using StayDry.Presentation;
using StayDry.Equipment;
namespace StayDry.Tests
{
 public sealed class CharacterPresentationTests
 {
  private GameObject root,model;private AnimationClip clip;
  private static void Wire(object o,string f,object v)=>o.GetType().GetField(f,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,v);
  private CharacterVisualBindings Model(Transform parent)
  {
   model=new GameObject("FakeRig");model.transform.SetParent(parent,false);var leg=new GameObject("Leg");leg.transform.SetParent(model.transform,false);var binding=model.AddComponent<CharacterVisualBindings>();Wire(binding,"animationRoot",model);
   clip=new AnimationClip{legacy=true};clip.SetCurve("Leg",typeof(Transform),"localEulerAnglesRaw.x",new AnimationCurve(new Keyframe(0,0),new Keyframe(.25f,30),new Keyframe(.5f,-30),new Keyframe(.75f,20),new Keyframe(1,0)));clip.SetCurve("",typeof(Transform),"localPosition.z",AnimationCurve.Linear(0,0,1,5));Wire(binding,"clips",new[]{clip,clip,clip,clip,clip,clip,clip,clip});return binding;
  }
  [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);if(clip!=null)UnityEngine.Object.DestroyImmediate(clip);}
  [UnityTest] public IEnumerator SamplingRetainsAnimatorRequiredByGenericPlayerClips()
  {
   root=new GameObject("SamplingRoot");
   var binding=Model(root.transform);
   Assert.That(model.GetComponent<Animator>(),Is.Null);
   Assert.That(binding.Sample(CharacterPose.Run,.25),Is.True);
   var animator=model.GetComponent<Animator>();
   Assert.That(animator,Is.Not.Null);
   Assert.That(animator.enabled,Is.False);
   Assert.That(animator.applyRootMotion,Is.False);
   binding.Sample(CharacterPose.Run,.5);
   Assert.That(model.GetComponents<Animator>().Length,Is.EqualTo(1));
   yield return null;
  }
  [UnityTest] public IEnumerator ClipMovesBonesWithoutMovingVisualOrPhysicsRoot()
  {
   root=new GameObject("PhysicsRoot");var slotRoot=new GameObject("VisualRoot");slotRoot.transform.SetParent(root.transform);var binding=Model(slotRoot.transform);var position=root.transform.position;Assert.That(binding.Sample(CharacterPose.Run,.25),Is.True);Assert.That(Mathf.Abs(Mathf.DeltaAngle(model.transform.Find("Leg").localEulerAngles.x,30)),Is.LessThan(.01));Assert.That(model.transform.localPosition,Is.EqualTo(Vector3.zero));Assert.That(root.transform.position,Is.EqualTo(position));Assert.That(binding.Sample(CharacterPose.Run,.5),Is.True);Assert.That(Mathf.Abs(Mathf.DeltaAngle(model.transform.Find("Leg").localEulerAngles.x,-30)),Is.LessThan(.01));yield return null;
  }
  [UnityTest] public IEnumerator CommonClockPauseFreezesSampledPose()
  {
   root=new GameObject("Root");root.SetActive(false);var session=root.AddComponent<RunSessionController>();session.enabled=false;var vr=new GameObject("VisualRoot");vr.transform.SetParent(root.transform);var slot=root.AddComponent<VisualSlot>();Wire(slot,"visualRoot",vr.transform);Model(vr.transform);Wire(slot,"currentVisual",model);var presentation=root.AddComponent<CharacterPresentation>();Wire(presentation,"session",session);Wire(presentation,"visual",slot);root.SetActive(true);session.BeginRun();session.CompleteEntry();var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);tick.Invoke(session,new object[]{.25d});Assert.That(presentation.CurrentPose,Is.EqualTo(CharacterPose.Run));var bone=model.transform.Find("Leg");float angle=bone.localEulerAngles.x;session.Pause();tick.Invoke(session,new object[]{10d});Assert.That(bone.localEulerAngles.x,Is.EqualTo(angle).Within(.001));session.Resume();tick.Invoke(session,new object[]{.25d});Assert.That(Mathf.Abs(Mathf.DeltaAngle(bone.localEulerAngles.x,angle)),Is.GreaterThan(5));yield return null;
  }
  [UnityTest] public IEnumerator ReenableAfterMissedNewRunClearsOldImpactPose()
  {
   root=new GameObject("Root");root.SetActive(false);var session=root.AddComponent<RunSessionController>();session.enabled=false;var health=root.AddComponent<StayDry.Health.RunHealthController>();Wire(health,"session",session);var vr=new GameObject("VisualRoot");vr.transform.SetParent(root.transform);var slot=root.AddComponent<VisualSlot>();Wire(slot,"visualRoot",vr.transform);Model(vr.transform);Wire(slot,"currentVisual",model);var view=root.AddComponent<CharacterPresentation>();Wire(view,"session",session);Wire(view,"visual",slot);Wire(view,"health",health);root.SetActive(true);session.BeginRun();session.CompleteEntry();var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);tick.Invoke(session,new object[]{100d});health.ApplyDamage(10);view.enabled=false;session.RestartRun();session.CompleteEntry();view.enabled=true;Assert.That(session.Session.ActiveSeconds,Is.Zero);Assert.That(view.CurrentPose,Is.EqualTo(CharacterPose.Run));yield return null;
  }
  [UnityTest] public IEnumerator TwoBoneGripMeetsStableTargetWithoutChangingLengths()
  {
   root=new GameObject("Root");var binding=Model(root.transform);var upper=new GameObject("Upper").transform;upper.SetParent(model.transform);var lower=new GameObject("Lower").transform;lower.SetParent(upper,false);lower.localPosition=new Vector3(.4f,0,0);var hand=new GameObject("Hand").transform;hand.SetParent(lower,false);hand.localPosition=new Vector3(.4f,0,0);var target=new GameObject("GripTarget").transform;target.SetParent(root.transform);target.localPosition=new Vector3(.4f,.4f,0);Wire(binding,"upperArm",upper);Wire(binding,"forearm",lower);Wire(binding,"hand",hand);binding.SolveGrip(target);Assert.That(Vector3.Distance(hand.position,target.position),Is.LessThan(.002));Assert.That(Vector3.Distance(upper.position,lower.position),Is.EqualTo(.4).Within(.001));Assert.That(Vector3.Distance(lower.position,hand.position),Is.EqualTo(.4).Within(.001));Assert.That(root.transform.position,Is.EqualTo(Vector3.zero));yield return null;
  }
  [UnityTest] public IEnumerator ModestSizeSurvivesPauseAndRestoresAfterPreparationCancel()
  {
   root=new GameObject("Root");
   root.SetActive(false);
   var session=root.AddComponent<RunSessionController>();
   session.enabled=false;
   var boosts=root.AddComponent<RunBoostController>();
   Wire(boosts,"session",session);
   var vr=new GameObject("VisualRoot");
   vr.transform.SetParent(root.transform);
   var slot=root.AddComponent<VisualSlot>();
   Wire(slot,"visualRoot",vr.transform);
   Model(vr.transform);
   Wire(slot,"currentVisual",model);
   var umbrella=new GameObject("UmbrellaVisual");
   umbrella.transform.SetParent(root.transform);
   umbrella.transform.localPosition=Vector3.up*1.6f;
   var view=root.AddComponent<CharacterPresentation>();
   Wire(view,"session",session);
   Wire(view,"visual",slot);
   Wire(view,"boosts",boosts);
   Wire(view,"umbrellaVisualPivot",umbrella.transform);
   Wire(view,"runningVisualScale",1.50f);
   Wire(view,"porchVisualScale",1.10f);
   Wire(view,"runningUmbrellaLift",.58f);
   root.SetActive(true);
   Assert.That(vr.transform.localScale.x,Is.EqualTo(1.10f).Within(.001f));
   session.BeginRun();
   session.CompleteEntry();
   var runPosition=root.transform.position;
   Assert.That(vr.transform.localScale.x,Is.EqualTo(1.50f).Within(.001f));
   Assert.That(umbrella.transform.localPosition.y,Is.EqualTo(2.18f).Within(.001f));
   session.Pause();
   Wire(view,"lean",.6f);
   boosts.OpenPreparation();
   Assert.That(vr.transform.localScale.x,Is.EqualTo(1.10f).Within(.001f));
   Assert.That(umbrella.transform.localPosition.y,Is.EqualTo(1.6f).Within(.001f));
   Assert.That(boosts.CancelPreparation(),Is.True);
   Assert.That(vr.transform.localScale.x,Is.EqualTo(1.50f).Within(.001f));
   Assert.That((float)typeof(CharacterPresentation).GetField("lean",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(view),Is.EqualTo(.6f));
   Assert.That(session.Session.State,Is.EqualTo(RunState.Paused));
   Assert.That(root.transform.position,Is.EqualTo(runPosition));
   view.enabled=false;
   Assert.That(vr.transform.localScale,Is.EqualTo(Vector3.one));
   view.enabled=true;
   Assert.That(vr.transform.localScale.x,Is.EqualTo(1.50f).Within(.001f));
   yield return null;
  }
 }
}
