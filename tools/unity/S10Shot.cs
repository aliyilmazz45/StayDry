using System;
using System.Reflection;
using UnityEngine;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Presentation;
using StayDry.Traffic;
using StayDry.Health;
if(!Application.isPlaying)throw new Exception("Play required");
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var r=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var source=UnityEngine.Object.FindAnyObjectByType<EncounterDirectorController>();var warning=UnityEngine.Object.FindAnyObjectByType<EncounterWarningView>();var camera=UnityEngine.Object.FindAnyObjectByType<RunnerCamera>();var health=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();
var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);s.RestartRun();s.CompleteEntry();
int steps=0;while((source.LastPlan==null||TrafficRules.Kind(source.LastPlan.Pattern)!=StayDry.Splash.VehicleKind.Car)&&steps++<4000){r.SetMoveInput(Vector2.zero);tick.Invoke(s,new object[]{.05});}
if(steps>=4000)throw new Exception("No generated car");for(int i=0;i<20;i++){r.SetMoveInput(Vector2.zero);tick.Invoke(s,new object[]{.05});}
s.Pause();camera.Snap();typeof(EncounterWarningView).GetMethod("Refresh",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(warning,null);
return new{source.LastPlan.Index,pattern=source.LastPlan.Pattern.ToString(),s.Session.ActiveSeconds,source.LastPlan.WaveAt,health=health.State.Current,warning=warning.CanPresent,seed=source.Director.Seed};
