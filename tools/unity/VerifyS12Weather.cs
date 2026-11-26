using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using StayDry.Run;
using StayDry.Input;
using StayDry.Health;
using StayDry.Traffic;
using StayDry.Presentation;
if(!Application.isPlaying)throw new Exception("Play required");
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var h=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var d=UnityEngine.Object.FindAnyObjectByType<EncounterDirectorController>();var input=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();
var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);
void Step(double dt)=>tick.Invoke(s,new object[]{dt});
void Near(double actual,double expected,string note){if(Math.Abs(actual-expected)>1e-5)throw new Exception(note+": "+actual+" != "+expected);}
var hud=UnityEngine.Object.FindAnyObjectByType<HealthHudView>();
string Text(string field)=>(new SerializedObject(hud).FindProperty(field).objectReferenceValue as UnityEngine.UI.Text).text;
PointerEventData finger=null;
void Down(){Canvas.ForceUpdateCanvases();finger=new PointerEventData(EventSystem.current){pointerId=912,button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,bar.Area.TransformPoint(new Vector2(80,0)))};ExecuteEvents.Execute(bar.gameObject,finger,ExecuteEvents.pointerDownHandler);}
void Up(){if(finger!=null)ExecuteEvents.Execute(bar.gameObject,finger,ExecuteEvents.pointerUpHandler);finger=null;}
void Start(){s.RestartRun();s.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);Step(.01);}
d.enabled=false;
try{
 Start();Down();Step(.5);Up();Near(h.State.Current,97,"Rain .5");Near(h.RainApplied,3,"Rain counter");string wetHud=Text("healthText");
 var view=UnityEngine.Object.FindAnyObjectByType<CharacterWetnessView>();var visual=(new SerializedObject(view).FindProperty("visual").objectReferenceValue as VisualSlot).CurrentVisual;var renderer=visual.GetComponentsInChildren<Renderer>().First(r=>r.sharedMaterial.HasProperty("_BaseColor"));var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block,0);var wetColor=block.GetColor("_BaseColor");
 Step(6);Near(h.State.Current,97,"Clean delay");Step(1);Near(h.State.Current,98,"Recovery");string dryHud=Text("healthText");
 s.Pause();double paused=s.Session.ActiveSeconds;Step(20);Near(s.Session.ActiveSeconds,paused,"Pause clock");Near(h.State.Current,98,"Pause health");s.Resume();
 h.enabled=false;Step(10);h.enabled=true;Near(h.State.Current,98,"Disable catchup");Step(6);Near(h.State.Current,98,"Reenable delay");Step(1);Near(h.State.Current,99,"Reenable recovery");
 Start();((HealthState)h.State).Reset(200);Down();Step(.5);Up();Near(h.State.Current,197,"Capacity200 raw rain");Step(6);Near(h.State.Current,197,"Capacity200 delay");Step(1);Near(h.State.Current,198,"Capacity200 raw heal");Near(h.State.Wetness01,.01,"Capacity200 normalization");
 Start();Down();Step(10);Up();Near(h.State.Current,70,"Forced exposure");Near(h.RainApplied,30,"Forced rain");Step(2);Near(h.State.Current,71,"Forced recovery");
 Start();h.ApplyDamage(99);Down();Step(2);Up();if(s.Session.State!=RunState.Lost)throw new Exception("Rain must lose");Near(h.State.Current,0,"Lethal");double lost=s.Session.ActiveSeconds;Step(30);Near(s.Session.ActiveSeconds,lost,"Lost clock");Near(h.State.Current,0,"No resurrection");s.ShowResults();Step(10);Near(h.State.Current,0,"Results");
 s.RestartRun();Step(20);Near(s.Session.ActiveSeconds,0,"Intro clock");Near(h.State.Current,100,"Intro health");s.CompleteEntry();h.ApplyDamage(20);s.Lose();s.BeginFan();if(s.Session.State!=RunState.Fan)throw new Exception("Fan state required");double fanTime=s.Session.ActiveSeconds;Step(20);Near(s.Session.ActiveSeconds,fanTime,"Fan clock");Near(h.State.Current,80,"Fan health frozen");
 Start();Near(h.State.Current,100,"Restart");Near(h.RainApplied,0,"Restart counters");
 if(h.MissingExposureSamples!=0)throw new Exception("Missing exposure");
 s.Pause();UnityEngine.Object.FindAnyObjectByType<RunnerCamera>().Snap();
 return new{capacity200SameRawRates=true,halfSecondRain=3,cleanDelay=6,oneSecondHealing=1,wetHud,dryHud,wetnessColor=new[]{wetColor.r,wetColor.g,wetColor.b,wetColor.a},forcedTenSecondFrameRain=30,pause=true,introFrozen=true,fanFrozen=true,disableNoCatchup=true,lethalNoRevival=true,newRunReset=true,missingExposure=h.MissingExposureSamples,weather=h.WeatherEnabled,method="Saved RunLoop; actual right-bar pointer handlers and shared frame kernel"};
}finally{Up();s.Pause();}
