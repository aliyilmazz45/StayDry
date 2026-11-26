using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Presentation;
using StayDry.Traffic;
void SetWarning(EncounterWarningView warning){if(warning==null)return;var panel=new SerializedObject(warning).FindProperty("panel").objectReferenceValue as CanvasGroup;var rect=(RectTransform)panel.transform;rect.anchorMin=new Vector2(.52f,1);rect.anchorMax=new Vector2(.98f,1);rect.offsetMin=new Vector2(0,-246);rect.offsetMax=new Vector2(0,-174);}
var rig=UnityEngine.Object.FindAnyObjectByType<RunnerCamera>();var so=new SerializedObject(rig);so.FindProperty("offset").vector3Value=new Vector3(0,5.5f,-10.5f);so.FindProperty("lookAhead").floatValue=2.5f;so.ApplyModifiedPropertiesWithoutUndo();rig.GetComponent<Camera>().fieldOfView=74;rig.Snap();SetWarning(UnityEngine.Object.FindAnyObjectByType<EncounterWarningView>());
if(!Application.isPlaying){var path="Assets/StayDry/Prefabs/UI/HealthHud.prefab";var prefab=PrefabUtility.LoadPrefabContents(path);try{SetWarning(prefab.GetComponentInChildren<EncounterWarningView>(true));PrefabUtility.SaveAsPrefabAsset(prefab,path);}finally{PrefabUtility.UnloadPrefabContents(prefab);}EditorSceneManager.MarkSceneDirty(rig.gameObject.scene);EditorSceneManager.SaveScene(rig.gameObject.scene);AssetDatabase.SaveAssets();}
return new{fov=74,offset=new[]{0,5.5,-10.5},lookAhead=2.5,warning="upper right below health; separate from coin counter",playing=Application.isPlaying};
