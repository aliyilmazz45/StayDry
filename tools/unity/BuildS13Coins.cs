using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Economy;
using StayDry.Presentation;
using StayDry.Health;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Traffic;
if(Application.isPlaying)throw new Exception("Stopped RunLoop required");
if(UnityEngine.Object.FindAnyObjectByType<RunCoinController>()!=null)throw new Exception("S13 already exists");
void Link(UnityEngine.Object o,string f,UnityEngine.Object v){var so=new SerializedObject(o);so.FindProperty(f).objectReferenceValue=v;so.ApplyModifiedPropertiesWithoutUndo();}
const string pref="Assets/StayDry/Prefabs/";
var art=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDryArt_v01/Prefabs/IT01_Coin.prefab");if(art==null)throw new Exception("Coin art missing");
var pickup=new GameObject("CoinPickup",typeof(CoinPickupView));var slot=pickup.GetComponent<VisualSlot>();var vr=new GameObject("VisualRoot");vr.transform.SetParent(pickup.transform,false);Link(slot,"visualRoot",vr.transform);slot.Replace(art);
var bounds=new Bounds();bool first=true;foreach(var r in slot.CurrentVisual.GetComponentsInChildren<Renderer>()){if(first){bounds=r.bounds;first=false;}else bounds.Encapsulate(r.bounds);}if(first)throw new Exception("Coin art has no renderer");
float scale=.65f/Mathf.Max(bounds.size.x,Mathf.Max(bounds.size.y,bounds.size.z));var soSlot=new SerializedObject(slot);soSlot.FindProperty("localScale").vector3Value=Vector3.one*scale;soSlot.FindProperty("localPosition").vector3Value=-bounds.center*scale;soSlot.ApplyModifiedPropertiesWithoutUndo();slot.Replace(art);
var coinSource=PrefabUtility.SaveAsPrefabAsset(pickup,pref+"CoinPickup.prefab");UnityEngine.Object.DestroyImmediate(pickup);
var root=new GameObject("RunCoinRoot");var coins=root.AddComponent<RunCoinController>();Link(coins,"coinPrefab",coinSource);PrefabUtility.SaveAsPrefabAssetAndConnect(root,pref+"RunCoinRoot.prefab",InteractionMode.AutomatedAction);
Link(coins,"session",UnityEngine.Object.FindAnyObjectByType<RunSessionController>());Link(coins,"runner",UnityEngine.Object.FindAnyObjectByType<RunnerController>());Link(coins,"director",UnityEngine.Object.FindAnyObjectByType<EncounterDirectorController>());
const string hudPath=pref+"UI/HealthHud.prefab";var hudSource=PrefabUtility.LoadPrefabContents(hudPath);
try{
 var hud=hudSource.GetComponent<HealthHudView>();var safe=new SerializedObject(hud).FindProperty("safeArea").objectReferenceValue as RectTransform;
 var body=new SerializedObject(hud).FindProperty("lossBody").objectReferenceValue as UnityEngine.UI.Text;var bodyRect=(RectTransform)body.transform;bodyRect.offsetMin=new Vector2(bodyRect.offsetMin.x,-158);
 if(safe.Find("CoinCounter")!=null)throw new Exception("Coin HUD already exists");
 var panel=new GameObject("CoinCounter",typeof(RectTransform),typeof(UnityEngine.UI.Image));panel.transform.SetParent(safe,false);var rect=(RectTransform)panel.transform;rect.anchorMin=rect.anchorMax=Vector2.up;rect.pivot=Vector2.up;rect.anchoredPosition=new Vector2(14,-174);rect.sizeDelta=new Vector2(190,36);var image=panel.GetComponent<UnityEngine.UI.Image>();image.color=new Color(.035f,.075f,.11f,.9f);image.raycastTarget=false;
 var label=new GameObject("Value",typeof(RectTransform),typeof(UnityEngine.UI.Text));label.transform.SetParent(panel.transform,false);var lr=(RectTransform)label.transform;lr.anchorMin=Vector2.zero;lr.anchorMax=Vector2.one;lr.offsetMin=new Vector2(10,0);lr.offsetMax=new Vector2(-8,0);var text=label.GetComponent<UnityEngine.UI.Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=23;text.color=new Color(1,.83f,.22f);text.alignment=TextAnchor.MiddleLeft;text.raycastTarget=false;text.text="ALTIN 0";Link(hud,"coinText",text);
 PrefabUtility.SaveAsPrefabAsset(hudSource,hudPath);
}finally{PrefabUtility.UnloadPrefabContents(hudSource);}
var liveHud=UnityEngine.Object.FindAnyObjectByType<HealthHudView>();Link(liveHud,"coins",coins);Link(liveHud,"coinText",liveHud.transform.Find("SafeArea/CoinCounter/Value").GetComponent<UnityEngine.UI.Text>());
EditorSceneManager.MarkSceneDirty(root.scene);EditorSceneManager.SaveScene(root.scene);AssetDatabase.SaveAssets();
return new{scene=root.scene.path,coinPrefab=pref+"CoinPickup.prefab",visualScale=scale,root=pref+"RunCoinRoot.prefab",hud="ALTIN 0",physicsColliderOnArtNotUsed=true};
