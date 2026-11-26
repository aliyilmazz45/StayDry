using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using StayDry.Presentation;
var go=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/Visuals/RunnerOutfit0.prefab"));
try{
 var binding=go.GetComponent<CharacterVisualBindings>();var result=new System.Collections.Generic.List<object>();
 foreach(string stage in new[]{"Idle","Run","Stride"}){
  binding.Sample(stage=="Idle"?CharacterPose.Idle:CharacterPose.Run,0);if(stage=="Stride")binding.ApplyStride(0);
  foreach(var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
   foreach(bool scaled in new[]{false,true}){var mesh=new Mesh();try{skin.BakeMesh(mesh,scaled);var vertices=mesh.vertices;float min=float.PositiveInfinity,max=float.NegativeInfinity;int worst=0;for(int i=0;i<vertices.Length;i++){var p=skin.transform.TransformPoint(vertices[i]);if(p.y<min){min=p.y;worst=i;}max=Mathf.Max(max,p.y);}var weights=skin.sharedMesh.boneWeights;var w=weights[worst];var ids=new[]{w.boneIndex0,w.boneIndex1,w.boneIndex2,w.boneIndex3};result.Add(new{stage,skin=skin.name,scaled,lossyScale=skin.transform.lossyScale,localScale=skin.transform.localScale,rootBone=skin.rootBone==null?"null":skin.rootBone.name,meshBounds=mesh.bounds,minWorldY=min,maxWorldY=max,worstLocal=vertices[worst],weights=new[]{w.weight0,w.weight1,w.weight2,w.weight3},weightedBones=ids.Select(i=>skin.bones[i].name).ToArray()});}finally{UnityEngine.Object.DestroyImmediate(mesh);}}
  }
 }
 return new{records=result.ToArray()};
}finally{UnityEngine.Object.DestroyImmediate(go);}
