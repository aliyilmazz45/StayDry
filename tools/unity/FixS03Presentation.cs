using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using StayDry.Presentation;
if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode first.");
var path="Assets/StayDry/Prefabs/Visuals/TemporaryCharacter.prefab";
var contents=PrefabUtility.LoadPrefabContents(path);
try
{
 var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDryArt_v01/Models/CH04_01/CH04_01.fbx");
 var modelRoot=contents.GetComponentsInChildren<Transform>(true).First(t=>PrefabUtility.GetCorrespondingObjectFromOriginalSource(t.gameObject)==model);
 var old=contents.GetComponent<Animator>();if(old==null)throw new InvalidOperationException("Expected original outer animation component.");
 var animator=modelRoot.gameObject.AddComponent<Animator>();animator.runtimeAnimatorController=old.runtimeAnimatorController;animator.applyRootMotion=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
 UnityEngine.Object.DestroyImmediate(old);PrefabUtility.SaveAsPrefabAsset(contents,path);
}
finally{PrefabUtility.UnloadPrefabContents(contents);}
var scene=SceneManager.GetActiveScene();
var decor=scene.GetRootGameObjects().Single(r=>r.name=="StreetRoot").GetComponentsInChildren<Transform>(true).Single(t=>t.name=="DecorRoot");int facades=0;
foreach(Transform t in decor)if(t.GetComponent<VisualSlot>()!=null){t.localRotation=Quaternion.Euler(0,-Mathf.Sign(t.localPosition.x)*90,0);facades++;}
EditorSceneManager.MarkSceneDirty(scene);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
return new{facades,characterAnimator="FBX model root; clip paths now relative to their actual rig"};
