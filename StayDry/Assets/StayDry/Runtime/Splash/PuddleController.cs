using UnityEngine;
namespace StayDry.Splash
{
    public sealed class PuddleController : MonoBehaviour
    {
        [SerializeField] private string puddleId="puddle";
        [SerializeField] private int sourceSide=-1;
        [SerializeField] private int roadLane=-1;
        [SerializeField] private double centerZ=24;
        [SerializeField] private double halfLength=1.5;
        [SerializeField] private bool waterActive=true;
        [SerializeField] private SplashWorldController world;
        [SerializeField] private StayDry.Presentation.VisualSlot visual;
        private Puddle definition;
        public SplashWorldController World=>world;
        public Puddle Definition=>definition??(definition=new Puddle(puddleId,sourceSide,centerZ,halfLength,roadLane));
        public bool WaterActive {get=>waterActive;set{waterActive=value;Definition.Active=value;}}
        public void ResetForRun(){Definition.Reset();Definition.Active=waterActive;}
        public void Configure(string id,int side,double z,SplashWorldController owner,int lane=-1)
        {
            if(world!=null&&world.IsRegistered(this))throw new System.InvalidOperationException("Unregister a puddle before reusing its logical identity.");
            var next=new Puddle(id,side,z,halfLength,lane);puddleId=id;sourceSide=side;roadLane=lane;centerZ=z;world=owner;definition=next;waterActive=true;
        }
        private void LateUpdate()
        {
            if(world!=null){var p=transform.position;p.z=(float)(Definition.CenterZ-world.OriginDistance);transform.position=p;}
            if(visual!=null&&visual.Root!=null&&visual.Root.gameObject.activeSelf!=waterActive)visual.Root.gameObject.SetActive(waterActive);
        }
    }
}
