using NUnit.Framework;
using StayDry.Run;
using StayDry.Presentation;
namespace StayDry.Tests
{
 public sealed class CharacterPoseTests
 {
  [TestCase(0,0)][TestCase(1,2)][TestCase(2,3)][TestCase(3,6)][TestCase(4,1)][TestCase(5,4)][TestCase(6,5)][TestCase(7,7)] public void GearMaskMapsToExistingSharedRigVariants(int mask,int expected){Assert.That(CharacterPoseRules.OutfitIndex(mask),Is.EqualTo(expected));Assert.That(CharacterPoseRules.OutfitIndex(mask|24),Is.EqualTo(expected));}
  [TestCase(RunState.Ready,0,false,CharacterPose.Idle)][TestCase(RunState.Entering,0,false,CharacterPose.DoorExit)][TestCase(RunState.Running,0,false,CharacterPose.Run)][TestCase(RunState.Running,-1,false,CharacterPose.StepLeft)][TestCase(RunState.Running,1,false,CharacterPose.StepRight)][TestCase(RunState.Running,0,true,CharacterPose.WetReaction)][TestCase(RunState.Lost,0,false,CharacterPose.Defeat)][TestCase(RunState.Results,0,false,CharacterPose.Defeat)][TestCase(RunState.Fan,0,false,CharacterPose.Fan)] public void StateSelectsPresentationOnly(RunState phase,int lane,bool impact,CharacterPose expected){Assert.That(CharacterPoseRules.Resolve(phase,lane,impact),Is.EqualTo(expected));}
 }
}
