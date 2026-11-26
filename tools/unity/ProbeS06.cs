using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using StayDry.Input;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Umbrella;
using StayDry.Presentation;
if(!Application.isPlaying)throw new Exception("Play required");
var controller=UnityEngine.Object.FindAnyObjectByType<UmbrellaController>();var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();var input=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var aim=UnityEngine.Object.FindAnyObjectByType<UmbrellaAimView>();
string action=SessionState.GetString("S06.Action","Read");
PointerEventData Point(float offset)=>new PointerEventData(EventSystem.current){pointerId=602,button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,bar.Area.TransformPoint(bar.Area.rect.center+new Vector2(offset,0)))};
if(action=="Restart"){session.RestartRun();session.CompleteEntry();}
if(action=="Left")ExecuteEvents.Execute(bar.gameObject,Point(-83),ExecuteEvents.pointerDownHandler);
if(action=="Right")ExecuteEvents.Execute(bar.gameObject,Point(83),ExecuteEvents.dragHandler);
if(action=="Center")ExecuteEvents.Execute(bar.gameObject,Point(0),ExecuteEvents.dragHandler);
if(action=="Release")ExecuteEvents.Execute(bar.gameObject,Point(400),ExecuteEvents.pointerUpHandler);
if(action=="Pause")session.Pause();
if(action=="Resume")session.Resume();
if(action=="Swap")
{
    var slot=aim.GetComponentInChildren<VisualSlot>();var pivot=aim.TiltPivot;var id=session.Session.RunId;var current=controller.State;
    var prefab=new SerializedObject(slot).FindProperty("visualPrefab").objectReferenceValue as GameObject;slot.Replace(prefab);
    if(aim.TiltPivot!=pivot||session.Session.RunId!=id||controller.State!=current)throw new Exception("Swap changed mechanic anchors/state");
}
var u=controller.State;var caption=(UnityEngine.UI.Text)new SerializedObject(bar).FindProperty("caption").objectReferenceValue;
return new{action,phase=u.Phase.ToString(),side=u.EffectiveSide,inputSide=input.State.UmbrellaSide,visualAxis=controller.VisualAxis,used=u.UsedSeconds,remainingHold=u.RemainingHoldSeconds,cooldown=u.CooldownRemaining,neutralRequired=u.RequiresNeutral,rainBlocked=u.BlocksRain,splashLeft=u.SplashMultiplier(-1),splashRight=u.SplashMultiplier(1),angle=aim.TiltPivot.localEulerAngles.z,caption=caption.text,activeSeconds=session.Session.ActiveSeconds,run=session.Session.RunId.ToString(),controllerRunMatches=controller.RunId==session.Session.RunId,sessionPhase=session.Session.State.ToString(),pointerOwned=input.State.Owns(InputChannel.Umbrella,602)};
