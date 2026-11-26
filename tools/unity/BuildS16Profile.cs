using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Persistence;
using StayDry.Run;
using StayDry.Equipment;
using StayDry.Economy;
if(EditorApplication.isPlaying)throw new System.Exception("Stop Play first");
void Link(UnityEngine.Object target,string field,UnityEngine.Object value){var so=new SerializedObject(target);so.FindProperty(field).objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var boosts=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var coins=UnityEngine.Object.FindAnyObjectByType<RunCoinController>();var view=UnityEngine.Object.FindAnyObjectByType<BoostPreparationView>(FindObjectsInactive.Include);
var owner=new GameObject("PlayerProfileRoot");var profile=owner.AddComponent<PlayerProfileController>();
PrefabUtility.SaveAsPrefabAssetAndConnect(owner,"Assets/StayDry/Prefabs/PlayerProfileRoot.prefab",InteractionMode.AutomatedAction);
Link(profile,"session",session);Link(profile,"boosts",boosts);Link(profile,"coins",coins);
Link(boosts,"profile",profile);Link(view,"profile",profile);
var subtitle=view.GetComponentsInChildren<UnityEngine.UI.Text>(true);UnityEngine.UI.Text balance=null;foreach(var label in subtitle)if(label.name=="Subtitle")balance=label;if(balance==null)throw new System.Exception("Subtitle missing");balance.text="Birikim: 0 altın · 3 elmas";Link(view,"balance",balance);
// Persist source-owned balance link; cross-root links stay explicit scene overrides.
PrefabUtility.ApplyPropertyOverride(new SerializedObject(view).FindProperty("balance"),"Assets/StayDry/Prefabs/UI/BoostPreparation.prefab",InteractionMode.AutomatedAction);
EditorSceneManager.MarkSceneDirty(owner.scene);EditorSceneManager.SaveScene(owner.scene);AssetDatabase.SaveAssets();
return new{profile=owner.name,savePath=System.IO.Path.Combine(Application.persistentDataPath,"StayDry","profile.json"),scene=owner.scene.path,defaultGold=0,defaultGems=3};
