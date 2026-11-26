using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Input;
if(Application.isPlaying)throw new Exception("Stopped Editor required");
const string path="Assets/StayDry/Prefabs/UI/RunControls.prefab";var root=PrefabUtility.LoadPrefabContents(path);
try
{
    var bar=root.GetComponentInChildren<TouchUmbrellaControl>(true);var label=(UnityEngine.UI.Text)new SerializedObject(bar).FindProperty("caption").objectReferenceValue;var rect=label.rectTransform;var bg=(RectTransform)rect.parent.Find("UmbrellaCaptionBackground");if(bg==null)throw new Exception("Missing caption backdrop");bg.anchorMin=rect.anchorMin;bg.anchorMax=rect.anchorMax;bg.pivot=rect.pivot;bg.anchoredPosition=rect.anchoredPosition;bg.sizeDelta=rect.sizeDelta+new Vector2(8,8);bg.GetComponent<UnityEngine.UI.Image>().raycastTarget=false;PrefabUtility.SaveAsPrefabAsset(root,path);
}
finally{PrefabUtility.UnloadPrefabContents(root);}
var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();return new{captionBackdropFollowsLowerRight=true};
