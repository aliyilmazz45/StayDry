using System.Collections;
using System.Reflection;
using NUnit.Framework;
using StayDry.Run;
using StayDry.Presentation;
using StayDry.World;
using StayDry.Equipment;
using UnityEngine;
using UnityEngine.TestTools;

namespace StayDry.Tests
{
    public sealed class RunnerCameraTests
    {
        private GameObject root;
        private static void Wire(object component,string field,object value)=>
            component.GetType().GetField(field,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(component,value);
        [TearDown] public void Cleanup(){if(root!=null)Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator RestartSnapsAfterActorResetRegardlessOfSubscriptionOrder()
        {
            root=new GameObject("CameraTest");var session=root.AddComponent<RunSessionController>();
            var target=new GameObject("CameraTarget").transform;target.SetParent(root.transform);target.position=Vector3.forward*20;
            var go=new GameObject("FollowCamera");go.transform.SetParent(root.transform);go.SetActive(false);
            var camera=go.AddComponent<RunnerCamera>();
            typeof(RunnerCamera).GetField("session",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(camera,session);
            typeof(RunnerCamera).GetField("target",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(camera,target);
            go.SetActive(true);yield return null;
            // Camera subscribes first; actor reset is deliberately delivered afterwards.
            session.Session.RunStarted+=id=>target.position=Vector3.zero;
            session.RestartRun();yield return null;
            Assert.That(Vector3.Distance(camera.transform.position,new Vector3(0,4,-7)),Is.LessThan(.001f));
        }

        [UnityTest] public IEnumerator PortraitArcStaysInStreetClearsPorchAndFramesBothRoads()
        {
            root=new GameObject("PortraitCameraTest");var session=root.AddComponent<RunSessionController>();session.enabled=false;
            var target=new GameObject("CameraTarget").transform;target.SetParent(root.transform);target.position=Vector3.up*1.25f;
            var focus=new GameObject("PorchRunner").transform;focus.SetParent(root.transform);
            var go=new GameObject("PortraitCamera");go.transform.SetParent(root.transform);go.SetActive(false);
            var view=go.AddComponent<Camera>();view.fieldOfView=97;view.nearClipPlane=.3f;view.aspect=9f/20f;
            var camera=go.AddComponent<RunnerCamera>();
            Wire(camera,"session",session);Wire(camera,"target",target);Wire(camera,"introFocus",focus);
            Wire(camera,"introOrbit",true);Wire(camera,"introOffset",new Vector3(1.2f,1.3f,6.8f));
            Wire(camera,"offset",new Vector3(0,4.8f,-11.4f));Wire(camera,"lookAhead",18f);Wire(camera,"referencePortraitAspect",9f/16f);
            Wire(camera,"lateralFollow",.03f);Wire(camera,"introEndOffset",new Vector3(0,8.8f,-15.5f));
            go.SetActive(true);yield return null;
            session.BeginRun();
            var lateUpdate=typeof(RunnerCamera).GetMethod("LateUpdate",BindingFlags.NonPublic|BindingFlags.Instance);
            var entry=root.AddComponent<RunEntryController>();
            typeof(RunEntryController).GetField("stageInReady",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(entry,true);
            for(int i=0;i<=180;i++)
            {
                if(i>0)session.Session.Advance(.01);
                focus.position=Vector3.back*(float)entry.ExitOffset(session.Session.StateSeconds);
                lateUpdate.Invoke(camera,null);
                var position=camera.transform.position;
                Assert.That(Mathf.Abs(position.x),Is.LessThan(StreetLayout.RoadOuterX-.3f));
                for(int sample=0;sample<=100;sample++)
                {
                    var point=Vector3.Lerp(position,focus.position+Vector3.up*1.25f,sample/100f);
                    if(Mathf.Abs(point.x)>4.2f||point.z< -14.45f||point.z> -7.05f)continue;
                    float roofHeight=Mathf.Max(6.6f,9.2f-2.6f*Mathf.Abs(point.z+10.75f)/3.7f);
                    Assert.That(point.y,Is.GreaterThan(roofHeight),$"Porch occludes the runner at {session.Session.StateSeconds:0.00}s");
                }
            }
            Vector3 handoffPosition=camera.transform.position;
            float handoffFov=view.fieldOfView;
            session.CompleteEntry();lateUpdate.Invoke(camera,null);
            Assert.That(camera.transform.position,Is.EqualTo(handoffPosition));
            Assert.That(view.fieldOfView,Is.EqualTo(handoffFov));
            for(int i=0;i<28;i++)
            {
                Wire(camera,"activeDelta",.016d);
                lateUpdate.Invoke(camera,null);
            }
            Assert.That(camera.transform.position.z,Is.EqualTo(-11.4f).Within(.001f));
            foreach(float aspect in new[]{9f/16f,9f/20f,9f/21f})
            foreach(float lane in new[]{-1.1f,0f,1.1f})
            {
                view.aspect=aspect;
                target.position=new Vector3(lane,1.25f,0);
                camera.Snap();
                var left=view.WorldToViewportPoint(new Vector3(-StreetLayout.RoadOuterX,StreetLayout.RoadSurfaceY,0));
                var right=view.WorldToViewportPoint(new Vector3(StreetLayout.RoadOuterX,StreetLayout.RoadSurfaceY,0));
                var feet=view.WorldToViewportPoint(new Vector3(lane,0,0));
                var head=view.WorldToViewportPoint(new Vector3(lane,1.75f,0));
                Assert.That(left.x,Is.GreaterThan(.005f));
                Assert.That(right.x,Is.LessThan(.995f));
                Assert.That(left.y,Is.EqualTo(right.y).Within(.001f));
                Assert.That(feet.y,Is.InRange(.30f,.41f));
                Assert.That(head.y-feet.y,Is.GreaterThan(.045f));
            }
        }
        [UnityTest] public IEnumerator HomePorchFramesRunnerBetweenWalletAndPlayButton()
        {
            root=new GameObject("HomeCameraTest");
            var session=root.AddComponent<RunSessionController>();
            session.enabled=false;
            var menus=new GameObject("Menus");
            menus.transform.SetParent(root.transform);
            menus.SetActive(false);
            var boosts=menus.AddComponent<RunBoostController>();
            Wire(boosts,"session",session);
            var flow=menus.AddComponent<RunFlowController>();
            Wire(flow,"session",session);
            Wire(flow,"boosts",boosts);
            menus.SetActive(true);
            Assert.That(flow.HomeOpen,Is.True);
            Assert.That(boosts.IsOpen,Is.True,"Cold start keeps preparation logically open behind Home.");
            var target=new GameObject("CameraTarget").transform;
            target.SetParent(root.transform);
            target.position=Vector3.up*1.25f;
            var focus=new GameObject("PorchRunner").transform;
            focus.SetParent(root.transform);
            focus.position=Vector3.back*7f;
            var go=new GameObject("PorchCamera");
            go.transform.SetParent(root.transform);
            go.SetActive(false);
            var view=go.AddComponent<Camera>();
            view.aspect=9f/16f;
            var camera=go.AddComponent<RunnerCamera>();
            Wire(camera,"session",session);
            Wire(camera,"target",target);
            Wire(camera,"introFocus",focus);
            Wire(camera,"introOrbit",true);
            Wire(camera,"introOffset",new Vector3(1.2f,1.3f,6.8f));
            Wire(camera,"introLookOffset",new Vector3(0,.45f,0));
            Wire(camera,"introFieldOfView",60f);
            Wire(camera,"introFlow",flow);
            Wire(camera,"introBoosts",boosts);
            go.SetActive(true);
            yield return null;
            foreach(float aspect in new[]{9f/16f,9f/20f})
            {
                view.aspect=aspect;
                typeof(RunnerCamera).GetMethod("LateUpdate",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(camera,null);
                var feet=view.WorldToViewportPoint(focus.position);
                var head=view.WorldToViewportPoint(focus.position+Vector3.up*1.98f);
                Assert.That(feet.y,Is.GreaterThan(.25f),"Feet should clear the Play button.");
                Assert.That(head.y,Is.LessThan(.65f),"Head should clear the wallet and title.");
                Assert.That(head.z,Is.GreaterThan(0f));
                Assert.That(head.x,Is.InRange(.2f,.8f));
            }
            Quaternion coldHomeRotation=camera.transform.rotation;
            flow.Play();
            yield return new WaitForSecondsRealtime(.45f);
            Assert.That(Quaternion.Angle(camera.transform.rotation,coldHomeRotation),Is.GreaterThan(5f));
            flow.Home();
            yield return new WaitForSecondsRealtime(.45f);
            Assert.That(Quaternion.Angle(camera.transform.rotation,coldHomeRotation),Is.LessThan(.01f));
        }
    }
}
