using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Input;
using StayDry.Run;
using StayDry.Umbrella;
using StayDry.Presentation;
if(Application.isPlaying)throw new InvalidOperationException("Stop Play before editing prefab/scene bindings");
void Link(UnityEngine.Object target,string field,UnityEngine.Object value){var so=new SerializedObject(target);var property=so.FindProperty(field);if(property==null)throw new Exception("Missing field "+field);property.objectReferenceValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
const string path="Assets/StayDry/Prefabs/Umbrella.prefab";
var contents=PrefabUtility.LoadPrefabContents(path);
try
{
    var aim=contents.GetComponent<UmbrellaAimView>();if(aim==null)throw new Exception("Existing umbrella view missing");
    var controller=contents.GetComponent<UmbrellaController>();if(controller==null)controller=contents.AddComponent<UmbrellaController>();
    Link(aim,"umbrella",controller);PrefabUtility.SaveAsPrefabAsset(contents,path);
}
finally {PrefabUtility.UnloadPrefabContents(contents);}
const string controlsPath="Assets/StayDry/Prefabs/UI/LeftControls.prefab";
var controls=PrefabUtility.LoadPrefabContents(controlsPath);
try
{
    var control=controls.GetComponentInChildren<TouchUmbrellaControl>(true);if(control==null)throw new Exception("Source bar missing");
    var text=new SerializedObject(control).FindProperty("caption").objectReferenceValue as UnityEngine.UI.Text;
    if(text!=null)text.text="ŞEMSİYE · HAZIR";
    PrefabUtility.SaveAsPrefabAsset(controls,controlsPath);
}
finally {PrefabUtility.UnloadPrefabContents(controls);}
var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var input=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var view=UnityEngine.Object.FindAnyObjectByType<UmbrellaAimView>();var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();
if(session==null||input==null||view==null||bar==null)throw new Exception("Existing RunLoop bindings missing");
var mechanic=view.GetComponent<UmbrellaController>();if(mechanic==null)throw new Exception("Source prefab controller did not propagate");
Link(mechanic,"session",session);Link(mechanic,"input",input);Link(view,"umbrella",mechanic);Link(bar,"umbrella",mechanic);
var caption=new SerializedObject(bar).FindProperty("caption").objectReferenceValue as UnityEngine.UI.Text;
if(caption!=null){caption.text="ŞEMSİYE · HAZIR";EditorUtility.SetDirty(caption);}
EditorSceneManager.MarkSceneDirty(session.gameObject.scene);EditorSceneManager.SaveScene(session.gameObject.scene);AssetDatabase.SaveAssets();
return new{mechanicCount=UnityEngine.Object.FindObjectsByType<UmbrellaController>(FindObjectsSortMode.None).Length,sourcePrefab=path,viewBound=true,barBound=true,maximumHold=UmbrellaState.MaximumHoldSeconds,sourceUnchanged="VisualRoot/TiltPivot/model/collider/anchors preserved"};
