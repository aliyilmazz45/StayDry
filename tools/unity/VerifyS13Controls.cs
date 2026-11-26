using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using StayDry.Input;
using StayDry.Run;
using StayDry.Runner;
if(!Application.isPlaying)throw new Exception("Play required");
Canvas.ForceUpdateCanvases();var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var router=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var swipe=UnityEngine.Object.FindAnyObjectByType<TouchSwipeControl>();var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();var ev=EventSystem.current;
session.RestartRun();session.CompleteEntry();Canvas.ForceUpdateCanvases();
void Check(bool v,string m){if(!v)throw new Exception(m);}
var corners=new Vector3[4];bar.Area.GetWorldCorners(corners);var box=new Rect(corners[0].x,corners[0].y,corners[2].x-corners[0].x,corners[2].y-corners[0].y);var safe=Screen.safeArea;
Check(box.xMin>=safe.center.x-1&&box.yMax<safe.yMin+safe.height*.35,"Bar not lower right");Check(box.xMin>=safe.xMin&&box.xMax<=safe.xMax&&box.yMin>=safe.yMin&&box.yMax<=safe.yMax,"Bar outside safe area");
Check(!UnityEngine.Object.FindObjectsByType<TouchMovementControl>(FindObjectsInactive.Include,FindObjectsSortMode.None).Any(x=>x.gameObject.activeInHierarchy),"Joystick active");
var label=(UnityEngine.UI.Text)new UnityEditor.SerializedObject(bar).FindProperty("caption").objectReferenceValue;var backdrop=(RectTransform)label.transform.parent.Find("UmbrellaCaptionBackground");Check(backdrop!=null&&backdrop.anchorMin==label.rectTransform.anchorMin&&backdrop.anchoredPosition==label.rectTransform.anchoredPosition&&!backdrop.GetComponent<UnityEngine.UI.Image>().raycastTarget,"Caption backdrop misaligned");
string Hit(Vector2 pos){var hits=new List<RaycastResult>();ev.RaycastAll(new PointerEventData(ev){position=pos},hits);return hits.Count==0?"NONE":hits[0].gameObject.name;}
Check(Hit(box.center)==bar.gameObject.name,"Bar not highest raycast target");var start=new Vector2(safe.xMin+safe.width*.25f,safe.yMin+safe.height*.5f);Check(Hit(start)==swipe.gameObject.name,"Swipe area obstructed");
var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);session.RestartRun();session.CompleteEntry();router.SetKeyboardInput(Vector2.zero,0);
var finger=new PointerEventData(ev){pointerId=811,button=PointerEventData.InputButton.Left,position=start};var umbrella=new PointerEventData(ev){pointerId=812,button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,bar.Area.TransformPoint(new Vector2(70,0)))};
try
{
    ExecuteEvents.Execute(bar.gameObject,umbrella,ExecuteEvents.pointerDownHandler);ExecuteEvents.Execute(swipe.gameObject,finger,ExecuteEvents.pointerDownHandler);finger.position=start+Vector2.right*100;ExecuteEvents.Execute(swipe.gameObject,finger,ExecuteEvents.dragHandler);tick.Invoke(session,new object[]{.3});
    Check(runner.Motion.CurrentLane==2&&router.State.UmbrellaSide==1,"Two finger channels failed");finger.position=start-Vector2.right*100;ExecuteEvents.Execute(swipe.gameObject,finger,ExecuteEvents.dragHandler);tick.Invoke(session,new object[]{.3});Check(runner.Motion.CurrentLane==2,"Held gesture repeated");
    session.Pause();session.Resume();ExecuteEvents.Execute(swipe.gameObject,finger,ExecuteEvents.dragHandler);tick.Invoke(session,new object[]{.3});Check(runner.Motion.CurrentLane==2&&!router.State.HasPointer(InputChannel.Movement)&&!router.State.HasPointer(InputChannel.Umbrella),"Stale pointer resumed");
    runner.SetMoveInput(Vector2.down);tick.Invoke(session,new object[]{.3});Check(runner.Motion.Offset==0,"Backward command still active");session.Pause();
    return new{width=Screen.width,height=Screen.height,barBounds=new[]{box.x,box.y,box.width,box.height},bottomRight=true,insideSafeArea=true,captionBackdropAligned=true,joystickActive=false,swipeRaycast=Hit(start),barRaycast=Hit(box.center),twoFingers=true,oneStepPerGesture=true,staleDragRejected=true,longitudinalInput=false,sceneSwipeMode=router.SwipeMode};
}
finally{session.Pause();}
