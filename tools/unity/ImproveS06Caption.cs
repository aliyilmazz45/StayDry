using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Input;
if(Application.isPlaying)throw new Exception("Stop Play before prefab change");
const string path="Assets/StayDry/Prefabs/UI/LeftControls.prefab";
var root=PrefabUtility.LoadPrefabContents(path);
try
{
    var bar=root.GetComponentInChildren<TouchUmbrellaControl>(true);
    var text=(UnityEngine.UI.Text)new SerializedObject(bar).FindProperty("caption").objectReferenceValue;var r=text.rectTransform;
    var old=r.parent.Find("UmbrellaCaptionBackground");
    var go=old==null?new GameObject("UmbrellaCaptionBackground",typeof(RectTransform),typeof(UnityEngine.UI.Image)):old.gameObject;
    go.transform.SetParent(r.parent,false);go.transform.SetSiblingIndex(r.GetSiblingIndex());
    var rect=go.GetComponent<RectTransform>();rect.anchorMin=r.anchorMin;rect.anchorMax=r.anchorMax;rect.pivot=r.pivot;rect.anchoredPosition=r.anchoredPosition;rect.sizeDelta=r.sizeDelta+new Vector2(8,8);
    var image=go.GetComponent<UnityEngine.UI.Image>();image.color=new Color(.025f,.055f,.08f,.94f);image.raycastTarget=false;text.color=Color.white;
    PrefabUtility.SaveAsPrefabAsset(root,path);
}
finally {PrefabUtility.UnloadPrefabContents(root);}
var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
return new{captionBackdrop=true,raycastTarget=false,prefab=path};
