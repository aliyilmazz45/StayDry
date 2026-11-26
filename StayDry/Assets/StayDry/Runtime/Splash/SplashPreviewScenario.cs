using System;
using UnityEngine;
using StayDry.Run;
namespace StayDry.Splash
{
    /// <summary>Development-only fixed crossing fixture, replaced by S08 traffic scheduling.</summary>
    public sealed class SplashPreviewScenario : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private SplashWorldController world;
        [SerializeField] private Transform leftCar;
        [SerializeField] private Transform rightMinibus;
        private void OnEnable(){if(session!=null)session.Stepped+=OnStep;}
        private void OnDisable(){if(session!=null)session.Stepped-=OnStep;}
        private void Start(){if(!Debug.isDebugBuild){if(leftCar!=null)leftCar.gameObject.SetActive(false);if(rightMinibus!=null)rightMinibus.gameObject.SetActive(false);enabled=false;}}
        private void OnStep(RunStep step)
        {
            if(!Debug.isDebugBuild||world==null||session.Session.State!=RunState.Running||step.ActiveDeltaSeconds<=0)return;
            Cross(step,leftCar,VehicleKind.Car,-1,4,72,10);
            Cross(step,rightMinibus,VehicleKind.Minibus,1,16,108,24);
        }
        private void Cross(RunStep step,Transform vehicle,VehicleKind kind,int side,double start,double initialZ,double end)
        {
            if(vehicle==null)return;
            double time=step.ActiveSeconds,from=Math.Max(start,time-step.ActiveDeltaSeconds),to=Math.Min(time,end);
            bool visible=time>=start&&time<=end;vehicle.gameObject.SetActive(visible);
            if(visible)vehicle.position=new Vector3(side*StayDry.World.StreetLayout.RoadCenterX,StayDry.World.StreetLayout.RoadSurfaceY,(float)(initialZ-12*(time-start)-world.OriginDistance));
            if(to<=from)return;
            world.SubmitVehicleSweep(step.RunId,"S07-preview-"+side,kind,side,initialZ-12*(from-start),initialZ-12*(to-start),from,to);
        }
    }
}
