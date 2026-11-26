using UnityEngine;
using UnityEngine.EventSystems;
namespace StayDry.Input
{
    public sealed class TouchSwipeControl : MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler,IInitializePotentialDragHandler,ICancelHandler
    {
        [SerializeField] private RunInputRouter router;
        private SwipeGestureState gesture;
        private void OnEnable(){gesture=new SwipeGestureState(Mathf.Clamp(Mathf.Min(Screen.width,Screen.height)*.08f,24,64));if(router!=null)router.InputsReset+=ResetGesture;}
        private void ResetGesture()=>gesture?.Reset();
        private void OnDisable(){if(router!=null){router.InputsReset-=ResetGesture;router.CancelSwipeInput();}ResetGesture();}
        public void OnInitializePotentialDrag(PointerEventData data)=>data.useDragThreshold=false;
        public void OnPointerDown(PointerEventData data)
        {
            if(data.button!=PointerEventData.InputButton.Left||router==null||!router.State.Capture(InputChannel.Movement,data.pointerId))return;
            gesture.Begin(data.pointerId,data.position.x,data.position.y);
        }
        public void OnDrag(PointerEventData data)
        {
            if(data.button!=PointerEventData.InputButton.Left||router==null||!router.State.Owns(InputChannel.Movement,data.pointerId))return;
            if(gesture.Move(data.pointerId,data.position.x,data.position.y,out int direction))router.RequestLaneStep(direction,data.pointerId);
        }
        public void OnPointerUp(PointerEventData data)
        {
            if(data.button!=PointerEventData.InputButton.Left||router==null)return;OnDrag(data);gesture.End(data.pointerId);router.State.Release(InputChannel.Movement,data.pointerId);
        }
        public void OnCancel(BaseEventData data){if(router!=null)router.CancelSwipeInput();ResetGesture();}
    }
}
