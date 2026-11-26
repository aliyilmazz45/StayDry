using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.World;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Presentation;
using StayDry.Splash;
using StayDry.Traffic;
if(Application.isPlaying)throw new Exception("Stop Play before editing");
if(UnityEngine.Object.FindAnyObjectByType<EndlessWorldController>()!=null)throw new Exception("S09 already exists");
const string pref="Assets/StayDry/Prefabs/",art="Assets/StayDryArt_v01/Prefabs/";
void Link(UnityEngine.Object target,string field,UnityEngine.Object value){var so=new SerializedObject(target);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
var source=new GameObject("EnvironmentArtSource");
foreach(int side in new[]{-1,1})
{
    var house=AssetDatabase.LoadAssetAtPath<GameObject>(art+(side<0?"EN_Shop_01":"EN_House_02")+".prefab");var model=(GameObject)PrefabUtility.InstantiatePrefab(house,source.transform);model.transform.localPosition=new Vector3(side*6.95f,0,6);model.transform.localRotation=Quaternion.Euler(0,-side*90,0);
    var lamp=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(art+"EN_Lamp.prefab"),source.transform);lamp.transform.localPosition=new Vector3(side*5.55f,0,2);
}
var artAsset=PrefabUtility.SaveAsPrefabAsset(source,pref+"Visuals/EnvironmentArtSource.prefab");UnityEngine.Object.DestroyImmediate(source);
var environment=new GameObject("EnvironmentSegment");var visual=new GameObject("VisualRoot").transform;visual.SetParent(environment.transform,false);var slot=environment.AddComponent<VisualSlot>();Link(slot,"visualRoot",visual);slot.Replace(artAsset);
var envAsset=PrefabUtility.SaveAsPrefabAsset(environment,pref+"EnvironmentSegment.prefab");UnityEngine.Object.DestroyImmediate(environment);
var go=new GameObject("EndlessWorldRoot");go.SetActive(false);var stream=go.AddComponent<EndlessWorldController>();
Link(stream,"roadPrefab",AssetDatabase.LoadAssetAtPath<GameObject>(pref+"StreetSegment.prefab").GetComponent<StreetSegment>());Link(stream,"environmentPrefab",envAsset);Link(stream,"puddlePrefab",AssetDatabase.LoadAssetAtPath<GameObject>(pref+"Puddle.prefab").GetComponent<PuddleController>());
go.SetActive(true);PrefabUtility.SaveAsPrefabAssetAndConnect(go,pref+"EndlessWorld.prefab",InteractionMode.AutomatedAction);
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var traffic=UnityEngine.Object.FindAnyObjectByType<TrafficController>();
Link(stream,"session",session);Link(stream,"runner",runner);Link(stream,"cameraRig",UnityEngine.Object.FindAnyObjectByType<RunnerCamera>());Link(stream,"splash",UnityEngine.Object.FindAnyObjectByType<SplashWorldController>());Link(stream,"traffic",traffic);
var old=GameObject.Find("StreetRoot");old.tag="EditorOnly";Link(stream,"editorPreviewStreet",old);Link(traffic,"terrain",stream);
foreach(var p in UnityEngine.Object.FindObjectsByType<PuddleController>(FindObjectsSortMode.None))p.gameObject.tag="EditorOnly";
// Keep the finite street visible in Edit Mode; runtime enables only pooled geometry.
EditorSceneManager.MarkSceneDirty(go.scene);EditorSceneManager.SaveScene(go.scene);AssetDatabase.SaveAssets();
return new{source="EndlessWorld.prefab",editorPreviewPreserved=true,streetLength=4,environmentLength=12,behind=36,ahead=160,guardNotRemovedYet=true};
