using System.Collections;
using System.Reflection;
using NUnit.Framework;
using StayDry.Run;
using StayDry.Presentation;
using UnityEngine;
using UnityEngine.TestTools;

namespace StayDry.Tests
{
    public sealed class RunnerCameraTests
    {
        private GameObject root;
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
    }
}
