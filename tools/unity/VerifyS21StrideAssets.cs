using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using StayDry.Presentation;
if(EditorApplication.isPlaying)throw new Exception("Stop first");
void Check(bool condition,string message){if(!condition)throw new Exception(message);}
Transform Bone(CharacterVisualBindings b,string field)=>(Transform)typeof(CharacterVisualBindings).GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(b);
float maxSlip=0,maxReachError=0,maxLengthError=0,maxRepeatError=0,maxRebaseError=0,maxSwing=0,minSoleY=float.PositiveInfinity,maxStanceSoleY=float.NegativeInfinity;int samples=0,stancePairs=0,bakes=0;
var records=new System.Collections.Generic.List<object>();
for(int outfit=0;outfit<8;outfit++)
{
 var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/Visuals/RunnerOutfit"+outfit+".prefab");var go=UnityEngine.Object.Instantiate(source);
 try{
  var binding=go.GetComponent<CharacterVisualBindings>();Check(binding.HasStride,"Missing serialized stride bones "+outfit);Check(binding.HasGrip,"Missing grip");binding.Sample(CharacterPose.Idle,0);
  var feet=new[]{Bone(binding,"leftFoot"),Bone(binding,"rightFoot")};var thigh=new[]{Bone(binding,"leftThigh"),Bone(binding,"rightThigh")};var shin=new[]{Bone(binding,"leftShin"),Bone(binding,"rightShin")};
  var origin=feet.Select(f=>go.transform.InverseTransformPoint(f.position)).ToArray();var previous=new Vector3[2];var previousStance=new bool[2];var lengths=new float[4];for(int side=0;side<2;side++){lengths[side*2]=Vector3.Distance(thigh[side].position,shin[side].position);lengths[side*2+1]=Vector3.Distance(shin[side].position,feet[side].position);}
  float outfitSlip=0,outfitReach=0;
  for(int sample=0;sample<=540;sample++)
  {
   double distance=sample*.01;go.transform.position=Vector3.forward*(float)distance;var matrix=go.transform.localToWorldMatrix;
   binding.Sample(CharacterPose.Run,distance/CharacterStrideRules.CycleMetres*binding.Duration(CharacterPose.Run));binding.ApplyStride(distance);samples++;
   Check(go.transform.localToWorldMatrix==matrix,"Gait moved visual root");
   foreach(var t in go.GetComponentsInChildren<Transform>(true))Check(!float.IsNaN(t.position.sqrMagnitude)&&!float.IsInfinity(t.position.sqrMagnitude),"Nonfinite bone");
   for(int side=0;side<2;side++)
   {
    bool stance=CharacterStrideRules.IsStance(distance,side,CharacterStrideRules.CycleMetres,CharacterStrideRules.StanceFraction);var offset=CharacterStrideRules.FootOffset(distance,side,CharacterStrideRules.CycleMetres,CharacterStrideRules.StanceFraction,CharacterStrideRules.SwingHeight);
    Vector3 expected=go.transform.TransformPoint(origin[side])+Vector3.forward*offset.z+Vector3.up*offset.y;float reachError=Vector3.Distance(expected,feet[side].position);outfitReach=Mathf.Max(outfitReach,reachError);maxReachError=Mathf.Max(maxReachError,reachError);
    if(stance&&previousStance[side]){float slip=Vector3.Distance(feet[side].position,previous[side]);maxSlip=Mathf.Max(maxSlip,slip);outfitSlip=Mathf.Max(outfitSlip,slip);stancePairs++;}
    maxSwing=Mathf.Max(maxSwing,feet[side].position.y-origin[side].y);maxLengthError=Mathf.Max(maxLengthError,Mathf.Abs(Vector3.Distance(thigh[side].position,shin[side].position)-lengths[side*2]),Mathf.Abs(Vector3.Distance(shin[side].position,feet[side].position)-lengths[side*2+1]));
    previous[side]=feet[side].position;previousStance[side]=stance;
   }
   var paused=feet.Select(f=>f.position).ToArray();binding.ApplyStride(distance);for(int side=0;side<2;side++)maxRepeatError=Mathf.Max(maxRepeatError,Vector3.Distance(paused[side],feet[side].position));
   if(sample%30==0){float bottom=float.PositiveInfinity;foreach(var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>(true)){var mesh=new Mesh();try{skin.BakeMesh(mesh);foreach(var vertex in mesh.vertices){Vector3 point=skin.transform.TransformPoint(vertex);Check(!float.IsNaN(point.sqrMagnitude)&&!float.IsInfinity(point.sqrMagnitude),"Nonfinite skinned vertex");bottom=Mathf.Min(bottom,point.y);}bakes++;}finally{UnityEngine.Object.DestroyImmediate(mesh);}}minSoleY=Mathf.Min(minSoleY,bottom);if(previousStance[0]||previousStance[1])maxStanceSoleY=Mathf.Max(maxStanceSoleY,bottom);}
  }
  var beforeShift=feet.Select(f=>f.position).ToArray();go.transform.position-=Vector3.forward*128;binding.ApplyStride(5.4);for(int side=0;side<2;side++)maxRebaseError=Mathf.Max(maxRebaseError,Vector3.Distance(beforeShift[side],feet[side].position+Vector3.forward*128));
  foreach(var pose in Enum.GetValues(typeof(CharacterPose)).Cast<CharacterPose>()){binding.Sample(pose,binding.Duration(pose)*.5);Check(go.transform.position==new Vector3(0,0,5.4f-128),"Non-run clip moved visual root");}
  records.Add(new{outfit,maximumStanceSlip=outfitSlip,maximumTargetError=outfitReach});
 }finally{UnityEngine.Object.DestroyImmediate(go);}
}
Check(maxSlip<.006f,"Stance sliding "+maxSlip);Check(maxReachError<.008f,"Unreachable stride "+maxReachError);Check(maxLengthError<.001f,"Bone stretch");Check(maxRepeatError<.001f,"Frozen pose drift");Check(maxRebaseError<.003f,"Origin drift");Check(maxSwing>.18f,"Missing swing clearance");
Check(minSoleY>-.035f,"Sole below ground "+minSoleY);Check(maxStanceSoleY<.06f,"Sole floats during stance "+maxStanceSoleY);
return new{outfits=8,samples,stancePairs,bakes,maxSlip,maxReachError,maxLengthError,maxRepeatError,maxRebaseError,maxSwing,minSoleY,maxStanceSoleY,records=records.ToArray(),cycleMetres=CharacterStrideRules.CycleMetres,stanceFraction=CharacterStrideRules.StanceFraction,swingHeight=CharacterStrideRules.SwingHeight,rootOrColliderChanges=false};
