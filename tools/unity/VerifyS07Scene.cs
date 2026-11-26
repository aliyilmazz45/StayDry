using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Splash;
using StayDry.Run;
using StayDry.Health;
using StayDry.Umbrella;
using StayDry.Presentation;
if(Application.isPlaying)throw new Exception("Expected stopped scene");
var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();int missing=0;
void Inspect(GameObject root){foreach(var t in root.GetComponentsInChildren<Transform>(true))missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);}
foreach(var root in scene.GetRootGameObjects())Inspect(root);
foreach(var p in new[]{"Puddle","SplashWave","SplashWorld","S07PreviewScenario"})Inspect(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/"+p+".prefab"));
var world=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();var so=new SerializedObject(world);
bool links=true;foreach(var f in new[]{"session","runner","health","umbrella","wavePrefab"})links&=so.FindProperty(f).objectReferenceValue!=null;
int count=UnityEngine.Object.FindObjectsByType<SplashWorldController>(FindObjectsSortMode.None).Length;
var puddles=UnityEngine.Object.FindObjectsByType<PuddleController>(FindObjectsSortMode.None);bool wet=true;int waterColliders=0;
foreach(var puddle in puddles){wet&=puddle.WaterActive;waterColliders+=puddle.GetComponentsInChildren<Collider>(true).Length;links&=new SerializedObject(puddle).FindProperty("world").objectReferenceValue==world;}
var preview=UnityEngine.Object.FindAnyObjectByType<SplashPreviewScenario>();var ps=new SerializedObject(preview);links&=ps.FindProperty("session").objectReferenceValue!=null&&ps.FindProperty("world").objectReferenceValue==world;
if(missing!=0||!links||count!=1||puddles.Length!=2||!wet||waterColliders!=0)throw new Exception("Scene/prefab missing scripts/bindings/water collision mismatch");
if(scene.isDirty)EditorSceneManager.SaveScene(scene);
return new{scene=scene.path,playing=Application.isPlaying,dirty=scene.isDirty,missingScripts=missing,worldCount=count,puddleCount=puddles.Length,sceneLinks=links,defaultPuddlesWet=wet,waterColliders,previewIsDevelopmentFixture=true};
