using NUnit.Framework;
using UnityEngine;
using StayDry.Presentation;
using StayDry.Run;
namespace StayDry.Tests
{
    /// <summary>2026-11-26b user request: bigger fan in front of the runner and a ~10 cm drying lift (visual only).</summary>
    public sealed class FanPresentationTests
    {
        [Test] public void DryingLiftRisesAboutTenCentimetresAndSetsTheRunnerDownBeforeTheRunResumes()
        {
            Assert.That(CharacterPresentation.FanLift(0),Is.EqualTo(0).Within(1e-6));
            Assert.That(CharacterPresentation.FanLift(RunContinueController.FanSeconds),Is.EqualTo(0).Within(1e-6));
            float max=0;for(int i=0;i<=250;i++){float v=CharacterPresentation.FanLift(i*RunContinueController.FanSeconds/250);Assert.That(v,Is.GreaterThanOrEqualTo(0));max=Mathf.Max(max,v);}
            Assert.That(max,Is.InRange(.098f,.115f),"about 10 cm, not exaggerated");
            Assert.That(CharacterPresentation.FanLift(1.25),Is.InRange(.085f,.115f));
        }
        [Test] public void FanStandsInFrontOfTheRunnerAndFacesThem()
        {
            Assert.That(FanRig.Offset.z,Is.GreaterThan(1.2f),"fan dries from in front");
            var runner=new Vector3(-1.1f,0,250);var toRunner=runner-FanRig.BaseFor(runner);toRunner.y=0;
            Assert.That(Vector3.Dot(FanRig.FacingFor(runner)*Vector3.forward,toRunner.normalized),Is.GreaterThan(.999f));
            Assert.That(FanRig.HeadFor(runner).y-runner.y,Is.InRange(1.1f,1.5f),"scaled fan blows at chest height");
        }
    }
}
