using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using StayDry.Presentation;
namespace StayDry.Tests
{
 public sealed class CharacterStrideTests
 {
  private static Type Rules=>typeof(CharacterVisualBindings).Assembly.GetType("StayDry.Presentation.CharacterStrideRules");
  private static Vector3 Offset(double d,int side){Assert.That(Rules,Is.Not.Null,"Distance driven stride rules missing");return (Vector3)Rules.GetMethod("FootOffset").Invoke(null,new object[]{d,side,1.8d,.42d,.22d});}
  private static bool Stance(double d,int side)=>(bool)Rules.GetMethod("IsStance").Invoke(null,new object[]{d,side,1.8d,.42d});
  [Test] public void PlantedFootStaysAtSameWorldPointAsRunnerAdvances()
  {
   Vector3 first=Offset(.1,0)+Vector3.forward*.1f;
   for(double d=.11;d<.70;d+=.01){Assert.That(Stance(d,0),Is.True);Assert.That(Vector3.Distance(Offset(d,0)+Vector3.forward*(float)d,first),Is.LessThan(.00001));Assert.That(Offset(d,0).y,Is.Zero);}
  }
  [Test] public void LegsAlternateWithVisibleSwingAndContinuousCycle()
  {
   Assert.That(Offset(.2,0).y,Is.Zero);Assert.That(Offset(.2,1).y,Is.GreaterThan(.1));
   Assert.That(Vector3.Distance(Offset(1.8-.000001,0),Offset(1.8+.000001,0)),Is.LessThan(.00001));
   for(double d=0;d<4;d+=.01){var p=Offset(d,0);Assert.That(float.IsNaN(p.sqrMagnitude)||float.IsInfinity(p.sqrMagnitude),Is.False);Assert.That(p.y,Is.InRange(0,.221));}
  }
  [Test] public void DistanceIsOnlyClockAndOriginShiftDoesNotAlterPhase()
  {
   var p=Offset(5253.75,0);Assert.That(Offset(5253.75,0),Is.EqualTo(p));Assert.That(Vector3.Distance(Offset(5253.75+1.8,0),p),Is.LessThan(.0001));
  }
  private static void Wire(object o,string name,object value){var f=o.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic);Assert.That(f,Is.Not.Null,"Serialized rig field missing: "+name);f.SetValue(o,value);}
  private static Transform Bone(string name,Transform parent,Vector3 position){var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=position;return t;}
  [TestCase(1f)] [TestCase(.8f)] [TestCase(1.2f)]
  public void LegSolverPlantsWithoutMovingRootOrChangingBoneLengths(float scale)
  {
   var root=new GameObject("ReplaceableVisual");try{
    root.transform.localScale=Vector3.one*scale;var binding=root.AddComponent<CharacterVisualBindings>();Wire(binding,"animationRoot",root);
    Transform left=null;var pelvis=Bone("Pelvis",root.transform,Vector3.up);Wire(binding,"pelvis",pelvis);
    foreach(string side in new[]{"left","right"}){var thigh=Bone(side+"Hip",pelvis,new Vector3(side=="left"?-.13f:.13f,0,0));var shin=Bone(side+"Knee",thigh,new Vector3(0,-.45f,.10f));var foot=Bone(side+"Ankle",shin,new Vector3(0,-.45f,-.10f));Wire(binding,side+"Thigh",thigh);Wire(binding,side+"Shin",shin);Wire(binding,side+"Foot",foot);if(side=="left")left=foot;}
    var method=typeof(CharacterVisualBindings).GetMethod("ApplyStride");Assert.That(method,Is.Not.Null,"Leg IK correction missing");
    var rootMatrix=root.transform.localToWorldMatrix;method.Invoke(binding,new object[]{.1d});var planted=left.position;float a=Vector3.Distance(left.parent.position,left.position),b=Vector3.Distance(left.parent.parent.position,left.parent.position);
    root.transform.position+=Vector3.forward*.04f;method.Invoke(binding,new object[]{.14d});Assert.That(Vector3.Distance(left.position,planted),Is.LessThan(.003));
    Assert.That(Vector3.Distance(left.parent.position,left.position),Is.EqualTo(a).Within(.0001));Assert.That(Vector3.Distance(left.parent.parent.position,left.parent.position),Is.EqualTo(b).Within(.0001));
    var frozen=left.position;method.Invoke(binding,new object[]{.14d});Assert.That(Vector3.Distance(left.position,frozen),Is.LessThan(.0001));
    root.transform.position-=Vector3.forward*128;method.Invoke(binding,new object[]{.14d});Assert.That(Vector3.Distance(left.position+Vector3.forward*128,frozen),Is.LessThan(.003));
    Assert.That(root.transform.localScale,Is.EqualTo(Vector3.one*scale));Assert.That(root.transform.rotation,Is.EqualTo(Quaternion.identity));
   }finally{UnityEngine.Object.DestroyImmediate(root);}
  }
 }
}
