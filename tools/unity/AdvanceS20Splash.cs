using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using StayDry.Run;
using StayDry.Splash;
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var w=UnityEngine.Object.FindAnyObjectByType<SplashWorldController>();s.Resume();typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(s,new object[]{.2});foreach(var v in UnityEngine.Object.FindObjectsByType<SplashWaveView>(FindObjectsSortMode.None))typeof(SplashWaveView).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(v,null);s.Pause();return new{active=s.Session.ActiveSeconds,physicalWaves=w.Waves.Count,visuals=w.ActiveVisualCount,sheets=UnityEngine.Object.FindObjectsByType<SplashWaveView>(FindObjectsSortMode.None).Sum(v=>v.SheetCount)};
