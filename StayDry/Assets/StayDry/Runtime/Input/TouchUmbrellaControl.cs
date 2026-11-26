using UnityEngine;
using UnityEngine.EventSystems;
using StayDry.Umbrella;

namespace StayDry.Input
{
    public sealed class TouchUmbrellaControl : MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler,IInitializePotentialDragHandler,ICancelHandler
    {
        [SerializeField] private RunInputRouter router;
        [SerializeField] private RectTransform area;
        [SerializeField] private RectTransform thumb;
        [SerializeField] private UnityEngine.UI.Text caption;
        [SerializeField] private UmbrellaController umbrella;
        public RectTransform Area=>area;
        public void OnInitializePotentialDrag(PointerEventData data)=>data.useDragThreshold=false;
        public void OnPointerDown(PointerEventData data)
        {
            if(data.button!=PointerEventData.InputButton.Left||router==null)return;
            if(router.State.Capture(InputChannel.Umbrella,data.pointerId))OnDrag(data);
        }
        public void OnDrag(PointerEventData data)
        {
            if(data.button!=PointerEventData.InputButton.Left||router==null||!router.State.Owns(InputChannel.Umbrella,data.pointerId))return;
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(area,data.position,data.pressEventCamera,out var local))
                router.State.AimPointer(data.pointerId,(local.x-area.rect.center.x)/Mathf.Max(1,(area.rect.width-thumb.rect.width)*.5f));
        }
        public void OnPointerUp(PointerEventData data){if(data.button==PointerEventData.InputButton.Left&&router!=null)router.State.Release(InputChannel.Umbrella,data.pointerId);}
        public void OnCancel(BaseEventData data){if(router!=null)router.State.Cancel(InputChannel.Umbrella);}
        private void LateUpdate()
        {
            if(router==null||thumb==null||area==null)return;
            float range=Mathf.Max(1,(area.rect.width-thumb.rect.width)*.5f);
            var point=new Vector2((float)router.State.UmbrellaAxis*range,0);if(thumb.anchoredPosition!=point)thumb.anchoredPosition=point;
            if(caption!=null)
            {
                var state=umbrella==null?null:umbrella.State;
                string text=state==null?"ŞEMSİYE · BAĞLANTI YOK":state.Phase==UmbrellaPhase.Cooldown?$"BEKLE · {state.CooldownRemaining:0.0} sn":
                    state.EffectiveSide!=0?$"{(state.EffectiveSide<0?"SOL":"SAĞ")} · {state.RemainingHoldSeconds:0.0} sn":
                    state.RequiresNeutral?"MERKEZE GETİR":"ŞEMSİYE · HAZIR";
                if(caption.text!=text)caption.text=text;
            }
        }
        private void OnDisable(){if(router!=null)router.State.Cancel(InputChannel.Umbrella);if(thumb!=null)thumb.anchoredPosition=Vector2.zero;}
    }
}
