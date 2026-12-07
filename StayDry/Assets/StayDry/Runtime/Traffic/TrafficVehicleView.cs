using UnityEngine;
using StayDry.Presentation;
namespace StayDry.Traffic
{
    public sealed class TrafficVehicleView : MonoBehaviour
    {
        [SerializeField] private VisualSlot visual;
        public VisualSlot Visual=>visual;
        private TrafficPass pass;
        private TrafficController owner;
        public TrafficPass Pass=>pass;
        public void Initialize(TrafficPass value,TrafficController source){pass=value;owner=source;Render();}
        public void ResetForPool(){if(visual!=null)visual.SetAnimationPlaying(false);pass=null;owner=null;}
        private void LateUpdate()=>Render();
        private void Render()
        {
            if(pass==null||owner==null)return;
            transform.position=new Vector3(pass.Side*StayDry.World.StreetLayout.LaneCenterX(pass.RoadLane),StayDry.World.StreetLayout.RoadSurfaceY,(float)(pass.PositionAt(owner.ActiveSeconds)-owner.OriginDistance));
            if(visual!=null)visual.SetAnimationPlaying(owner.IsRunning);
        }
    }
}
