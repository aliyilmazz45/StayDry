using System.Collections;
using NUnit.Framework;
using StayDry.Run;
using StayDry.Runner;
using UnityEngine;
using UnityEngine.TestTools;

namespace StayDry.Tests
{
    public sealed class RunnerControllerTests
    {
        private GameObject root;
        private RunSessionController session;
        private RunnerController runner;
        private void Setup()
        {
            root=new GameObject("S03TestRoot");
            var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.SetParent(root.transform);floor.transform.position=new Vector3(0,-.2f,100);floor.transform.localScale=new Vector3(20,.4f,400);
            var s=new GameObject("Session");s.transform.SetParent(root.transform);session=s.AddComponent<RunSessionController>();
            var player=new GameObject("PlayerRoot");player.transform.SetParent(root.transform);player.transform.position=new Vector3(0,.03f,0);
            var body=player.AddComponent<CharacterController>();body.center=new Vector3(0,.95f,0);body.height=1.9f;body.radius=.22f;body.skinWidth=.02f;body.minMoveDistance=0;
            runner=player.AddComponent<RunnerController>();runner.SetSession(session);Physics.SyncTransforms();session.BeginRun();session.CompleteEntry();
        }
        [TearDown] public void Cleanup(){if(root!=null)Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator UnitRootKeepsPorchOffsetAndCameraTargetIndependentOfManualScale()
        {
            root=new GameObject("ScaledPlayer");
            root.SetActive(false);
            root.transform.localScale=Vector3.one*2f;
            var target=new GameObject("CameraTarget").transform;
            target.SetParent(root.transform,false);
            target.localPosition=Vector3.up*1.25f;
            var visual=new GameObject("VisualRoot").transform;
            visual.SetParent(root.transform,false);
            visual.localPosition=Vector3.back*7f;
            visual.localScale=Vector3.one*1.2f;
            runner=root.AddComponent<RunnerController>();
            typeof(RunnerController).GetField("normalizeRootScale",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(runner,true);
            root.SetActive(true);
            Assert.That(root.transform.localScale,Is.EqualTo(Vector3.one));
            Assert.That(target.position.y,Is.EqualTo(1.25f).Within(.001f));
            Assert.That(visual.position.z,Is.EqualTo(-7f).Within(.001f));
            Assert.That(visual.localScale.x,Is.EqualTo(1.2f).Within(.001f));
            yield return null;
        }

        [UnityTest] public IEnumerator ClockMovesTheRootAndPauseFreezesPhysicsAndLogicalScore()
        {
            Setup();for(int i=0;i<6;i++)yield return null;
            Assert.That(runner.transform.position.z,Is.GreaterThan(0));
            Assert.That(runner.transform.position.z,Is.EqualTo(runner.Motion.Distance).Within(.025));
            session.Pause();var position=runner.transform.position;var score=runner.Motion.FurthestDistance;
            runner.SetMoveInput(new Vector2(1,-1));for(int i=0;i<6;i++)yield return null;
            Assert.That(runner.transform.position,Is.EqualTo(position));Assert.That(runner.Motion.FurthestDistance,Is.EqualTo(score));
            session.RestartRun();Assert.That(runner.Motion.Distance,Is.Zero);Assert.That(runner.Motion.Offset,Is.Zero);Assert.That(runner.Motion.CurrentLane,Is.EqualTo(1));
        }

        [UnityTest] public IEnumerator OriginShiftChangesOnlyRenderedCoordinates()
        {
            Setup();for(int i=0;i<4;i++)yield return null;
            double distance=runner.Motion.Distance,score=runner.Motion.FurthestDistance;float z=runner.transform.position.z;
            runner.ApplyOriginShift(50);
            Assert.That(runner.transform.position.z,Is.EqualTo(z-50).Within(.001));
            Assert.That(runner.Motion.Distance,Is.EqualTo(distance));Assert.That(runner.Motion.FurthestDistance,Is.EqualTo(score));
            for(int i=0;i<3;i++)yield return null;
            Assert.That(runner.transform.position.z+50,Is.EqualTo(runner.Motion.Distance).Within(.025));
        }
    }
}
