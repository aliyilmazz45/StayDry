using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

if(EditorApplication.isPlaying || AnimationMode.InAnimationMode())throw new InvalidOperationException("Stopped Editor outside animation preview required.");
var original=SceneManager.GetActiveScene();if(original.isDirty)throw new InvalidOperationException("Save current scene first.");
var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
var records=new List<object>();int samples=0;
try
{
 AnimationMode.StartAnimationMode();
 foreach(var name in new[]{"CH04_01","CH04_08"})
 {
  var path="Assets/StayDryArt_v01/Models/"+name+"/"+name+".fbx";
  var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);var go=UnityEngine.Object.Instantiate(model);
  var clips=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")).ToArray();
  if(clips.Length!=10)throw new InvalidOperationException(name+" expected ten starter clips.");
  foreach(var clip in clips)
  {
   float largest=0;
   foreach(var fraction in new[]{0f,.5f,1f})
   {
    AnimationMode.BeginSampling();AnimationMode.SampleAnimationClip(go,clip,clip.length*fraction);AnimationMode.EndSampling();
    foreach(var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
    {
     var mesh=new Mesh();skin.BakeMesh(mesh);mesh.RecalculateBounds();
     var size=mesh.bounds.size;largest=Mathf.Max(largest,size.x,size.y,size.z);
     foreach(var v in mesh.vertices)if(float.IsNaN(v.x)||float.IsNaN(v.y)||float.IsNaN(v.z)||float.IsInfinity(v.sqrMagnitude))throw new InvalidOperationException("Invalid baked vertex in "+clip.name);
     UnityEngine.Object.DestroyImmediate(mesh);
    }
    samples++;
   }
   if(largest<.1f || largest>5f)throw new InvalidOperationException("Unexpected deformation extent "+largest+" in "+clip.name);
   records.Add(new {asset=name,clip=clip.name,duration=clip.length,largestMeshExtent=largest});
  }
  UnityEngine.Object.DestroyImmediate(go);
 }
}
finally{AnimationMode.StopAnimationMode();SceneManager.SetActiveScene(original);EditorSceneManager.CloseScene(scene,true);}
return new {sampleCount=samples,clips=records,scope="Finite skinning and extent smoke check. Artistic motion, grip and clipping are not certified."};
