using System;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using StayDry.Run;
using StayDry.Presentation;
using StayDry.Health;
using StayDry.Persistence;
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var h=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var flow=UnityEngine.Object.FindAnyObjectByType<RunContinueController>();var fx=UnityEngine.Object.FindAnyObjectByType<RunFeedbackController>();var so=new SerializedObject(fx);var wind=(ParticleSystem)so.FindProperty("fanWind").objectReferenceValue;var audio=(AudioSource)so.FindProperty("fanAudio").objectReferenceValue;void Check(bool ok,string msg){if(!ok)throw new Exception(msg);}void Tick(double dt)=>typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(s,new object[]{dt});s.Resume();h.ApplyDamage(h.State.Current);Check(flow.TryContinue(),"Paid fan");for(int i=0;i<25;i++)Tick(.05);Check(wind.particleCount>0&&audio.isPlaying,"Fan particles and audio");var mid=new{windParticles=wind.particleCount,fx.FanSeconds,h.State.Current,h.State.Capacity,audioPlaying=audio.isPlaying};s.Pause();float before=wind.time;Tick(1);Check(Math.Abs(wind.time-before)<.00001&&!audio.isPlaying,"Paused fan freeze");s.Resume();for(int i=0;i<26;i++)Tick(.05);Check(s.Session.State==RunState.Running&&wind.particleCount==0&&!audio.isPlaying,"Fan must clear particles and audio on exit");Check(h.State.Current==100&&h.State.Capacity==100,"Full dry");s.Pause();return new{mid,pausedWindFrozen=true,resumedToRunning=true,finalWindParticles=wind.particleCount,finalAudioPlaying=audio.isPlaying,health=h.State.Current,capacity=h.State.Capacity,wet=h.State.Wetness01};
