using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEditor.Animations;
using StayDry.Run;
using StayDry.Runner;
using StayDry.World;
using StayDry.Presentation;

const string root="Assets/StayDry";
const string art="Assets/StayDryArt_v01/Prefabs/";
var scene=SceneManager.GetActiveScene();
if(EditorApplication.isPlaying||scene.isDirty||scene.path!=root+"/Scenes/RunLoop.unity")throw new InvalidOperationException("Open saved RunLoop outside Play Mode.");
if(scene.GetRootGameObjects().Any(o=>o.name=="StreetRoot"||o.name=="PlayerRoot"))throw new InvalidOperationException("S03 roots already exist; edit them without rebuilding the scene.");
Directory.CreateDirectory(root+"/Art/StreetMeshes");Directory.CreateDirectory(root+"/Prefabs/Visuals");Directory.CreateDirectory(root+"/Animation");
void ObjectField(UnityEngine.Object obj,string field,UnityEngine.Object value){var so=new SerializedObject(obj);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
GameObject Model(string name,Transform parent,Vector3 position,Vector3 scale,Quaternion rotation)
{
 var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(art+name+".prefab");if(prefab==null)throw new InvalidOperationException("Missing art: "+name);
 var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localRotation=rotation;go.transform.localScale=scale;return go;
}
void AlignTop(GameObject go,float top)
{
 var renderers=go.GetComponentsInChildren<Renderer>(true);var b=renderers[0].bounds;foreach(var r in renderers.Skip(1))b.Encapsulate(r.bounds);
 go.transform.position+=Vector3.up*(top-b.max.y);
}
VisualSlot Slot(GameObject owner,Transform container,GameObject source,GameObject instance)
{
 var slot=owner.AddComponent<VisualSlot>();ObjectField(slot,"visualRoot",container);ObjectField(slot,"visualPrefab",source);ObjectField(slot,"currentVisual",instance);return slot;
}
var sourceArt=new GameObject("StreetArtSource");
var walk=Model("RD_Walkway",sourceArt.transform,Vector3.zero,Vector3.one,Quaternion.identity);AlignTop(walk,0);
for(int side=-1;side<=1;side+=2)
{
 var road=Model("RD_Asphalt",sourceArt.transform,new Vector3(side*3.62f,0,0),Vector3.one,Quaternion.identity);AlignTop(road,-.15f);
 var sideWalk=Model("RD_Walkway",sourceArt.transform,new Vector3(side*6.02f,0,0),new Vector3(1.6f/3.6f,1,1),Quaternion.identity);AlignTop(sideWalk,0);
 for(int i=0;i<4;i++){var curb=Model("RD_CurbStraight",sourceArt.transform,new Vector3(side*1.91f,0,i-1.5f),Vector3.one,Quaternion.identity);AlignTop(curb,.025f);}
}
var rawPrefab=PrefabUtility.SaveAsPrefabAsset(sourceArt,root+"/Prefabs/Visuals/StreetArtSource.prefab");
// Bake a shared, small set of meshes per material; the editable nested source prefab is retained.
var groups=new Dictionary<Material,List<CombineInstance>>();
foreach(var filter in sourceArt.GetComponentsInChildren<MeshFilter>(true))
{
 var renderer=filter.GetComponent<MeshRenderer>();if(renderer==null||filter.sharedMesh==null)continue;
 for(int i=0;i<filter.sharedMesh.subMeshCount;i++)
 {
  var material=renderer.sharedMaterials[Math.Min(i,renderer.sharedMaterials.Length-1)];
  if(!groups.TryGetValue(material,out var list)){list=new List<CombineInstance>();groups[material]=list;}
  list.Add(new CombineInstance{mesh=filter.sharedMesh,subMeshIndex=i,transform=sourceArt.transform.worldToLocalMatrix*filter.transform.localToWorldMatrix});
 }
}
var combined=new GameObject("StreetArt");int meshIndex=0;
foreach(var group in groups)
{
 var mesh=new Mesh{name="Street_"+meshIndex};mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;mesh.CombineMeshes(group.Value.ToArray(),true,true);mesh.RecalculateBounds();
 AssetDatabase.CreateAsset(mesh,root+"/Art/StreetMeshes/Street_"+meshIndex+".asset");
 var go=new GameObject("Surface_"+group.Key.name,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(combined.transform,false);go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=group.Key;meshIndex++;
}
var streetVisual=PrefabUtility.SaveAsPrefabAsset(combined,root+"/Prefabs/Visuals/StreetArt.prefab");UnityEngine.Object.DestroyImmediate(sourceArt);UnityEngine.Object.DestroyImmediate(combined);
var segment=new GameObject("StreetSegment");
var floor=segment.AddComponent<BoxCollider>();floor.center=new Vector3(0,-.12f,2);floor.size=new Vector3(3.6f,.24f,4);
var entry=new GameObject("Entry").transform;entry.SetParent(segment.transform,false);
var exit=new GameObject("Exit").transform;exit.SetParent(segment.transform,false);exit.localPosition=Vector3.forward*4;
var segmentVisual=new GameObject("VisualRoot").transform;segmentVisual.SetParent(segment.transform,false);segmentVisual.localPosition=Vector3.forward*2;
var visible=(GameObject)PrefabUtility.InstantiatePrefab(streetVisual,scene);visible.transform.SetParent(segmentVisual,false);
Slot(segment,segmentVisual,streetVisual,visible);
var segmentInfo=segment.AddComponent<StreetSegment>();ObjectField(segmentInfo,"entry",entry);ObjectField(segmentInfo,"exit",exit);
var segmentPrefab=PrefabUtility.SaveAsPrefabAsset(segment,root+"/Prefabs/StreetSegment.prefab");UnityEngine.Object.DestroyImmediate(segment);
var streetRoot=new GameObject("StreetRoot");
for(int i=-2;i<28;i++)
{
 var go=(GameObject)PrefabUtility.InstantiatePrefab(segmentPrefab,scene);go.name="StreetSegment_"+(i+2).ToString("00");go.transform.SetParent(streetRoot.transform,false);go.transform.localPosition=new Vector3(0,0,i*4);
}
var decorRoot=new GameObject("DecorRoot");decorRoot.transform.SetParent(streetRoot.transform,false);
for(int i=0;i<14;i++)for(int side=-1;side<=1;side+=2)
{
 var wrapper=new GameObject("FacadeRoot_"+i+"_"+side);wrapper.transform.SetParent(decorRoot.transform,false);wrapper.transform.localPosition=new Vector3(side*6.95f,0,i*8-4);wrapper.transform.localRotation=Quaternion.Euler(0,-side*90,0);
 var vr=new GameObject("VisualRoot").transform;vr.SetParent(wrapper.transform,false);
 string name=i%3==0?"EN_Shop_0"+(i%2+1):"EN_House_0"+(i%3+1);
 var model=Model(name,vr,Vector3.zero,Vector3.one,Quaternion.identity);Slot(wrapper,vr,AssetDatabase.LoadAssetAtPath<GameObject>(art+name+".prefab"),model);
 if(i%2==0)Model("EN_Lamp",decorRoot.transform,new Vector3(side*5.55f,0,i*8-6),Vector3.one,Quaternion.identity);
}
// A visual-only running presentation. Logical movement remains on the actor root.
var originalCharacter=AssetDatabase.LoadAssetAtPath<GameObject>(art+"CH04_01.prefab");
var character=(GameObject)PrefabUtility.InstantiatePrefab(originalCharacter,scene);
var controller=AnimatorController.CreateAnimatorControllerAtPath(root+"/Animation/TemporaryRunner.controller");
var fbx="Assets/StayDryArt_v01/Models/CH04_01/CH04_01.fbx";
var run=AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>().First(c=>c.name.EndsWith("|Run"));
var clip=UnityEngine.Object.Instantiate(run);clip.name="TemporaryRun";var clipSettings=AnimationUtility.GetAnimationClipSettings(clip);clipSettings.loopTime=true;AnimationUtility.SetAnimationClipSettings(clip,clipSettings);AssetDatabase.CreateAsset(clip,root+"/Animation/TemporaryRun.anim");
var state=controller.layers[0].stateMachine.AddState("Run");state.motion=clip;controller.layers[0].stateMachine.defaultState=state;
var modelAsset=AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
var modelRoot=character.GetComponentsInChildren<Transform>(true).First(t=>PrefabUtility.GetCorrespondingObjectFromOriginalSource(t.gameObject)==modelAsset);
var animator=modelRoot.GetComponent<Animator>();if(animator==null)animator=modelRoot.gameObject.AddComponent<Animator>();animator.runtimeAnimatorController=controller;animator.applyRootMotion=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
var characterPrefab=PrefabUtility.SaveAsPrefabAsset(character,root+"/Prefabs/Visuals/TemporaryCharacter.prefab");UnityEngine.Object.DestroyImmediate(character);
var player=new GameObject("PlayerRoot");player.transform.position=new Vector3(0,.025f,0);
var body=player.AddComponent<CharacterController>();body.center=new Vector3(0,.95f,0);body.height=1.9f;body.radius=.22f;body.skinWidth=.02f;body.minMoveDistance=0;body.stepOffset=.1f;
var cameraTarget=new GameObject("CameraTarget").transform;cameraTarget.SetParent(player.transform,false);cameraTarget.localPosition=new Vector3(0,1.25f,0);
var umbrella=new GameObject("UmbrellaPivot").transform;umbrella.SetParent(player.transform,false);umbrella.localPosition=new Vector3(.3f,1.25f,0);
var playerVisual=new GameObject("VisualRoot").transform;playerVisual.SetParent(player.transform,false);
var charInstance=(GameObject)PrefabUtility.InstantiatePrefab(characterPrefab,scene);charInstance.transform.SetParent(playerVisual,false);
var visualSlot=Slot(player,playerVisual,characterPrefab,charInstance);
var runner=player.AddComponent<RunnerController>();ObjectField(runner,"visual",visualSlot);ObjectField(runner,"cameraTarget",cameraTarget);ObjectField(runner,"umbrellaPivot",umbrella);
var playerPrefab=PrefabUtility.SaveAsPrefabAssetAndConnect(player,root+"/Prefabs/Player.prefab",InteractionMode.AutomatedAction);
var session=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<RunSessionController>(true)).Single();ObjectField(runner,"session",session);
var camera=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Camera>(true)).Single(c=>c.CompareTag("MainCamera"));camera.fieldOfView=52;camera.nearClipPlane=.1f;camera.farClipPlane=90;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.35f,.46f,.56f);
var follow=camera.gameObject.AddComponent<RunnerCamera>();ObjectField(follow,"session",session);ObjectField(follow,"target",cameraTarget);follow.Snap();
var lightGO=new GameObject("StreetSun");var light=lightGO.AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.5f;lightGO.transform.rotation=Quaternion.Euler(48,-35,0);light.shadows=LightShadows.Soft;
RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.65f,.7f,.78f);RenderSettings.fog=true;RenderSettings.fogColor=camera.backgroundColor;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=40;RenderSettings.fogEndDistance=82;
var oldCanvas=scene.GetRootGameObjects().Single(r=>r.name=="S02CheckCanvas");oldCanvas.SetActive(false);
var inputGO=new GameObject("PCMovementPreview");var input=inputGO.AddComponent<RunnerKeyboardInput>();ObjectField(input,"session",session);ObjectField(input,"runner",runner);
var canvasGO=new GameObject("S03PreviewCanvas",typeof(RectTransform),typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler),typeof(UnityEngine.UI.GraphicRaycaster));canvasGO.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
var scaler=canvasGO.GetComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(540,960);scaler.matchWidthOrHeight=1;
var panel=new GameObject("MovementReadout",typeof(RectTransform),typeof(UnityEngine.UI.Image));panel.transform.SetParent(canvasGO.transform,false);var panelRect=panel.GetComponent<RectTransform>();panelRect.anchorMin=new Vector2(0,1);panelRect.anchorMax=Vector2.one;panelRect.pivot=new Vector2(.5f,1);panelRect.offsetMin=new Vector2(14,-150);panelRect.offsetMax=new Vector2(-14,-18);panel.GetComponent<UnityEngine.UI.Image>().color=new Color(.035f,.075f,.11f,.88f);
var textGO=new GameObject("Readout",typeof(RectTransform),typeof(UnityEngine.UI.Text));textGO.transform.SetParent(panel.transform,false);var tr=textGO.GetComponent<RectTransform>();tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=new Vector2(16,40);tr.offsetMax=new Vector2(-16,-10);var text=textGO.GetComponent<UnityEngine.UI.Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=17;text.color=Color.white;text.raycastTarget=false;
var hud=panel.AddComponent<RunnerMovementPanel>();ObjectField(hud,"session",session);ObjectField(hud,"runner",runner);ObjectField(hud,"readout",text);
string[] labels={"Başlat / devam","Duraklat","Yeniden"};UnityEngine.Events.UnityAction[] actions={input.StartRun,input.TogglePause,input.RestartRun};
for(int i=0;i<3;i++)
{
 var go=new GameObject("Action_"+i,typeof(RectTransform),typeof(UnityEngine.UI.Image),typeof(UnityEngine.UI.Button));go.transform.SetParent(panel.transform,false);var r=go.GetComponent<RectTransform>();r.anchorMin=new Vector2(i/3f,0);r.anchorMax=new Vector2((i+1)/3f,0);r.offsetMin=new Vector2(8,8);r.offsetMax=new Vector2(-8,36);go.GetComponent<UnityEngine.UI.Image>().color=new Color(.12f,.33f,.38f);UnityEventTools.AddPersistentListener(go.GetComponent<UnityEngine.UI.Button>().onClick,actions[i]);
 var l=new GameObject("Label",typeof(RectTransform),typeof(UnityEngine.UI.Text));l.transform.SetParent(go.transform,false);var lr=l.GetComponent<RectTransform>();lr.anchorMin=Vector2.zero;lr.anchorMax=Vector2.one;lr.offsetMin=lr.offsetMax=Vector2.zero;var t=l.GetComponent<UnityEngine.UI.Text>();t.font=text.font;t.fontSize=14;t.text=labels[i];t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;
}
if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Scene save failed.");AssetDatabase.SaveAssets();
return new {playerPrefab=root+"/Prefabs/Player.prefab",streetPrefab=root+"/Prefabs/StreetSegment.prefab",scene=scene.path,segments=30,combinedMaterials=meshIndex,editableSource=root+"/Prefabs/Visuals/StreetArtSource.prefab",surfaceY=0,laneSpacing=1.1,previewLimit=100};
