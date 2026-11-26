using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using StayDry.Equipment;
using StayDry.Run;
using StayDry.Runner;
if(Application.isPlaying)throw new Exception("Stopped RunLoop required");
if(UnityEngine.Object.FindAnyObjectByType<RunBoostController>()!=null)throw new Exception("S14 already built");
void Link(UnityEngine.Object o,string f,UnityEngine.Object v){var so=new SerializedObject(o);so.FindProperty(f).objectReferenceValue=v;so.ApplyModifiedPropertiesWithoutUndo();}
GameObject Rect(string name,Transform parent,float x,float y,float w,float h){var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);var r=(RectTransform)go.transform;r.anchorMin=r.anchorMax=Vector2.up;r.pivot=Vector2.up;r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);return go;}
UnityEngine.UI.Text Text(GameObject go,string value,int size){var t=go.AddComponent<UnityEngine.UI.Text>();t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=value;t.fontSize=size;t.color=Color.white;t.alignment=TextAnchor.MiddleLeft;t.raycastTarget=false;return t;}
UnityEngine.UI.Button Button(GameObject go,string title,UnityEngine.Events.UnityAction action){var image=go.AddComponent<UnityEngine.UI.Image>();image.color=new Color(.1f,.35f,.4f);var b=go.AddComponent<UnityEngine.UI.Button>();UnityEventTools.AddPersistentListener(b.onClick,action);var rt=(RectTransform)go.transform;var label=Text(Rect("Label",go.transform,12,0,rt.sizeDelta.x-24,rt.sizeDelta.y),title,22);label.alignment=TextAnchor.MiddleCenter;return b;}
const string pref="Assets/StayDry/Prefabs/";
var owner=new GameObject("RunBoostRoot");var boosts=owner.AddComponent<RunBoostController>();PrefabUtility.SaveAsPrefabAssetAndConnect(owner,pref+"RunBoostRoot.prefab",InteractionMode.AutomatedAction);Link(boosts,"session",UnityEngine.Object.FindAnyObjectByType<RunSessionController>());
var canvasGo=new GameObject("BoostPreparationCanvas",typeof(RectTransform),typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler),typeof(UnityEngine.UI.GraphicRaycaster),typeof(BoostPreparationView));var canvas=canvasGo.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=60;var scaler=canvasGo.GetComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(540,960);scaler.matchWidthOrHeight=.5f;var view=canvasGo.GetComponent<BoostPreparationView>();
var overlay=new GameObject("PreparationOverlay",typeof(RectTransform),typeof(UnityEngine.UI.Image));overlay.transform.SetParent(canvasGo.transform,false);var or=(RectTransform)overlay.transform;or.anchorMin=Vector2.zero;or.anchorMax=Vector2.one;or.offsetMin=or.offsetMax=Vector2.zero;overlay.GetComponent<UnityEngine.UI.Image>().color=new Color(.02f,.045f,.07f,.96f);
var safe=new GameObject("SafeArea",typeof(RectTransform));safe.transform.SetParent(overlay.transform,false);var sr=(RectTransform)safe.transform;sr.anchorMin=Vector2.zero;sr.anchorMax=Vector2.one;sr.offsetMin=sr.offsetMax=Vector2.zero;
var card=Rect("PreparationCard",safe.transform,0,0,500,720);var cr=(RectTransform)card.transform;cr.anchorMin=cr.anchorMax=new Vector2(.5f,.5f);cr.pivot=new Vector2(.5f,.5f);cr.anchoredPosition=Vector2.zero;var bg=card.AddComponent<UnityEngine.UI.Image>();bg.color=new Color(.055f,.11f,.15f);
Text(Rect("Title",card.transform,20,18,350,40),"KOŞUYA HAZIRLAN",28);Text(Rect("Subtitle",card.transform,20,64,460,26),"Her türden bir seçim · Tek koşuluk etki",18);
var summary=Text(Rect("Summary",card.transform,20,102,460,68),"Başlangıç canı: 100",22);summary.color=new Color(.55f,.95f,.94f);
var buttons=new UnityEngine.UI.Button[5];var labels=new UnityEngine.UI.Text[5];UnityEngine.Events.UnityAction[] callbacks={view.SelectRaincoat,view.SelectBoots,view.SelectHat,view.SelectProtection,view.SelectCooldown};
for(int i=0;i<5;i++){buttons[i]=Button(Rect("Boost"+i,card.transform,20,180+i*70,460,64),"",callbacks[i]);labels[i]=buttons[i].GetComponentInChildren<UnityEngine.UI.Text>();labels[i].alignment=TextAnchor.MiddleLeft;labels[i].fontSize=21;}
var status=Text(Rect("Status",card.transform,20,536,460,42),"Boostsuz koşu ücretsizdir.\nSeçim yapmak stok tüketmez.",18);
Button(Rect("ClearSelection",card.transform,20,586,460,40),"Seçimi temizle",view.ClearSelection);
var start=Button(Rect("StartRun",card.transform,20,636,460,60),"Koşuya başla",view.StartSelected);
var cancel=Button(Rect("Cancel",card.transform,390,20,90,34),"Vazgeç",view.CancelPreparation);cancel.GetComponentInChildren<UnityEngine.UI.Text>().fontSize=18;
Link(view,"panel",overlay);Link(view,"safeArea",safe.GetComponent<RectTransform>());Link(view,"card",cr);Link(view,"summary",summary);Link(view,"status",status);Link(view,"startButton",start);Link(view,"cancelButton",cancel);
var soView=new SerializedObject(view);var bp=soView.FindProperty("boostButtons");bp.arraySize=5;var lp=soView.FindProperty("boostLabels");lp.arraySize=5;for(int i=0;i<5;i++){bp.GetArrayElementAtIndex(i).objectReferenceValue=buttons[i];lp.GetArrayElementAtIndex(i).objectReferenceValue=labels[i];}soView.ApplyModifiedPropertiesWithoutUndo();
PrefabUtility.SaveAsPrefabAssetAndConnect(canvasGo,pref+"UI/BoostPreparation.prefab",InteractionMode.AutomatedAction);Link(view,"controller",boosts);
var keyboard=UnityEngine.Object.FindAnyObjectByType<RunnerKeyboardInput>();Link(keyboard,"boosts",boosts);var kb=new SerializedObject(keyboard);kb.FindProperty("startOnPlay").boolValue=false;kb.ApplyModifiedPropertiesWithoutUndo();
EditorSceneManager.MarkSceneDirty(owner.scene);EditorSceneManager.SaveScene(owner.scene);AssetDatabase.SaveAssets();
return new{scene=owner.scene.path,stockPerType=3,boostTypes=5,autoStart=false,source=pref+"UI/BoostPreparation.prefab",sorting=60,appearanceUnchanged=true};
