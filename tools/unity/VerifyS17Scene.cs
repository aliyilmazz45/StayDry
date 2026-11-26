using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Shop;
using StayDry.Persistence;
using StayDry.Equipment;
using StayDry.Presentation;
using StayDry.Run;
using StayDry.Umbrella;
if(EditorApplication.isPlaying)throw new Exception("Stop Play first");
var p=UnityEngine.Object.FindAnyObjectByType<PlayerProfileController>();var ps=new SerializedObject(p);ps.FindProperty("directoryOverride").stringValue="";ps.ApplyModifiedPropertiesWithoutUndo();SessionState.SetBool("S17.QAZero",false);
var shop=UnityEngine.Object.FindAnyObjectByType<RunShopController>();var view=UnityEngine.Object.FindAnyObjectByType<RunShopView>();var boost=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var prep=UnityEngine.Object.FindAnyObjectByType<BoostPreparationView>();var appearance=UnityEngine.Object.FindAnyObjectByType<UmbrellaAppearanceView>();
void Check(bool ok,string note){if(!ok)throw new Exception(note);}UnityEngine.Object Ref(UnityEngine.Object o,string f)=>new SerializedObject(o).FindProperty(f).objectReferenceValue;
foreach(var field in new[]{"session","boosts","profile"})Check(Ref(shop,field)!=null,"Shop link "+field);
Check(Ref(shop,"profile")==p&&Ref(boost,"shop")==shop&&Ref(prep,"shop")==shop&&Ref(view,"controller")==shop,"Cross owner links");
foreach(var field in new[]{"panel","purchasePanel","safeArea","card","purchaseCard","balance","status","purchaseBody","purchaseStatus","stockTab","appearanceTab","confirmButton"})Check(Ref(view,field)!=null,"View link "+field);
var vs=new SerializedObject(view);foreach(var field in new[]{"rows","labels"}){var array=vs.FindProperty(field);Check(array.arraySize==5,"Five rows");for(int i=0;i<5;i++)Check(array.GetArrayElementAtIndex(i).objectReferenceValue!=null,"Row reference");}
var um=UnityEngine.Object.FindAnyObjectByType<UmbrellaController>();Check(Ref(appearance,"profile")==p&&Ref(appearance,"openSlot")==um.GetComponent<VisualSlot>(),"Appearance open slot");
var entry=UnityEngine.Object.FindAnyObjectByType<RunEntryController>();var closed=(GameObject)Ref(entry,"closedUmbrella");Check(Ref(appearance,"closedSlot")==closed.GetComponent<VisualSlot>(),"Appearance closed slot");foreach(var field in new[]{"defaultOpen","defaultClosed","mintOpen","mintClosed"})Check(Ref(appearance,field)!=null,"Appearance source "+field);
var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/UI/BoostPreparation.prefab");var sourcePrep=source.GetComponent<BoostPreparationView>();var sourceCard=(RectTransform)Ref(sourcePrep,"card");var button=sourceCard.Find("OpenShop").GetComponent<UnityEngine.UI.Button>();Check(button.onClick.GetPersistentEventCount()==1&&button.onClick.GetPersistentMethodName(0)=="OpenShop"&&button.onClick.GetPersistentTarget(0)==sourcePrep,"Saved shop button");
int missing=0;foreach(var root in p.gameObject.scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true))missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
foreach(var path in new[]{"Assets/StayDry/Prefabs/RunShopRoot.prefab","Assets/StayDry/Prefabs/UI/Shop.prefab","Assets/StayDry/Prefabs/UmbrellaAppearanceRoot.prefab"}){var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);Check(asset!=null,"Missing source "+path);foreach(var t in asset.GetComponentsInChildren<Transform>(true))missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);}
Check(missing==0,"Missing scripts");Check(UnityEngine.Object.FindObjectsByType<RunShopController>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length==1,"One shop");Check(UnityEngine.Object.FindObjectsByType<UmbrellaAppearanceView>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length==1,"One appearance view");Check(view.GetComponent<Canvas>().sortingOrder==70,"Shop order");
EditorSceneManager.MarkSceneDirty(p.gameObject.scene);EditorSceneManager.SaveScene(p.gameObject.scene);AssetDatabase.SaveAssets();
return new{shopOwners=1,appearanceOwners=1,shopLinks=true,viewLinks=true,sourceButton=true,appearanceSlots=true,appearanceSources=true,sourcePrefabs=3,qaOverride=false,missingScripts=missing,shopOrder=70,products=ShopCatalog.Products.Count,appearanceLabel=ShopCatalog.Find("look_mint").Title,sideRainPerSecond=StayDry.Health.WeatherTimeline.ExposedLossPerSecond,playing=Application.isPlaying,dirty=p.gameObject.scene.isDirty,scene=p.gameObject.scene.path};
