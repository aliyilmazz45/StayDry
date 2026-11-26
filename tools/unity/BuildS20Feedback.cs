using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Splash;
using StayDry.Umbrella;
using StayDry.Economy;
using StayDry.Presentation;
if(Application.isPlaying)throw new Exception("Stop first");
void Link(UnityEngine.Object o,string field,UnityEngine.Object v){var s=new SerializedObject(o);s.FindProperty(field).objectReferenceValue=v;s.ApplyModifiedPropertiesWithoutUndo();}
void Array(UnityEngine.Object o,string field,UnityEngine.Object[] values){var s=new SerializedObject(o);var a=s.FindProperty(field);a.arraySize=values.Length;for(int i=0;i<values.Length;i++)a.GetArrayElementAtIndex(i).objectReferenceValue=values[i];s.ApplyModifiedPropertiesWithoutUndo();}
const string matPath="Assets/StayDry/Prefabs/Visuals/WaterCurtain.mat";var waterMat=AssetDatabase.LoadAssetAtPath<Material>(matPath);if(waterMat==null){waterMat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));waterMat.SetColor("_BaseColor",new Color(.08f,.70f,.86f,1));AssetDatabase.CreateAsset(waterMat,matPath);}
const string wavePath="Assets/StayDry/Prefabs/SplashWave.prefab";var wave=PrefabUtility.LoadPrefabContents(wavePath);try{Link(wave.GetComponent<SplashWaveView>(),"sheetMaterial",waterMat);PrefabUtility.SaveAsPrefabAsset(wave,wavePath);}finally{PrefabUtility.UnloadPrefabContents(wave);}
var root=new GameObject("RunFeedbackRoot");root.SetActive(false);var f=root.AddComponent<RunFeedbackController>();
ParticleSystem Make(string name,string material,int max,bool loop,float rate,float speed,float size,float gravity)
{
 var go=new GameObject(name);go.transform.SetParent(root.transform,false);var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);ps.useAutoRandomSeed=false;ps.randomSeed=(uint)(113+max);var m=ps.main;m.playOnAwake=false;m.loop=loop;m.duration=2;m.maxParticles=max;m.simulationSpace=ParticleSystemSimulationSpace.World;m.startLifetime=new ParticleSystem.MinMaxCurve(.45f,.75f);m.startSpeed=speed;m.startSize=new ParticleSystem.MinMaxCurve(size*.65f,size);m.gravityModifier=gravity;m.startColor=Color.white;m.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;
 var emission=ps.emission;emission.rateOverTime=rate;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.13f;
 var sol=ps.sizeOverLifetime;sol.enabled=true;sol.size=new ParticleSystem.MinMaxCurve(1,new AnimationCurve(new Keyframe(0,.8f),new Keyframe(.25f,1),new Keyframe(1,0)));
 var col=ps.colorOverLifetime;col.enabled=true;var g=new Gradient();g.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(.7f,0),new GradientAlphaKey(.65f,.45f),new GradientAlphaKey(0,1)});col.color=g;
 var r=ps.GetComponent<ParticleSystemRenderer>();r.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/StayDryArt_v01/Materials/Effects/"+material+".mat");r.renderMode=ParticleSystemRenderMode.Billboard;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;r.maxParticleSize=.08f;return ps;
}
var rain=Make("Rain","RainStreak",96,true,85,12,.18f,0);rain.transform.localRotation=Quaternion.Euler(90,0,0);var rs=rain.shape;rs.shapeType=ParticleSystemShapeType.Box;rs.scale=new Vector3(11,20,.1f);var rm=rain.main;rm.startLifetime=.8f;rm.startSize=new ParticleSystem.MinMaxCurve(.65f,.95f);rm.startColor=new Color(.5f,.8f,1,.6f);Link(f,"rain",rain);
Link(f,"impact",Make("Impact","Drop",24,false,0,2.6f,.22f,.6f));Link(f,"shield",Make("Shield","Sparkle",24,false,0,1.5f,.25f,.25f));Link(f,"drying",Make("Drying","Sparkle",24,false,0,.5f,.16f,-.05f));Link(f,"coinSparkle",Make("CoinSparkle","Sparkle",24,false,0,1.4f,.17f,.2f));
var fan=Make("FanWind","Wind",32,true,25,1.5f,.32f,0);fan.transform.localRotation=Quaternion.Euler(-90,0,0);var fs=fan.shape;fs.shapeType=ParticleSystemShapeType.Cone;fs.angle=20;fs.radius=.2f;Link(f,"fanWind",fan);
string[] names={"Rain_Loop","Car_Pass","Motorcycle_Pass","Minibus_Pass","Splash_Hit","Umbrella_Open","Coin_Pickup","Fan_Loop","Fan_Complete","Footstep","UI_Click"};var clips=names.Select(n=>AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/StayDryArt_v01/Audio/"+n+".wav")).ToArray();if(clips.Any(c=>c==null))throw new Exception("Missing existing clip");
foreach(var clip in clips){var importer=(AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));importer.forceToMono=true;var sample=importer.defaultSampleSettings;sample.loadType=AudioClipLoadType.DecompressOnLoad;importer.defaultSampleSettings=sample;importer.SaveAndReimport();}
Array(f,"clips",clips);
AudioSource Voice(string name){var go=new GameObject(name);go.transform.SetParent(root.transform,false);var a=go.AddComponent<AudioSource>();a.playOnAwake=false;a.spatialBlend=0;a.volume=.5f;a.dopplerLevel=0;return a;}
var ra=Voice("RainAudio");ra.clip=clips[0];ra.loop=true;ra.volume=.17f;Link(f,"rainAudio",ra);var fa=Voice("FanAudio");fa.clip=clips[7];fa.loop=true;fa.volume=.4f;Link(f,"fanAudio",fa);var voices=Enumerable.Range(0,8).Select(i=>Voice("Cue"+i)).ToArray();Array(f,"voices",voices);
var prefab=PrefabUtility.SaveAsPrefabAsset(root,"Assets/StayDry/Prefabs/RunFeedbackRoot.prefab");UnityEngine.Object.DestroyImmediate(root);if(UnityEngine.Object.FindAnyObjectByType<RunFeedbackController>()!=null)throw new Exception("Feedback already present");var instance=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var live=instance.GetComponent<RunFeedbackController>();
Link(live,"session",UnityEngine.Object.FindAnyObjectByType<RunSessionController>());var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();Link(live,"runner",runner);Link(live,"health",UnityEngine.Object.FindAnyObjectByType<RunHealthController>());Link(live,"splash",UnityEngine.Object.FindAnyObjectByType<SplashWorldController>());Link(live,"umbrella",UnityEngine.Object.FindAnyObjectByType<UmbrellaController>());Link(live,"coins",UnityEngine.Object.FindAnyObjectByType<RunCoinController>());Link(live,"umbrellaTarget",UnityEngine.Object.FindAnyObjectByType<UmbrellaAimView>().TiltPivot);Array(live,"clickButtons",UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Include,FindObjectsSortMode.None));instance.SetActive(true);
StayDry.EditorTools.PortraitPreview.Apply();EditorSceneManager.MarkSceneDirty(instance.scene);EditorSceneManager.SaveScene(instance.scene);AssetDatabase.SaveAssets();return new{particleSystems=6,maxParticles=224,audioSources=10,existingClips=11,waterSheets=3,waterDrops=12,minimumSplashLife=.9,gainOwner="PlayerProfileController AudioListener.volume",physicsChanged=false};
