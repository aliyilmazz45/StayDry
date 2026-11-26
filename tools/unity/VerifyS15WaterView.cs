using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Splash;
using StayDry.Presentation;
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var r=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var water=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();var rig=UnityEngine.Object.FindAnyObjectByType<RunnerCamera>();var cam=rig.GetComponent<Camera>();var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);var render=typeof(SplashWaveView).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic);
int targetSide=SessionState.GetInt("S15.WaterSide",-1);s.RestartRun();s.CompleteEntry();
try{for(int i=0;i<500;i++){tick.Invoke(s,new object[]{.05});rig.Snap();foreach(var v in UnityEngine.Object.FindObjectsByType<SplashWaveView>(FindObjectsSortMode.None))render.Invoke(v,null);if(water.Waves.Count==0)continue;var wave=water.Waves.FirstOrDefault(w=>w.SourceSide==targetSide);if(wave==null)continue;if(s.Session.ActiveSeconds<wave.EmittedAt+.12)continue;
 var sourcePoint=new Vector3((float)(wave.SourceSide*SplashRules.WalkHalfWidth),.42f,(float)(wave.CenterZ-r.OriginDistance));var so=new SerializedObject(rig);var currentOffset=so.FindProperty("offset").vector3Value;float currentLook=so.FindProperty("lookAhead").floatValue,currentFov=cam.fieldOfView;var now=cam.WorldToViewportPoint(sourcePoint);var actor=cam.WorldToViewportPoint(new Vector3(wave.SourceSide*4.25f,1,(float)(wave.CenterZ-r.OriginDistance)));
 so.FindProperty("offset").vector3Value=new Vector3(0,4,-7);so.FindProperty("lookAhead").floatValue=4;so.ApplyModifiedPropertiesWithoutUndo();cam.fieldOfView=52;rig.Snap();var old=cam.WorldToViewportPoint(sourcePoint);so.FindProperty("offset").vector3Value=currentOffset;so.FindProperty("lookAhead").floatValue=currentLook;so.ApplyModifiedPropertiesWithoutUndo();cam.fieldOfView=currentFov;rig.Snap();
 if(now.x<.15||now.x>.85||now.y<.08||now.y>.85||actor.x<.05||actor.x>.95)throw new Exception("Water/vehicle not readable in viewport");s.Pause();return new{waveAt=wave.EmittedAt,active=s.Session.ActiveSeconds,oldCurb=new[]{old.x,old.y},newCurb=new[]{now.x,now.y},vehicle=new[]{actor.x,actor.y},fov=currentFov,visualHeight=.8,damageUnchanged=true,waveSpeed=water.WaveSpeed};
}throw new Exception("No native water event");}finally{s.Pause();}
