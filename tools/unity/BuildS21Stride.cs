using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Presentation;
using StayDry.Runner;
if(EditorApplication.isPlaying)throw new Exception("Stop first");
void Bind(CharacterVisualBindings binding)
{
 var transforms=binding.GetComponentsInChildren<Transform>(true);var fields=new[]{"pelvis","leftThigh","leftShin","leftFoot","rightThigh","rightShin","rightFoot"};var names=new[]{"Hips","UpperLeg.L","LowerLeg.L","Foot.L","UpperLeg.R","LowerLeg.R","Foot.R"};
 var so=new SerializedObject(binding);for(int i=0;i<fields.Length;i++)so.FindProperty(fields[i]).objectReferenceValue=transforms.Single(t=>t.name==names[i]);so.ApplyModifiedPropertiesWithoutUndo();
 if(!binding.HasStride)throw new Exception("Incomplete explicit stride rig");
}
for(int outfit=0;outfit<8;outfit++)
{
 string path="Assets/StayDry/Prefabs/Visuals/RunnerOutfit"+outfit+".prefab";var contents=PrefabUtility.LoadPrefabContents(path);try{Bind(contents.GetComponent<CharacterVisualBindings>());PrefabUtility.SaveAsPrefabAsset(contents,path);}finally{PrefabUtility.UnloadPrefabContents(contents);}
}
// Update the already embedded visual instances as well as the eight replaceable source assets.
const string playerPath="Assets/StayDry/Prefabs/Player.prefab";var player=PrefabUtility.LoadPrefabContents(playerPath);try{foreach(var b in player.GetComponentsInChildren<CharacterVisualBindings>(true))Bind(b);PrefabUtility.SaveAsPrefabAsset(player,playerPath);}finally{PrefabUtility.UnloadPrefabContents(player);}
var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();if(runner==null)throw new Exception("Open the existing RunLoop scene first");foreach(var b in runner.GetComponentsInChildren<CharacterVisualBindings>(true))Bind(b);
EditorSceneManager.MarkSceneDirty(runner.gameObject.scene);EditorSceneManager.SaveScene(runner.gameObject.scene);AssetDatabase.SaveAssets();
return new{outfitSources=8,explicitBonesPerRig=7,playerSourceAndSceneBound=true,logicalDistanceDriven=true,newClipsOrArt=0,gameplayRootModified=false};
