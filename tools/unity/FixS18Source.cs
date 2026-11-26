using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
const string path="Assets/StayDry/Prefabs/TrafficRoot.prefab";var root=PrefabUtility.LoadPrefabContents(path);try{var so=new SerializedObject(root.GetComponent<StayDry.Traffic.TrafficController>());so.FindProperty("edgeAligned").boolValue=true;so.ApplyModifiedPropertiesWithoutUndo();PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}
const string ui="Assets/StayDry/Prefabs/UI/Continue.prefab";var go=PrefabUtility.LoadPrefabContents(ui);try{var so=new SerializedObject(go.GetComponent<StayDry.Run.RunContinueView>());((GameObject)so.FindProperty("choice").objectReferenceValue).SetActive(false);((GameObject)so.FindProperty("fanPanel").objectReferenceValue).SetActive(false);((UnityEngine.UI.Text)so.FindProperty("protectionText").objectReferenceValue).gameObject.SetActive(false);PrefabUtility.SaveAsPrefabAsset(go,ui);}finally{PrefabUtility.UnloadPrefabContents(go);}
AssetDatabase.SaveAssets();EditorSceneManager.SaveOpenScenes();return new{sourceEdge=AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<StayDry.Traffic.TrafficController>().EdgeAligned};
