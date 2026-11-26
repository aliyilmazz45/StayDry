using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using StayDry.Run;

const string root="Assets/StayDry";
const string scenePath=root+"/Scenes/RunLoop.unity";
const string prefabPath=root+"/Prefabs/SessionRoot.prefab";
var previous=SceneManager.GetActiveScene();
if(EditorApplication.isPlaying || previous.isDirty)throw new InvalidOperationException("Saved scene and stopped Play Mode required.");
if(File.Exists(scenePath)||File.Exists(prefabPath))throw new InvalidOperationException("S02 assets already exist; edit existing assets instead of overwriting.");
Directory.CreateDirectory(root+"/Scenes");Directory.CreateDirectory(root+"/Prefabs");
var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
var sessionGO=new GameObject("SessionRoot");var session=sessionGO.AddComponent<RunSessionController>();
PrefabUtility.SaveAsPrefabAssetAndConnect(sessionGO,prefabPath,InteractionMode.AutomatedAction);
var cameraGO=new GameObject("MainCamera");cameraGO.tag="MainCamera";var camera=cameraGO.AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.055f,.085f,.12f);cameraGO.AddComponent<AudioListener>();
var canvasGO=new GameObject("S02CheckCanvas",typeof(RectTransform),typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler),typeof(UnityEngine.UI.GraphicRaycaster));
var canvas=canvasGO.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
var scaler=canvasGO.GetComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1080,1920);scaler.matchWidthOrHeight=1;
var card=new GameObject("SessionCheckPanel",typeof(RectTransform),typeof(UnityEngine.UI.Image));card.transform.SetParent(canvasGO.transform,false);
var rect=card.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.sizeDelta=new Vector2(840,1180);
card.GetComponent<UnityEngine.UI.Image>().color=new Color(.10f,.16f,.21f,.98f);
var layout=card.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();layout.padding=new RectOffset(40,40,40,40);layout.spacing=24;layout.childControlHeight=true;layout.childControlWidth=true;layout.childForceExpandHeight=false;
var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
UnityEngine.UI.Text Text(string name,string value,int size,float height,Color colour)
{
 var go=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Text),typeof(UnityEngine.UI.LayoutElement));go.transform.SetParent(card.transform,false);
 var text=go.GetComponent<UnityEngine.UI.Text>();text.font=font;text.fontSize=size;text.text=value;text.color=colour;text.alignment=TextAnchor.MiddleLeft;text.raycastTarget=false;
 go.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight=height;return text;
}
Text("Title","KURU KAL",52,70,Color.white);
Text("Subtitle","Koşu akışı kontrolü · S02",32,52,new Color(.35f,.86f,.84f));
var status=Text("Status","Hazırlanıyor…",36,300,Color.white);
var gridGO=new GameObject("Commands",typeof(RectTransform),typeof(UnityEngine.UI.GridLayoutGroup),typeof(UnityEngine.UI.LayoutElement));gridGO.transform.SetParent(card.transform,false);
var grid=gridGO.GetComponent<UnityEngine.UI.GridLayoutGroup>();grid.constraint=UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount;grid.constraintCount=3;grid.cellSize=new Vector2(242,94);grid.spacing=new Vector2(14,16);gridGO.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight=314;
void Button(string name,string label,UnityAction action)
{
 var go=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image),typeof(UnityEngine.UI.Button));go.transform.SetParent(gridGO.transform,false);go.GetComponent<UnityEngine.UI.Image>().color=new Color(.15f,.36f,.42f);
 var button=go.GetComponent<UnityEngine.UI.Button>();UnityEventTools.AddPersistentListener(button.onClick,action);
 var labelGO=new GameObject("Label",typeof(RectTransform),typeof(UnityEngine.UI.Text));labelGO.transform.SetParent(go.transform,false);var r=labelGO.GetComponent<RectTransform>();r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
 var t=labelGO.GetComponent<UnityEngine.UI.Text>();t.font=font;t.fontSize=27;t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;t.text=label;t.raycastTarget=false;
}
Button("Begin","Yeni koşu",session.BeginRun);Button("Entry","Girişi bitir",session.CompleteEntry);Button("Pause","Duraklat",session.Pause);
Button("Resume","Devam et",session.Resume);Button("Lose","Kaybı sına",session.Lose);Button("Fan","Fanı sına",session.BeginFan);
Button("FanEnd","Fanı bitir",session.CompleteFan);Button("Results","Sonuç",session.ShowResults);Button("Restart","Yeniden başlat",session.RestartRun);
Text("Note","Bu bir geliştirme kontrol ekranıdır. Hareket, trafik, can ve para işlemleri sonraki adımlarda bağlanacak.",26,150,new Color(.73f,.8f,.86f));
var panel=card.AddComponent<RunSessionCheckPanel>();var so=new SerializedObject(panel);so.FindProperty("controller").objectReferenceValue=session;so.FindProperty("statusText").objectReferenceValue=status;so.ApplyModifiedPropertiesWithoutUndo();
var events=new GameObject("EventSystem",typeof(UnityEngine.EventSystems.EventSystem),typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));events.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>().AssignDefaultActions();
if(!EditorSceneManager.SaveScene(scene,scenePath))throw new InvalidOperationException("Scene save failed.");
SceneManager.SetActiveScene(previous);EditorSceneManager.CloseScene(scene,true);AssetDatabase.SaveAssets();
return new {scenePath,prefabPath,buttons=9,sessionControllers=1,modelDependencies=0};
