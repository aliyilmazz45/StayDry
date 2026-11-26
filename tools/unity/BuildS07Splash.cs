using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Umbrella;
using StayDry.Splash;
using StayDry.Presentation;
if(Application.isPlaying)throw new Exception("Stop Play before setup");
if(UnityEngine.Object.FindAnyObjectByType<SplashWorldController>()!=null)throw new Exception("S07 already built; edit current instance");
const string r="Assets/StayDry/Prefabs/",art="Assets/StayDryArt_v01/Prefabs/";
void Obj(UnityEngine.Object target,string field,UnityEngine.Object value){var so=new SerializedObject(target);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
void Value(UnityEngine.Object target,string field,double value){var so=new SerializedObject(target);var p=so.FindProperty(field);if(p.propertyType==SerializedPropertyType.Integer)p.intValue=(int)value;else p.doubleValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
VisualSlot Slot(GameObject root,GameObject prefab,Vector3 targetSize,bool fitHeight)
{
    var visual=new GameObject("VisualRoot").transform;visual.SetParent(root.transform,false);var slot=root.AddComponent<VisualSlot>();Obj(slot,"visualRoot",visual);slot.Replace(prefab);
    var renderers=slot.CurrentVisual.GetComponentsInChildren<Renderer>(true);var b=renderers[0].bounds;foreach(var renderer in renderers.Skip(1))b.Encapsulate(renderer.bounds);
    Vector3 scale=new Vector3(targetSize.x/Mathf.Max(.001f,b.size.x),fitHeight?targetSize.y/Mathf.Max(.001f,b.size.y):1,targetSize.z/Mathf.Max(.001f,b.size.z));
    var so=new SerializedObject(slot);so.FindProperty("localScale").vector3Value=scale;so.FindProperty("localPosition").vector3Value=new Vector3(0,-b.min.y*scale.y,0);so.ApplyModifiedPropertiesWithoutUndo();slot.Replace(prefab);
    return slot;
}
var water=AssetDatabase.LoadAssetAtPath<GameObject>(art+"RD_Puddle1.prefab");var splash=AssetDatabase.LoadAssetAtPath<GameObject>(art+"FX_SplashSculpt.prefab");
if(water==null||splash==null)throw new Exception("Existing water art missing");
var waveRoot=new GameObject("SplashWaveRoot");var waveView=waveRoot.AddComponent<SplashWaveView>();var shape=new GameObject("ShapeRoot").transform;shape.SetParent(waveRoot.transform,false);
var slot=Slot(shape.gameObject,splash,Vector3.one,true);Obj(waveView,"shapeRoot",shape);Obj(waveView,"visual",slot);
var wavePrefab=PrefabUtility.SaveAsPrefabAsset(waveRoot,r+"SplashWave.prefab");UnityEngine.Object.DestroyImmediate(waveRoot);
var puddleTemplate=new GameObject("PuddleRoot");puddleTemplate.AddComponent<PuddleController>();var puddleSlot=Slot(puddleTemplate,water,new Vector3(3.5f,1,3),false);Obj(puddleTemplate.GetComponent<PuddleController>(),"visual",puddleSlot);
var puddlePrefab=PrefabUtility.SaveAsPrefabAsset(puddleTemplate,r+"Puddle.prefab");UnityEngine.Object.DestroyImmediate(puddleTemplate);
var worldGO=new GameObject("SplashWorldRoot");worldGO.SetActive(false);var world=worldGO.AddComponent<SplashWorldController>();Obj(world,"wavePrefab",wavePrefab);
var left=(GameObject)PrefabUtility.InstantiatePrefab(puddlePrefab,worldGO.transform);left.name="PuddleLeft24";left.transform.position=new Vector3(-4.25f,.015f,24);
var right=(GameObject)PrefabUtility.InstantiatePrefab(puddlePrefab,worldGO.transform);right.name="PuddleRight60";right.transform.position=new Vector3(4.25f,.015f,60);
var a=left.GetComponent<PuddleController>();var bP=right.GetComponent<PuddleController>();
Value(a,"centerZ",24);Value(bP,"centerZ",60);Value(bP,"sourceSide",1);
void Id(PuddleController p,string id){var so=new SerializedObject(p);so.FindProperty("puddleId").stringValue=id;so.ApplyModifiedPropertiesWithoutUndo();}
Id(a,"left-24");Id(bP,"right-60");Obj(a,"world",world);Obj(bP,"world",world);
var ws=new SerializedObject(world);var ps=ws.FindProperty("puddles");ps.arraySize=2;ps.GetArrayElementAtIndex(0).objectReferenceValue=a;ps.GetArrayElementAtIndex(1).objectReferenceValue=bP;ws.ApplyModifiedPropertiesWithoutUndo();
worldGO.SetActive(true);PrefabUtility.SaveAsPrefabAssetAndConnect(worldGO,r+"SplashWorld.prefab",InteractionMode.AutomatedAction);
// Wire scene services only as instance overrides, after saving the reusable source.
Obj(world,"session",UnityEngine.Object.FindAnyObjectByType<RunSessionController>());Obj(world,"runner",UnityEngine.Object.FindAnyObjectByType<RunnerController>());Obj(world,"health",UnityEngine.Object.FindAnyObjectByType<RunHealthController>());Obj(world,"umbrella",UnityEngine.Object.FindAnyObjectByType<UmbrellaController>());
// Re-enable now that scene dependencies have been assigned.
worldGO.SetActive(false);worldGO.SetActive(true);
var preview=new GameObject("S07DevelopmentScenario");preview.SetActive(false);var scenario=preview.AddComponent<SplashPreviewScenario>();
GameObject Vehicle(string name,string model,float x,float z)
{
    var go=new GameObject(name);go.transform.SetParent(preview.transform,false);Slot(go,AssetDatabase.LoadAssetAtPath<GameObject>(art+model),name.Contains("Car")?new Vector3(1.8f,1,3.6f):new Vector3(2,1,4.5f),false);
    go.transform.position=new Vector3(x,0,z);go.transform.rotation=Quaternion.Euler(0,180,0);go.SetActive(false);return go;
}
var car=Vehicle("PreviewCar","VH01_Car.prefab",-4.25f,72);var bus=Vehicle("PreviewMinibus","VH02_Minibus.prefab",4.25f,108);
Obj(scenario,"leftCar",car.transform);Obj(scenario,"rightMinibus",bus.transform);preview.SetActive(true);PrefabUtility.SaveAsPrefabAssetAndConnect(preview,r+"S07PreviewScenario.prefab",InteractionMode.AutomatedAction);
Obj(scenario,"session",UnityEngine.Object.FindAnyObjectByType<RunSessionController>());Obj(scenario,"world",world);preview.SetActive(false);preview.SetActive(true);
var scene=worldGO.scene;EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
return new{worldCount=UnityEngine.Object.FindObjectsByType<SplashWorldController>(FindObjectsSortMode.None).Length,puddleCount=2,leftZ=24,rightZ=60,scriptedPreviewOnly=true,sourcePrefabs=new[]{"Puddle","SplashWave","SplashWorld","S07PreviewScenario"}};
