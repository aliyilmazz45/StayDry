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
