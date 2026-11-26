using UnityEditor;
using UnityEngine;
using StayDry.Persistence;
if(EditorApplication.isPlaying)throw new System.Exception("Stop first");const string dir="C:/Users/LENOVO/Desktop/Stay Dry/docs/evidence/S19/native-profile";var repo=new ProfileFileRepository(dir);if(!System.IO.File.Exists(repo.MainPath))repo.Save(new PlayerProfile{stocks=new[]{20,20,20,20,20}});var p=UnityEngine.Object.FindAnyObjectByType<PlayerProfileController>();var so=new SerializedObject(p);so.FindProperty("directoryOverride").stringValue=dir;so.ApplyModifiedPropertiesWithoutUndo();StayDry.EditorTools.PortraitPreview.Apply();return new{dir,gems=repo.Load().gems};
