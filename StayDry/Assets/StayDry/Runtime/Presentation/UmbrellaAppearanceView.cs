using UnityEngine;
using StayDry.Persistence;
namespace StayDry.Presentation
{
    /// <summary>Applies owned presentation to stable slots; never changes umbrella mechanics or anchors.</summary>
    [DisallowMultipleComponent]
    public sealed class UmbrellaAppearanceView:MonoBehaviour
    {
        [SerializeField] private PlayerProfileController profile;
        [SerializeField] private VisualSlot openSlot,closedSlot;
        [SerializeField] private GameObject defaultOpen,defaultClosed,mintOpen,mintClosed;
        private bool applying;
        private string applied;
        private GameObject openVisual,closedVisual;
        private void OnEnable(){if(profile!=null)profile.Changed+=Apply;if(openSlot!=null)openSlot.Changed+=SlotChanged;if(closedSlot!=null)closedSlot.Changed+=SlotChanged;applied=null;Apply();}
        private void Start()=>Apply();
        private void OnDisable(){if(profile!=null)profile.Changed-=Apply;if(openSlot!=null)openSlot.Changed-=SlotChanged;if(closedSlot!=null)closedSlot.Changed-=SlotChanged;}
        private void SlotChanged(){if(!applying){applied=null;Apply();}}
        private void Apply()
        {
            if(applying||profile==null||profile.Store==null||openSlot==null||closedSlot==null||openSlot.Root==null||closedSlot.Root==null||defaultOpen==null||defaultClosed==null||mintOpen==null||mintClosed==null)return;
            string id=profile.Store.Current.appearance=="mint_umbrella"?"mint_umbrella":"default";
            if(applied==id&&openSlot.CurrentVisual==openVisual&&closedSlot.CurrentVisual==closedVisual)return;
            applying=true;try{openSlot.Replace(id=="default"?defaultOpen:mintOpen);closedSlot.Replace(id=="default"?defaultClosed:mintClosed);applied=id;openVisual=openSlot.CurrentVisual;closedVisual=closedSlot.CurrentVisual;}finally{applying=false;}
        }
    }
}
