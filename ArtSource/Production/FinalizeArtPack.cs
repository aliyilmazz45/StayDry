using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

var rootPath="Assets/StayDryArt_v01";
AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
var original=SceneManager.GetActiveScene();
if(EditorApplication.isPlaying || original.isDirty) throw new InvalidOperationException("Stopped Editor and saved scene required.");
var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
SceneManager.SetActiveScene(scene);
Directory.CreateDirectory(rootPath+"/Prefabs/Wetness");
Directory.CreateDirectory(rootPath+"/Prefabs/AlternateColours");
Directory.CreateDirectory(rootPath+"/Prefabs/Effects");
Directory.CreateDirectory(rootPath+"/Materials/Wetness");
Directory.CreateDirectory(rootPath+"/Materials/AlternateColours");
Directory.CreateDirectory(rootPath+"/Materials/Effects");
var wetCount=0;var alternateCount=0;
foreach(var file in Directory.GetFiles(rootPath+"/Prefabs","*.prefab").Where(p=>Path.GetFileName(p).StartsWith("CH")))
{
 var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(file.Replace('\\','/'));
 foreach(var level in new[]{25,50,75,100})
 {
  var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);obj.name=prefab.name+"_Wet"+level.ToString("000");
  foreach(var renderer in obj.GetComponentsInChildren<Renderer>(true))
  {
   renderer.sharedMaterials=renderer.sharedMaterials.Select(src=>{
    if(!src.name.StartsWith("Wet_"))return src;
    var path=rootPath+"/Materials/Wetness/"+src.name+"_"+level+".mat";
    var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
    if(mat==null){mat=new Material(src);AssetDatabase.CreateAsset(mat,path);}
    mat.SetColor("_BaseColor",src.GetColor("_BaseColor")*(1-.42f*level/100f));
    mat.SetFloat("_Smoothness",.3f+.5f*level/100f);EditorUtility.SetDirty(mat);return mat;
   }).ToArray();
  }
  PrefabUtility.SaveAsPrefabAsset(obj,rootPath+"/Prefabs/Wetness/"+obj.name+".prefab");
  UnityEngine.Object.DestroyImmediate(obj);wetCount++;
 }
}
foreach(var name in new[]{"CL01_Raincoat","CL02_Boots","CL03_Cap","UM01_UmbrellaOpen","UM02_UmbrellaClosed","VH01_Car","VH02_Minibus","VH03_Motorcycle_Rider"})
{
 var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(rootPath+"/Prefabs/"+name+".prefab");
 var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);obj.name=name+"_Alt";
 foreach(var renderer in obj.GetComponentsInChildren<Renderer>(true))renderer.sharedMaterials=renderer.sharedMaterials.Select(src=>{
  var key=src.name;
  var change=key.Contains("yellow")||key.Contains("teal")||key.Contains("red")||key.Contains("navy");
  if(!change)return src;
  var path=rootPath+"/Materials/AlternateColours/"+key+"_Alt.mat";
  var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(mat==null){mat=new Material(src);AssetDatabase.CreateAsset(mat,path);}
  mat.SetColor("_BaseColor",key.Contains("yellow")?new Color(.11f,.62f,.65f):key.Contains("navy")?new Color(.60f,.12f,.19f):new Color(.94f,.65f,.10f));EditorUtility.SetDirty(mat);return mat;
 }).ToArray();
 PrefabUtility.SaveAsPrefabAsset(obj,rootPath+"/Prefabs/AlternateColours/"+obj.name+".prefab");UnityEngine.Object.DestroyImmediate(obj);alternateCount++;
}
var effectCount=0;
foreach(var name in new[]{"RainStreak","Drop","Ripple","Splash","Wind","Sparkle"})
{
 var go=new GameObject("FX_"+name);var ps=go.AddComponent<ParticleSystem>();
 var main=ps.main;main.duration=2f;main.loop=name=="RainStreak"||name=="Drop"||name=="Wind";main.startLifetime=name=="RainStreak"?.55f:.8f;main.startSize=name=="RainStreak"?.16f:name=="Ripple"?.35f:.2f;main.startSpeed=name=="RainStreak"?7f:name=="Ripple"?0f:1f;main.maxParticles=200;main.simulationSpace=ParticleSystemSimulationSpace.Local;
 var emission=ps.emission;emission.rateOverTime=main.loop?35:0;
 if(!main.loop)emission.SetBursts(new[]{new ParticleSystem.Burst(0, (short)12)});
 var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=name=="RainStreak"?new Vector3(4,1,6):new Vector3(.3f,.1f,.3f);
 var colour=ps.colorOverLifetime;colour.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.15f),new GradientAlphaKey(0,1)});colour.color=gradient;
 if(name=="RainStreak")go.transform.rotation=Quaternion.Euler(90,0,0);
 var shader=Shader.Find("Universal Render Pipeline/Particles/Unlit");if(shader==null)throw new InvalidOperationException("Particle shader missing.");
 var path=rootPath+"/Materials/Effects/"+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
 if(mat==null){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
 mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(rootPath+"/FX/"+name+".png"));mat.SetFloat("_Surface",1);mat.SetFloat("_SrcBlend",(float)UnityEngine.Rendering.BlendMode.SrcAlpha);mat.SetFloat("_DstBlend",(float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);mat.SetFloat("_ZWrite",0);mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.renderQueue=3000;EditorUtility.SetDirty(mat);
 go.GetComponent<ParticleSystemRenderer>().sharedMaterial=mat;
 PrefabUtility.SaveAsPrefabAsset(go,rootPath+"/Prefabs/Effects/"+go.name+".prefab");UnityEngine.Object.DestroyImmediate(go);effectCount++;
}
AssetDatabase.SaveAssets();SceneManager.SetActiveScene(original);EditorSceneManager.CloseScene(scene,true);
return new {wetnessVariants=wetCount,alternateColourVariants=alternateCount,effectPrefabs=effectCount,totalPrefabs=Directory.GetFiles(rootPath+"/Prefabs","*.prefab",SearchOption.AllDirectories).Length,audioClips=Directory.GetFiles(rootPath+"/Audio","*.wav").Length};
