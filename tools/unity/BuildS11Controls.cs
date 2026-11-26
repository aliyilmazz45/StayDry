using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Runner;
using StayDry.Input;
using StayDry.Traffic;
using StayDry.Splash;
if(Application.isPlaying)throw new Exception("Stop Play before editing");
if(UnityEngine.Object.FindAnyObjectByType<TouchSwipeControl>()!=null)throw new Exception("S11 input already exists");
void Set(UnityEngine.Object target,string field,Action<SerializedProperty> edit){var so=new SerializedObject(target);edit(so.FindProperty(field));so.ApplyModifiedPropertiesWithoutUndo();}
void Flag(UnityEngine.Object t,string f,bool v)=>Set(t,f,p=>p.boolValue=v);
void Link(UnityEngine.Object t,string f,UnityEngine.Object v)=>Set(t,f,p=>p.objectReferenceValue=v);
const string pref="Assets/StayDry/Prefabs/";
foreach(var spec in new[]{("Player",typeof(RunnerController)),("TrafficRoot",typeof(TrafficController)),("SplashWorld",typeof(SplashWorldController))})
{
    var asset=PrefabUtility.LoadPrefabContents(pref+spec.Item1+".prefab");try{var c=asset.GetComponent(spec.Item2);if(c is RunnerController){Flag(c,"useSpeedRamp",true);Flag(c,"allowLongitudinalInput",false);}else if(c is TrafficController){Flag(c,"useSpeedRamp",true);var finite=asset.GetComponent<TrafficSequencePreview>();if(finite!=null)finite.enabled=false;}else Set(c,"waveSpeed",p=>p.doubleValue=8);PrefabUtility.SaveAsPrefabAsset(asset,pref+spec.Item1+".prefab");}finally{PrefabUtility.UnloadPrefabContents(asset);}
}
var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();Flag(runner,"useSpeedRamp",true);Flag(runner,"allowLongitudinalInput",false);var traffic=UnityEngine.Object.FindAnyObjectByType<TrafficController>();Flag(traffic,"useSpeedRamp",true);Set(UnityEngine.Object.FindAnyObjectByType<SplashWorldController>(),"waveSpeed",p=>p.doubleValue=8);
var router=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();Flag(router,"swipeMode",true);
// S04's router was a plain scene object; store its reusable source now.
var routerState=new SerializedObject(router);var sessionRef=routerState.FindProperty("session").objectReferenceValue;Link(router,"session",null);Link(router,"runner",null);PrefabUtility.SaveAsPrefabAssetAndConnect(router.gameObject,pref+"RunInputRoot.prefab",InteractionMode.AutomatedAction);Link(router,"session",sessionRef);Link(router,"runner",runner);
var movement=UnityEngine.Object.FindAnyObjectByType<TouchMovementControl>();movement.gameObject.SetActive(false);var controls=(RectTransform)movement.transform.parent;
var moveCaption=controls.Find("MovementCaption");if(moveCaption!=null)moveCaption.gameObject.SetActive(false);
controls.name="RightUmbrellaControls";controls.anchorMin=controls.anchorMax=new Vector2(1,0);controls.pivot=new Vector2(1,0);controls.anchoredPosition=new Vector2(-12,16);controls.sizeDelta=new Vector2(250,130);
var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();var br=bar.Area;br.anchorMin=br.anchorMax=new Vector2(1,0);br.anchoredPosition=new Vector2(-124,58);
var caption=(RectTransform)controls.Find("UmbrellaCaption");caption.anchorMin=caption.anchorMax=new Vector2(1,0);caption.anchoredPosition=new Vector2(-124,116);
var backdrop=(RectTransform)controls.Find("UmbrellaCaptionBackground");if(backdrop!=null){backdrop.anchorMin=caption.anchorMin;backdrop.anchorMax=caption.anchorMax;backdrop.pivot=caption.pivot;backdrop.anchoredPosition=caption.anchoredPosition;}
Link(bar,"router",null);Link(bar,"umbrella",null);Link(movement,"router",null);
var canvas=controls.GetComponentInParent<Canvas>().gameObject;PrefabUtility.UnpackPrefabInstance(canvas,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);canvas.name="RunControlsCanvas";PrefabUtility.SaveAsPrefabAssetAndConnect(canvas,pref+"UI/RunControls.prefab",InteractionMode.AutomatedAction);
// Restore external scene references after storing the reusable source prefab.
Link(bar,"router",router);Link(bar,"umbrella",UnityEngine.Object.FindAnyObjectByType<StayDry.Umbrella.UmbrellaController>());
var swipeCanvas=new GameObject("SwipeInputCanvas",typeof(RectTransform),typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler),typeof(UnityEngine.UI.GraphicRaycaster));var sc=swipeCanvas.GetComponent<Canvas>();sc.renderMode=RenderMode.ScreenSpaceOverlay;sc.sortingOrder=0;var scaler=swipeCanvas.GetComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(540,960);scaler.matchWidthOrHeight=.5f;
var area=new GameObject("SwipeArea",typeof(RectTransform),typeof(UnityEngine.UI.Image));var rect=(RectTransform)area.transform;rect.SetParent(swipeCanvas.transform,false);rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;var image=area.GetComponent<UnityEngine.UI.Image>();image.color=Color.clear;image.raycastTarget=true;var swipe=area.AddComponent<TouchSwipeControl>();PrefabUtility.SaveAsPrefabAssetAndConnect(swipeCanvas,pref+"UI/SwipeInput.prefab",InteractionMode.AutomatedAction);Link(swipe,"router",router);
var healthTests=UnityEngine.Object.FindObjectsByType<StayDry.Health.HealthPreviewControls>(FindObjectsSortMode.None);foreach(var debug in healthTests)debug.gameObject.SetActive(false);
EditorSceneManager.MarkSceneDirty(runner.gameObject.scene);EditorSceneManager.SaveScene(runner.gameObject.scene);AssetDatabase.SaveAssets();
return new{scene=runner.gameObject.scene.path,swipeOnly=true,controllerActive=movement.gameObject.activeSelf,umbrella="lower right",speedRamp=true,waveSpeed=8,healthDebugButtonsVisible=false};
