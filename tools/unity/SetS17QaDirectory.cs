using UnityEngine;
using UnityEditor;
using StayDry.Persistence;
if(EditorApplication.isPlaying)throw new System.Exception("Stop first");
var profile=UnityEngine.Object.FindAnyObjectByType<PlayerProfileController>();bool zero=SessionState.GetBool("S17.QAZero",false);string dir="C:/Users/LENOVO/Desktop/Stay Dry/docs/evidence/S17/"+(zero?"native-zero-profile":"native-profile");var repo=new ProfileFileRepository(dir);if(!System.IO.File.Exists(repo.MainPath))repo.Save(zero?new PlayerProfile{gold=0,stocks=new[]{0,0,0,0,0}}:new PlayerProfile{gold=200});
var so=new SerializedObject(profile);so.FindProperty("directoryOverride").stringValue=dir;so.ApplyModifiedPropertiesWithoutUndo();return new{qa=dir,gold=repo.Load().gold,isolated=true};
