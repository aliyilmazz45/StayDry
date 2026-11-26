using System.Collections;
using System.Reflection;
using NUnit.Framework;
using StayDry.Input;
using StayDry.Run;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using StayDry.Runner;

namespace StayDry.Tests
{
    public sealed class TouchControlsTests
    {
        private GameObject root;
        private RunSessionController session;
        private RunInputRouter router;
        private TouchMovementControl movement;
        private TouchUmbrellaControl umbrella;
        private EventSystem events;
        private static void Wire(object target,string field,object value)=>target.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(target,value);
        private void Setup()
        {
            root=new GameObject("S04TestRoot");
            var services=new GameObject("Services");services.transform.SetParent(root.transform);session=services.AddComponent<RunSessionController>();
            var input=new GameObject("Input");input.transform.SetParent(root.transform);input.SetActive(false);router=input.AddComponent<RunInputRouter>();Wire(router,"session",session);input.SetActive(true);
            var eventGO=new GameObject("Events");eventGO.transform.SetParent(root.transform);events=eventGO.AddComponent<EventSystem>();
            var canvasGO=new GameObject("Canvas",typeof(RectTransform),typeof(Canvas));canvasGO.transform.SetParent(root.transform);canvasGO.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var a=new GameObject("Movement",typeof(RectTransform));a.transform.SetParent(canvasGO.transform,false);var ar=a.GetComponent<RectTransform>();ar.sizeDelta=new Vector2(156,156);ar.anchoredPosition=new Vector2(-100,-100);
            var at=new GameObject("Thumb",typeof(RectTransform));at.transform.SetParent(a.transform,false);at.GetComponent<RectTransform>().sizeDelta=new Vector2(48,48);
            movement=a.AddComponent<TouchMovementControl>();Wire(movement,"router",router);Wire(movement,"area",ar);Wire(movement,"thumb",at.GetComponent<RectTransform>());
            var b=new GameObject("Umbrella",typeof(RectTransform));b.transform.SetParent(canvasGO.transform,false);var br=b.GetComponent<RectTransform>();br.sizeDelta=new Vector2(208,82);br.anchoredPosition=new Vector2(-100,100);
            var bt=new GameObject("Thumb",typeof(RectTransform));bt.transform.SetParent(b.transform,false);bt.GetComponent<RectTransform>().sizeDelta=new Vector2(42,42);
            umbrella=b.AddComponent<TouchUmbrellaControl>();Wire(umbrella,"router",router);Wire(umbrella,"area",br);Wire(umbrella,"thumb",bt.GetComponent<RectTransform>());
            Canvas.ForceUpdateCanvases();session.BeginRun();session.CompleteEntry();router.SetKeyboardInput(Vector2.zero,0);
        }
        private PointerEventData Pointer(int id,RectTransform area,Vector2 local)
        {
            return new PointerEventData(events){pointerId=id,button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,area.TransformPoint(local))};
        }
        [TearDown] public void Cleanup(){if(root!=null)Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator SwipeMovesOneLaneWhileOtherFingerKeepsUmbrellaAndStaleDragCannotResume()
        {
            Setup();var go=new GameObject("SwipeRunner");go.transform.SetParent(root.transform);var runner=go.AddComponent<RunnerController>();runner.SetSession(session);Wire(router,"runner",runner);Wire(router,"swipeMode",true);
            var swipeGo=new GameObject("Swipe");swipeGo.transform.SetParent(root.transform);swipeGo.SetActive(false);var swipe=swipeGo.AddComponent<TouchSwipeControl>();Wire(swipe,"router",router);swipeGo.SetActive(true);
            var bar=Pointer(2,umbrella.Area,new Vector2(83,0));umbrella.OnPointerDown(bar);
            var finger=new PointerEventData(events){pointerId=1,button=PointerEventData.InputButton.Left,position=new Vector2(200,300)};swipe.OnPointerDown(finger);finger.position=new Vector2(100,300);swipe.OnDrag(finger);
            typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{.3});Assert.That(runner.Motion.CurrentLane,Is.Zero);Assert.That(router.State.UmbrellaSide,Is.EqualTo(1));
            finger.position=new Vector2(300,300);swipe.OnDrag(finger);typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{.3});Assert.That(runner.Motion.CurrentLane,Is.Zero);
            session.Pause();session.Resume();swipe.OnDrag(finger);Assert.That(router.State.HasPointer(InputChannel.Movement),Is.False);Assert.That(router.State.HasPointer(InputChannel.Umbrella),Is.False);yield return null;
        }
        [UnityTest] public IEnumerator InputResetCancelsPendingSwipeBeforeFirstMovementStep()
        {
            Setup();var go=new GameObject("SwipeRunner");go.transform.SetParent(root.transform);var runner=go.AddComponent<RunnerController>();runner.SetSession(session);Wire(router,"runner",runner);Wire(router,"swipeMode",true);
            Assert.That(router.RequestLaneStep(-1),Is.True);router.ResetInputs();typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{.3});Assert.That(runner.Motion.CurrentLane,Is.EqualTo(1));yield return null;
        }
        [UnityTest] public IEnumerator DisablingSwipeSurfaceCancelsOnlyMovementQueueAndPreservesUmbrellaFinger()
        {
            Setup();var go=new GameObject("SwipeRunner");go.transform.SetParent(root.transform);var runner=go.AddComponent<RunnerController>();runner.SetSession(session);Wire(router,"runner",runner);Wire(router,"swipeMode",true);
            var swipeGo=new GameObject("Swipe");swipeGo.transform.SetParent(root.transform);swipeGo.SetActive(false);var swipe=swipeGo.AddComponent<TouchSwipeControl>();Wire(swipe,"router",router);swipeGo.SetActive(true);
            var bar=Pointer(2,umbrella.Area,new Vector2(83,0));umbrella.OnPointerDown(bar);
            var finger=new PointerEventData(events){pointerId=1,button=PointerEventData.InputButton.Left,position=new Vector2(200,300)};swipe.OnPointerDown(finger);finger.position=new Vector2(100,300);swipe.OnDrag(finger);swipe.enabled=false;
            typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{.3});Assert.That(runner.Motion.CurrentLane,Is.EqualTo(1));Assert.That(router.State.Owns(InputChannel.Umbrella,2),Is.True);Assert.That(router.State.UmbrellaSide,Is.EqualTo(1));yield return null;
        }

        [UnityTest] public IEnumerator EventSystemSeparatesFingersAndKeyboardCannotEraseTouch()
        {
            Setup();yield return null;
            var a=Pointer(41,movement.Area,new Vector2(-54,0));var b=Pointer(42,umbrella.Area,new Vector2(83,0));
            ExecuteEvents.Execute(movement.gameObject,a,ExecuteEvents.pointerDownHandler);ExecuteEvents.Execute(umbrella.gameObject,b,ExecuteEvents.pointerDownHandler);
            router.SetKeyboardInput(Vector2.zero,0);yield return null;
            Assert.That(router.State.MoveX,Is.EqualTo(-1).Within(.001));Assert.That(router.State.UmbrellaSide,Is.EqualTo(1));
            ExecuteEvents.Execute(umbrella.gameObject,a,ExecuteEvents.pointerDownHandler);Assert.That(router.State.Owns(InputChannel.Umbrella,42),Is.True);
            a.position=new Vector2(-1000,-1000);ExecuteEvents.Execute(movement.gameObject,a,ExecuteEvents.pointerUpHandler);
            Assert.That(router.State.MoveX,Is.Zero);Assert.That(router.State.UmbrellaSide,Is.EqualTo(1));
            ExecuteEvents.Execute(umbrella.gameObject,b,ExecuteEvents.pointerUpHandler);Assert.That(router.State.UmbrellaAxis,Is.Zero);
        }
        [UnityTest] public IEnumerator PauseAndRestartRequireFreshPointerDownAndKeyboardNeutral()
        {
            Setup();var a=Pointer(9,movement.Area,new Vector2(54,0));movement.OnPointerDown(a);router.SetKeyboardInput(Vector2.right,1);
            session.Pause();yield return null;Assert.That(router.State.MoveX,Is.Zero);Assert.That(router.State.UmbrellaAxis,Is.Zero);
            session.Resume();movement.OnDrag(a);router.SetKeyboardInput(Vector2.right,1);Assert.That(router.State.MoveX,Is.Zero);
            router.SetKeyboardInput(Vector2.zero,0);movement.OnPointerDown(a);Assert.That(router.State.MoveX,Is.EqualTo(1).Within(.001));
            session.RestartRun();session.CompleteEntry();movement.OnDrag(a);yield return null;Assert.That(router.State.MoveX,Is.Zero);
        }
        [UnityTest] public IEnumerator CancelDisableAndFocusLossClearHeldInput()
        {
            Setup();var a=Pointer(9,movement.Area,new Vector2(54,0));var b=Pointer(10,umbrella.Area,new Vector2(-83,0));
            movement.OnPointerDown(a);umbrella.OnPointerDown(b);movement.OnCancel(new BaseEventData(events));
            Assert.That(router.State.MoveX,Is.Zero);Assert.That(router.State.UmbrellaSide,Is.EqualTo(-1));
            umbrella.enabled=false;yield return null;Assert.That(router.State.UmbrellaAxis,Is.Zero);
            movement.OnPointerDown(a);router.gameObject.SendMessage("OnApplicationFocus",false);
            movement.OnDrag(a);Assert.That(router.State.MoveX,Is.Zero);
            router.enabled=false;yield return null;Assert.That(router.State.Active,Is.False);
            router.enabled=true;movement.OnDrag(a);Assert.That(router.State.MoveX,Is.Zero);
        }
        [UnityTest] public IEnumerator RightMouseEventsCannotStealOrReleaseLeftMouseCapture()
        {
            Setup();
            var a=Pointer(9,movement.Area,new Vector2(54,0));movement.OnPointerDown(a);
            var otherA=Pointer(9,movement.Area,new Vector2(-54,0));otherA.button=PointerEventData.InputButton.Right;
            movement.OnDrag(otherA);movement.OnPointerUp(otherA);
            var b=Pointer(10,umbrella.Area,new Vector2(83,0));umbrella.OnPointerDown(b);
            var otherB=Pointer(10,umbrella.Area,new Vector2(-83,0));otherB.button=PointerEventData.InputButton.Right;
            umbrella.OnDrag(otherB);umbrella.OnPointerUp(otherB);
            Assert.That(router.State.Owns(InputChannel.Movement,9),Is.True);
            Assert.That(router.State.MoveX,Is.EqualTo(1).Within(.001));
            Assert.That(router.State.Owns(InputChannel.Umbrella,10),Is.True);
            Assert.That(router.State.UmbrellaSide,Is.EqualTo(1));
            yield return null;
        }
    }
}
