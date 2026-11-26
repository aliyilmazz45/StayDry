using UnityEditor;
using UnityEngine;
using StayDry.Persistence;
if(EditorApplication.isPlaying)throw new System.Exception("Stop first");
var p=UnityEngine.Object.FindAnyObjectByType<PlayerProfileController>();var so=new SerializedObject(p);so.FindProperty("directoryOverride").stringValue="C:/Users/LENOVO/Desktop/Stay Dry/docs/evidence/S16/native-profile";so.ApplyModifiedPropertiesWithoutUndo();return new{qa=p.DirectoryPath};
