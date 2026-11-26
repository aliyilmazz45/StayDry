using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Health;
using StayDry.Umbrella;
if(Application.isPlaying)throw new Exception("Stopped scene required");
void Configure(RunHealthController health,UmbrellaController umbrella){var so=new SerializedObject(health);so.FindProperty("weatherEnabled").boolValue=true;so.FindProperty("umbrella").objectReferenceValue=umbrella;so.ApplyModifiedPropertiesWithoutUndo();}
const string path="Assets/StayDry/Prefabs/RunHealthRoot.prefab";
var source=PrefabUtility.LoadPrefabContents(path);
try{Configure(source.GetComponent<RunHealthController>(),null);PrefabUtility.SaveAsPrefabAsset(source,path);}finally{PrefabUtility.UnloadPrefabContents(source);}
var live=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var um=UnityEngine.Object.FindAnyObjectByType<UmbrellaController>();
if(live==null||um==null)throw new Exception("Missing health/umbrella");
Configure(live,um);EditorSceneManager.MarkSceneDirty(live.gameObject.scene);EditorSceneManager.SaveScene(live.gameObject.scene);AssetDatabase.SaveAssets();
return new{weatherEnabled=live.WeatherEnabled,umbrella=um.name,scene=live.gameObject.scene.path};
