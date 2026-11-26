using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using StayDry.Health;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Presentation;

const string root="Assets/StayDry";
var scene=SceneManager.GetActiveScene();
if(EditorApplication.isPlaying||scene.isDirty||scene.path!=root+"/Scenes/RunLoop.unity")throw new InvalidOperationException("Saved RunLoop outside Play Mode required.");
if(UnityEngine.Object.FindAnyObjectByType<RunHealthController>()!=null)throw new InvalidOperationException("S05 health already exists; edit current bindings.");
void Link(UnityEngine.Object obj,string field,UnityEngine.Object value){var so=new SerializedObject(obj);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
GameObject Rect(string name,Transform parent,Vector2 min,Vector2 max,Vector2 lo,Vector2 hi)
{
 var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);var r=go.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=lo;r.offsetMax=hi;return go;
}
UnityEngine.UI.Image Image(GameObject go,Color color,bool hit=false){var i=go.AddComponent<UnityEngine.UI.Image>();i.color=color;i.raycastTarget=hit;return i;}
var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
UnityEngine.UI.Text Text(GameObject go,int size,TextAnchor align=TextAnchor.MiddleLeft)
{
 var t=go.AddComponent<UnityEngine.UI.Text>();t.font=font;t.fontSize=size;t.color=Color.white;t.alignment=align;t.raycastTarget=false;return t;
}
UnityEngine.UI.Text Button(string name,string label,Transform parent,Vector2 min,Vector2 max,Vector2 lo,Vector2 hi,UnityEngine.Events.UnityAction action)
{
 var go=Rect(name,parent,min,max,lo,hi);Image(go,new Color(.11f,.36f,.42f),true);var button=go.AddComponent<UnityEngine.UI.Button>();UnityEventTools.AddPersistentListener(button.onClick,action);
 var text=Text(Rect("Label",go.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero),17,TextAnchor.MiddleCenter);text.text=label;return text;
}
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var commands=UnityEngine.Object.FindAnyObjectByType<RunnerKeyboardInput>();
var healthGO=new GameObject("RunHealthRoot");var health=healthGO.AddComponent<RunHealthController>();var wetness=healthGO.AddComponent<CharacterWetnessView>();Link(wetness,"health",health);
PrefabUtility.SaveAsPrefabAssetAndConnect(healthGO,root+"/Prefabs/RunHealthRoot.prefab",InteractionMode.AutomatedAction);Link(health,"session",session);Link(wetness,"visual",runner.Visual);
var canvasGO=new GameObject("HealthHudCanvas",typeof(RectTransform),typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler),typeof(UnityEngine.UI.GraphicRaycaster));
var canvas=canvasGO.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=10;
var scaler=canvasGO.GetComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(540,960);scaler.matchWidthOrHeight=.5f;
var hud=canvasGO.AddComponent<HealthHudView>();
var safe=Rect("SafeArea",canvasGO.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero).GetComponent<RectTransform>();
var card=Rect("HealthCard",safe,Vector2.up,Vector2.one,new Vector2(14,-162),new Vector2(-14,-18));Image(card,new Color(.035f,.075f,.11f,.9f));
var healthText=Text(Rect("HealthValue",card.transform,new Vector2(0,1),new Vector2(.65f,1),new Vector2(16,-38),new Vector2(0,-8)),23);healthText.text="CAN 100 / 100";
var distance=Text(Rect("Distance",card.transform,new Vector2(.65f,1),Vector2.one,new Vector2(0,-38),new Vector2(-16,-8)),22,TextAnchor.MiddleRight);
var bar=Rect("HealthTrack",card.transform,Vector2.up,Vector2.one,new Vector2(16,-60),new Vector2(-16,-46));Image(bar,new Color(.15f,.2f,.25f));
var fill=Rect("HealthFill",bar.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);var fillImage=Image(fill,new Color(.15f,.78f,.77f));
var wet=Text(Rect("Wetness",card.transform,new Vector2(0,1),new Vector2(.5f,1),new Vector2(16,-87),new Vector2(0,-65)),17);wet.text="%0 ISLAK";
var state=Text(Rect("State",card.transform,new Vector2(.5f,1),Vector2.one,new Vector2(0,-87),new Vector2(-16,-65)),16,TextAnchor.MiddleRight);
var pauseLabel=Button("Pause","Duraklat",card.transform,Vector2.zero,new Vector2(.5f,0),new Vector2(16,10),new Vector2(-6,40),hud.TogglePause);
Button("Restart","Yeniden koş",card.transform,new Vector2(.5f,0),Vector2.right,new Vector2(6,10),new Vector2(-16,40),hud.RestartRun);
// A nested higher-order Canvas keeps the loss modal above the independent left controls Canvas.
var overlay=Rect("LossOverlay",canvasGO.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);Image(overlay,new Color(.02f,.045f,.07f,.86f),true);
var modalCanvas=overlay.AddComponent<Canvas>();modalCanvas.overrideSorting=true;modalCanvas.sortingOrder=40;overlay.AddComponent<UnityEngine.UI.GraphicRaycaster>();
var modal=Rect("LossCard",overlay.transform,new Vector2(.08f,.5f),new Vector2(.92f,.5f),new Vector2(0,-144),new Vector2(0,144));Image(modal,new Color(.075f,.13f,.18f,.98f));
var title=Text(Rect("Title",modal.transform,Vector2.up,Vector2.one,new Vector2(16,-62),new Vector2(-16,-18)),27,TextAnchor.MiddleCenter);
var body=Text(Rect("Body",modal.transform,Vector2.up,Vector2.one,new Vector2(20,-142),new Vector2(-20,-72)),21,TextAnchor.MiddleCenter);
Button("LossRestart","Yeniden koş",modal.transform,Vector2.up,Vector2.one,new Vector2(24,-210),new Vector2(-24,-168),hud.RestartRun);
var resultsLabel=Button("ShowResults","Sonucu göster",modal.transform,Vector2.up,Vector2.one,new Vector2(24,-264),new Vector2(-24,-222),hud.ShowResults);
Link(hud,"safeArea",safe);Link(hud,"fill",fill.GetComponent<RectTransform>());Link(hud,"fillImage",fillImage);Link(hud,"healthText",healthText);Link(hud,"wetnessText",wet);Link(hud,"distanceText",distance);Link(hud,"stateText",state);Link(hud,"pauseText",pauseLabel);Link(hud,"lossOverlay",overlay);Link(hud,"lossTitle",title);Link(hud,"lossBody",body);Link(hud,"resultsButton",resultsLabel.transform.parent.gameObject);overlay.SetActive(false);
var debug=Rect("HealthTestPanel",safe,Vector2.right,Vector2.right,new Vector2(-188,24),new Vector2(-18,122));Image(debug,new Color(.035f,.075f,.11f,.85f));
var note=Text(Rect("Note",debug.transform,Vector2.up,Vector2.one,new Vector2(8,-26),new Vector2(-8,-4)),12,TextAnchor.MiddleCenter);note.text="GELİŞTİRME TESTİ · H / K";
var preview=debug.AddComponent<HealthPreviewControls>();Link(preview,"panel",debug);
Button("Damage25","TEST: −25 CAN",debug.transform,Vector2.up,Vector2.one,new Vector2(8,-58),new Vector2(-8,-30),preview.Damage25);
Button("Soak","TEST: TAM ISLAT",debug.transform,Vector2.up,Vector2.one,new Vector2(8,-92),new Vector2(-8,-64),preview.Soak);
Directory.CreateDirectory(root+"/Prefabs/UI");PrefabUtility.SaveAsPrefabAssetAndConnect(canvasGO,root+"/Prefabs/UI/HealthHud.prefab",InteractionMode.AutomatedAction);
Link(hud,"health",health);Link(hud,"session",session);Link(hud,"runner",runner);Link(hud,"commands",commands);Link(preview,"health",health);
var previous=scene.GetRootGameObjects().Single(g=>g.name=="S03PreviewCanvas");previous.SetActive(false);
AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
return new{healthPrefab=root+"/Prefabs/RunHealthRoot.prefab",hudPrefab=root+"/Prefabs/UI/HealthHud.prefab",baseCapacity=100,singleWetnessSource=true,developmentDamageOnly=true,oldHudPreserved=true};
