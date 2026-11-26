using UnityEditor;
using UnityEngine;
using StayDry.Persistence;
if(EditorApplication.isPlaying)throw new System.Exception("Stop first");string dir="C:/Users/LENOVO/Desktop/Stay Dry/docs/evidence/S18/"+SessionState.GetString("S18.QADir","native-profile");var repo=new ProfileFileRepository(dir);if(!System.IO.File.Exists(repo.MainPath))repo.Save(new PlayerProfile());var p=UnityEngine.Object.FindAnyObjectByType<PlayerProfileController>();var so=new SerializedObject(p);so.FindProperty("directoryOverride").stringValue=dir;so.ApplyModifiedPropertiesWithoutUndo();StayDry.EditorTools.PortraitPreview.Apply();return new{dir,gems=repo.Load().gems};
