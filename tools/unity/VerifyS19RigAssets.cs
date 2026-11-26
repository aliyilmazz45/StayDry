using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using StayDry.Presentation;
if(EditorApplication.isPlaying)throw new Exception("Stop first");int poses=0,bakes=0,boundClips=0;float largest=0;var records=new System.Collections.Generic.List<string>();
for(int index=0;index<8;index++)
{
 var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/Visuals/RunnerOutfit"+index+".prefab");var go=UnityEngine.Object.Instantiate(prefab);try{var binding=go.GetComponent<CharacterVisualBindings>();if(!binding.HasGrip)throw new Exception("Unbound hand");if(go.GetComponentsInChildren<Collider>(true).Length!=0)throw new Exception("Visual collider");var root=go.transform.localToWorldMatrix;foreach(var pose in Enum.GetValues(typeof(CharacterPose)).Cast<CharacterPose>()){double duration=binding.Duration(pose);if(duration<=0)throw new Exception("Clip missing");boundClips++;foreach(double fraction in new[]{0d,.5d,.99d}){if(!binding.Sample(pose,duration*fraction))throw new Exception("Sample failed");poses++;foreach(var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>(true)){var mesh=new Mesh();try{skin.BakeMesh(mesh);mesh.RecalculateBounds();foreach(var v in mesh.vertices)if(float.IsNaN(v.sqrMagnitude)||float.IsInfinity(v.sqrMagnitude))throw new Exception("Invalid skinned vertex");largest=Mathf.Max(largest,mesh.bounds.size.x,mesh.bounds.size.y,mesh.bounds.size.z);bakes++;}finally{UnityEngine.Object.DestroyImmediate(mesh);}}if(go.transform.localToWorldMatrix!=root)throw new Exception("Visual root moved");}}foreach(var renderer in go.GetComponentsInChildren<Renderer>(true))if(renderer.sharedMaterials.Any(m=>m==null))throw new Exception("Missing material");records.Add(index+":"+go.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length+"skins");}finally{UnityEngine.Object.DestroyImmediate(go);}
}
if(largest>5||largest<.1)throw new Exception("Deformation bounds");return new{outfits=8,clips=boundClips,poseSamples=poses,bakes,largest,colliders=0,missingMaterials=0,records=records.ToArray(),artisticFinalApproval=false};
