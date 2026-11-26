using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Splash;
using StayDry.Traffic;
if(Application.isPlaying)throw new Exception("Expected stopped RunLoop");
var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();int missing=0;
void Inspect(GameObject root){foreach(var t in root.GetComponentsInChildren<Transform>(true))missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);}
foreach(var root in scene.GetRootGameObjects())Inspect(root);
foreach(var name in new[]{"VehicleMotorcycle","VehicleCar","VehicleMinibus","TrafficRoot","SplashWorld"})Inspect(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/"+name+".prefab"));
var manager=UnityEngine.Object.FindAnyObjectByType<TrafficController>();var sequence=UnityEngine.Object.FindAnyObjectByType<TrafficSequencePreview>();var world=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();
UnityEngine.Object Field(UnityEngine.Object obj,string field)=>new SerializedObject(obj).FindProperty(field).objectReferenceValue;
bool links=Field(manager,"session")==UnityEngine.Object.FindAnyObjectByType<RunSessionController>()&&Field(manager,"runner")==UnityEngine.Object.FindAnyObjectByType<RunnerController>()&&Field(manager,"splash")==world&&Field(sequence,"traffic")==manager&&Field(sequence,"session")==Field(manager,"session");
var old=UnityEngine.Object.FindObjectsByType<SplashPreviewScenario>(FindObjectsInactive.Include,FindObjectsSortMode.None);bool oldOff=old.Length==1&&!old[0].gameObject.activeSelf;
int models=0,colliders=0;foreach(var field in new[]{"motorcyclePrefab","carPrefab","minibusPrefab"})
{
    var view=(TrafficVehicleView)Field(manager,field);if(view==null||view.Visual==null||view.Visual.Root==null)throw new Exception("Vehicle prefab model link missing");models+=view.GetComponentsInChildren<Renderer>(true).Length>0?1:0;colliders+=view.GetComponentsInChildren<Collider>(true).Length;
}
var puddles=UnityEngine.Object.FindObjectsByType<PuddleController>(FindObjectsSortMode.None);bool puddlesValid=puddles.Length==5&&puddles.Select(p=>p.Definition.Id).Distinct().Count()==5&&puddles.All(p=>p.WaterActive&&Field(p,"world")==world);
var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/TrafficRoot.prefab");bool sourceLink=Field(source.GetComponent<TrafficSequencePreview>(),"traffic")==source.GetComponent<TrafficController>();
int managerCount=UnityEngine.Object.FindObjectsByType<TrafficController>(FindObjectsSortMode.None).Length;
if(!links||!oldOff||!puddlesValid||!sourceLink||managerCount!=1||models!=3||colliders!=0||missing!=0)throw new Exception("Traffic scene/source binding regression");
if(scene.isDirty)EditorSceneManager.SaveScene(scene);
return new{scene=scene.path,playing=Application.isPlaying,dirty=scene.isDirty,missingScripts=missing,managerCount,sceneLinks=links,internalSourceLink=sourceLink,oldS07FixtureInactive=oldOff,puddleCount=puddles.Length,puddlesValid,vehicleModels=models,vehicleColliders=colliders,defaultSequenceEnabled=sequence.enabled};
