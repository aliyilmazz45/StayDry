using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Splash;
using StayDry.Traffic;
using StayDry.Presentation;
if(Application.isPlaying)throw new Exception("Stop Play before scene editing");
if(UnityEngine.Object.FindAnyObjectByType<TrafficController>()!=null)throw new Exception("S08 exists; edit current setup");
const string pref="Assets/StayDry/Prefabs/",art="Assets/StayDryArt_v01/Prefabs/";
void Link(UnityEngine.Object target,string name,UnityEngine.Object value){var so=new SerializedObject(target);so.FindProperty(name).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
var old=UnityEngine.Object.FindAnyObjectByType<SplashPreviewScenario>();if(old!=null)old.gameObject.SetActive(false);
var worldSource=PrefabUtility.LoadPrefabContents(pref+"SplashWorld.prefab");
try
{
    var sourceWorld=worldSource.GetComponent<SplashWorldController>();var puddlePrefab=AssetDatabase.LoadAssetAtPath<GameObject>(pref+"Puddle.prefab");
    void Add(string id,int side,double z)
    {
        var go=(GameObject)PrefabUtility.InstantiatePrefab(puddlePrefab,worldSource.transform);go.name="Puddle_"+id;go.transform.localPosition=new Vector3(side*4.25f,.015f,(float)z);var c=go.GetComponent<PuddleController>();
        var so=new SerializedObject(c);so.FindProperty("puddleId").stringValue=id;so.FindProperty("sourceSide").intValue=side;so.FindProperty("centerZ").doubleValue=z;so.ApplyModifiedPropertiesWithoutUndo();Link(c,"world",sourceWorld);
    }
    Add("right-24",1,24);Add("left-60",-1,60);Add("left-84",-1,84);
    var so=new SerializedObject(sourceWorld);var list=so.FindProperty("puddles");var all=worldSource.GetComponentsInChildren<PuddleController>(true);list.arraySize=all.Length;for(int i=0;i<all.Length;i++)list.GetArrayElementAtIndex(i).objectReferenceValue=all[i];so.ApplyModifiedPropertiesWithoutUndo();
    PrefabUtility.SaveAsPrefabAsset(worldSource,pref+"SplashWorld.prefab");
}
finally {PrefabUtility.UnloadPrefabContents(worldSource);}
TrafficVehicleView Vehicle(string name,string model,float width,float length)
{
    var go=new GameObject(name);var view=go.AddComponent<TrafficVehicleView>();var vr=new GameObject("VisualRoot").transform;vr.SetParent(go.transform,false);var slot=go.AddComponent<VisualSlot>();Link(slot,"visualRoot",vr);var source=AssetDatabase.LoadAssetAtPath<GameObject>(art+model);slot.Replace(source);
    var renderers=slot.CurrentVisual.GetComponentsInChildren<Renderer>(true);var bounds=renderers[0].bounds;foreach(var rr in renderers.Skip(1))bounds.Encapsulate(rr.bounds);
    var so=new SerializedObject(slot);so.FindProperty("localScale").vector3Value=new Vector3(width/bounds.size.x,1,length/bounds.size.z);so.FindProperty("localPosition").vector3Value=new Vector3(0,-bounds.min.y,0);so.ApplyModifiedPropertiesWithoutUndo();slot.Replace(source);Link(view,"visual",slot);
    go.transform.rotation=Quaternion.Euler(0,180,0);var asset=PrefabUtility.SaveAsPrefabAsset(go,pref+name+".prefab");UnityEngine.Object.DestroyImmediate(go);return asset.GetComponent<TrafficVehicleView>();
}
var motor=Vehicle("VehicleMotorcycle","VH03_Motorcycle_Rider.prefab",1.05f,2.1f);var car=Vehicle("VehicleCar","VH01_Car.prefab",1.8f,3.6f);var bus=Vehicle("VehicleMinibus","VH02_Minibus.prefab",2,4.5f);
var trafficRoot=new GameObject("TrafficRoot");trafficRoot.SetActive(false);var manager=trafficRoot.AddComponent<TrafficController>();Link(manager,"motorcyclePrefab",motor);Link(manager,"carPrefab",car);Link(manager,"minibusPrefab",bus);
var sequence=trafficRoot.AddComponent<TrafficSequencePreview>();Link(sequence,"traffic",manager);
var ss=new SerializedObject(sequence);var entries=ss.FindProperty("entries");entries.arraySize=3;
double[] times={4,16,24},zs={24,60,84};TrafficPattern[] patterns={TrafficPattern.MotorcycleLeft,TrafficPattern.MotorcycleRight,TrafficPattern.CarLeft};
for(int i=0;i<3;i++){var e=entries.GetArrayElementAtIndex(i);e.FindPropertyRelative("SpawnAt").doubleValue=times[i];e.FindPropertyRelative("CrossingZ").doubleValue=zs[i];e.FindPropertyRelative("Pattern").enumValueIndex=(int)patterns[i];}ss.ApplyModifiedPropertiesWithoutUndo();
trafficRoot.SetActive(true);PrefabUtility.SaveAsPrefabAssetAndConnect(trafficRoot,pref+"TrafficRoot.prefab",InteractionMode.AutomatedAction);
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();Link(manager,"session",session);Link(manager,"runner",UnityEngine.Object.FindAnyObjectByType<RunnerController>());Link(manager,"splash",UnityEngine.Object.FindAnyObjectByType<SplashWorldController>());Link(sequence,"session",session);
trafficRoot.SetActive(false);trafficRoot.SetActive(true);
EditorSceneManager.MarkSceneDirty(trafficRoot.scene);EditorSceneManager.SaveScene(trafficRoot.scene);AssetDatabase.SaveAssets();
return new{managerCount=UnityEngine.Object.FindObjectsByType<TrafficController>(FindObjectsSortMode.None).Length,puddleCount=UnityEngine.Object.FindObjectsByType<PuddleController>(FindObjectsSortMode.None).Length,oldS07FixtureInactive=old==null||!old.gameObject.activeSelf,sourcePrefabs=new[]{"VehicleMotorcycle","VehicleCar","VehicleMinibus","TrafficRoot"},previewSequenceOnly=true};
