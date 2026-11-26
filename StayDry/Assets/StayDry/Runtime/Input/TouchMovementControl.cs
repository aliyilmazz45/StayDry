using UnityEngine;
using UnityEngine.EventSystems;

namespace StayDry.Input
{
    public sealed class TouchMovementControl : MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler,IInitializePotentialDragHandler,ICancelHandler
    {
        [SerializeField] private RunInputRouter router;
        [SerializeField] private RectTransform area;
        [SerializeField] private RectTransform thumb;
        public RectTransform Area=>area;
        public void OnInitializePotentialDrag(PointerEventData data)=>data.useDragThreshold=false;
        public void OnPointerDown(PointerEventData data)
        {
            if(data.button!=PointerEventData.InputButton.Left||router==null)return;
            if(router.State.Capture(InputChannel.Movement,data.pointerId))OnDrag(data);
        }
        public void OnDrag(PointerEventData data)
        {
            if(data.button!=PointerEventData.InputButton.Left||router==null||!router.State.Owns(InputChannel.Movement,data.pointerId))return;
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(area,data.position,data.pressEventCamera,out var local))
            {
                var center=area.rect.center;var range=Travel();
                router.State.MovePointer(data.pointerId,(local.x-center.x)/range.x,(local.y-center.y)/range.y);
            }
        }
        public void OnPointerUp(PointerEventData data){if(data.button==PointerEventData.InputButton.Left&&router!=null)router.State.Release(InputChannel.Movement,data.pointerId);}
        public void OnCancel(BaseEventData data){if(router!=null)router.State.Cancel(InputChannel.Movement);}
        private Vector2 Travel()=>new Vector2(Mathf.Max(1,(area.rect.width-thumb.rect.width)*.5f),Mathf.Max(1,(area.rect.height-thumb.rect.height)*.5f));
        private void LateUpdate()
        {
            if(router==null||thumb==null||area==null)return;
            var range=Travel();var point=new Vector2((float)router.State.MoveX*range.x,(float)router.State.MoveY*range.y);
            if(thumb.anchoredPosition!=point)thumb.anchoredPosition=point;
        }
        private void OnDisable(){if(router!=null)router.State.Cancel(InputChannel.Movement);if(thumb!=null)thumb.anchoredPosition=Vector2.zero;}
    }
}
