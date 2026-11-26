using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.UI;
using StayDry.Input;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Presentation;

const string root="Assets/StayDry";
var scene=SceneManager.GetActiveScene();
if(EditorApplication.isPlaying||scene.isDirty||scene.path!=root+"/Scenes/RunLoop.unity")throw new InvalidOperationException("Saved RunLoop scene outside Play Mode required.");
if(UnityEngine.Object.FindAnyObjectByType<RunInputRouter>()!=null)throw new InvalidOperationException("S04 input already exists; edit current links.");
Directory.CreateDirectory(root+"/Prefabs/UI");
void Link(UnityEngine.Object obj,string name,UnityEngine.Object value){var so=new SerializedObject(obj);so.FindProperty(name).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
void Vector(UnityEngine.Object obj,string name,Vector3 value){var so=new SerializedObject(obj);so.FindProperty(name).vector3Value=value;so.ApplyModifiedPropertiesWithoutUndo();}
GameObject Rect(string name,Transform parent,Vector2 position,Vector2 size)
{
 var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=Vector2.zero;r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=position;r.sizeDelta=size;return go;
}
UnityEngine.UI.Image Image(GameObject go,string sprite,bool raycast)
{
 var i=go.AddComponent<UnityEngine.UI.Image>();if(sprite!=null)i.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/StayDryArt_v01/UI/"+sprite+".png");i.raycastTarget=raycast;return i;
}
var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
UnityEngine.UI.Text Caption(string name,Transform parent,Vector2 pos,string value)
{
 var go=Rect(name,parent,pos,new Vector2(224,28));var t=go.AddComponent<UnityEngine.UI.Text>();t.font=font;t.fontSize=17;t.alignment=TextAnchor.MiddleCenter;t.color=new Color(.96f,.94f,.85f);t.text=value;t.raycastTarget=false;return t;
}
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();
var inputRoot=new GameObject("RunInputRoot");var router=inputRoot.AddComponent<RunInputRouter>();Link(router,"session",session);Link(router,"runner",runner);
var keyboard=UnityEngine.Object.FindAnyObjectByType<RunnerKeyboardInput>();Link(keyboard,"inputRouter",router);
var canvasGO=new GameObject("LeftControlsCanvas",typeof(RectTransform),typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler),typeof(UnityEngine.UI.GraphicRaycaster));
var canvas=canvasGO.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=20;
var scaler=canvasGO.GetComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(540,960);scaler.matchWidthOrHeight=.5f;
var safe=new GameObject("SafeArea",typeof(RectTransform));safe.transform.SetParent(canvasGO.transform,false);var sr=safe.GetComponent<RectTransform>();sr.anchorMin=Vector2.zero;sr.anchorMax=Vector2.one;sr.offsetMin=sr.offsetMax=Vector2.zero;
var controls=Rect("LeftControls",safe.transform,Vector2.zero,new Vector2(250,390));var cr=controls.GetComponent<RectTransform>();cr.pivot=Vector2.zero;
var moveGO=Rect("MovementController",controls.transform,new Vector2(104,116),new Vector2(156,156));Image(moveGO,"ControllerBase",true);
var moveThumb=Rect("MovementThumb",moveGO.transform,Vector2.zero,new Vector2(48,48));moveThumb.GetComponent<RectTransform>().anchorMin=moveThumb.GetComponent<RectTransform>().anchorMax=new Vector2(.5f,.5f);Image(moveThumb,"ControllerThumb",false);
Caption("MovementCaption",controls.transform,new Vector2(104,215),"HAREKET");
var movement=moveGO.AddComponent<TouchMovementControl>();Link(movement,"area",moveGO.GetComponent<RectTransform>());Link(movement,"thumb",moveThumb.GetComponent<RectTransform>());
var barGO=Rect("UmbrellaBar",controls.transform,new Vector2(126,292),new Vector2(208,82));var hit=Image(barGO,null,true);hit.color=Color.clear;
var barGraphic=Rect("TrackGraphic",barGO.transform,Vector2.zero,new Vector2(208,208));barGraphic.GetComponent<RectTransform>().anchorMin=barGraphic.GetComponent<RectTransform>().anchorMax=new Vector2(.5f,.5f);Image(barGraphic,"UmbrellaTrack",false);
var barThumb=Rect("UmbrellaThumb",barGO.transform,Vector2.zero,new Vector2(42,42));barThumb.GetComponent<RectTransform>().anchorMin=barThumb.GetComponent<RectTransform>().anchorMax=new Vector2(.5f,.5f);Image(barThumb,"UmbrellaThumb",false);
var caption=Caption("UmbrellaCaption",controls.transform,new Vector2(126,350),"ŞEMSİYE · ÜSTTE");
var umbrellaControl=barGO.AddComponent<TouchUmbrellaControl>();Link(umbrellaControl,"area",barGO.GetComponent<RectTransform>());Link(umbrellaControl,"thumb",barThumb.GetComponent<RectTransform>());Link(umbrellaControl,"caption",caption);
var safeControl=canvasGO.AddComponent<SafeAreaControls>();Link(safeControl,"area",sr);Link(safeControl,"controls",cr);
PrefabUtility.SaveAsPrefabAssetAndConnect(canvasGO,root+"/Prefabs/UI/LeftControls.prefab",InteractionMode.AutomatedAction);
Link(movement,"router",router);Link(umbrellaControl,"router",router);
// The model is replaceable; all steering is on the stable pivot, outside its mesh hierarchy.
var umbrellaRoot=new GameObject("UmbrellaRoot");umbrellaRoot.transform.SetParent(runner.UmbrellaPivot,false);
var tilt=new GameObject("TiltPivot").transform;tilt.SetParent(umbrellaRoot.transform,false);
var visual=new GameObject("VisualRoot").transform;visual.SetParent(tilt,false);
var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDryArt_v01/Prefabs/UM01_UmbrellaOpen.prefab");
var model=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);model.transform.SetParent(visual,false);model.transform.localPosition=new Vector3(0,-.19f,0);
var slot=umbrellaRoot.AddComponent<VisualSlot>();Link(slot,"visualRoot",visual);Link(slot,"visualPrefab",prefab);Link(slot,"currentVisual",model);Vector(slot,"localPosition",new Vector3(0,-.19f,0));
var aim=umbrellaRoot.AddComponent<UmbrellaAimView>();Link(aim,"tiltPivot",tilt);
PrefabUtility.SaveAsPrefabAssetAndConnect(umbrellaRoot,root+"/Prefabs/Umbrella.prefab",InteractionMode.AutomatedAction);Link(aim,"input",router);
var eventSystem=UnityEngine.Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>();eventSystem.sendNavigationEvents=false;
eventSystem.GetComponent<InputSystemUIInputModule>().pointerBehavior=UIPointerBehavior.SingleMouseOrPenButMultiTouchAndTrack;
AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
return new{scene=scene.path,uiPrefab=root+"/Prefabs/UI/LeftControls.prefab",umbrellaPrefab=root+"/Prefabs/Umbrella.prefab",movementSize=new[]{156,156},barSize=new[]{208,82},bothControlsOnLeft=true,pointerBehavior=eventSystem.GetComponent<InputSystemUIInputModule>().pointerBehavior.ToString()};
