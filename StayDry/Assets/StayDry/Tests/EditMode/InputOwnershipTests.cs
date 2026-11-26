using NUnit.Framework;
using StayDry.Input;

namespace StayDry.Tests
{
    public sealed class InputOwnershipTests
    {
        private static InputOwnershipState Ready(){var s=new InputOwnershipState();s.SetActive(true);s.SetKeyboard(0,0,0);return s;}
        [Test] public void TwoDifferentFingersCanControlBothChannels()
        {
            var s=Ready();Assert.That(s.Capture(InputChannel.Movement,10),Is.True);Assert.That(s.Capture(InputChannel.Umbrella,20),Is.True);
            Assert.That(s.MovePointer(10,-1,-1),Is.True);Assert.That(s.AimPointer(20,.8),Is.True);
            Assert.That(s.MoveX,Is.LessThan(0));Assert.That(s.MoveY,Is.LessThan(0));Assert.That(s.UmbrellaSide,Is.EqualTo(1));
        }
        [Test] public void OneFingerCannotClaimBothOrBeStolenByAnotherFinger()
        {
            var s=Ready();Assert.That(s.Capture(InputChannel.Movement,10),Is.True);
            Assert.That(s.Capture(InputChannel.Umbrella,10),Is.False);Assert.That(s.Capture(InputChannel.Movement,20),Is.False);
            Assert.That(s.MovePointer(20,1,1),Is.False);Assert.That(s.Owns(InputChannel.Movement,10),Is.True);
        }
        [Test] public void NeutralKeyboardNeverClearsAnActiveTouch()
        {
            var s=Ready();s.Capture(InputChannel.Movement,1);s.MovePointer(1,-1,0);s.SetKeyboard(0,0,0);
            Assert.That(s.MoveX,Is.EqualTo(-1));
        }
        [Test] public void CenteredTouchHasPriorityOverKeyboardOnOnlyItsOwnChannel()
        {
            var s=Ready();s.SetKeyboard(1,0,1);Assert.That(s.Capture(InputChannel.Movement,1),Is.True);
            Assert.That(s.MoveX,Is.Zero);Assert.That(s.UmbrellaAxis,Is.EqualTo(1));
            Assert.That(s.Release(InputChannel.Movement,1),Is.True);Assert.That(s.MoveX,Is.EqualTo(1));
        }
        [Test] public void WrongPointerCannotReleaseOtherOwner()
        {
            var s=Ready();s.Capture(InputChannel.Umbrella,2);s.AimPointer(2,-1);
            Assert.That(s.Release(InputChannel.Umbrella,99),Is.False);Assert.That(s.UmbrellaSide,Is.EqualTo(-1));
            Assert.That(s.Release(InputChannel.Umbrella,2),Is.True);Assert.That(s.UmbrellaAxis,Is.Zero);
        }
        [Test] public void MovementIsClampedAndCentered()
        {
            var s=Ready();s.Capture(InputChannel.Movement,-1);s.MovePointer(-1,5,5);
            Assert.That(s.MoveX*s.MoveX+s.MoveY*s.MoveY,Is.EqualTo(1).Within(1e-9));
            s.MovePointer(-1,.1,.1);Assert.That(s.MoveX,Is.Zero);Assert.That(s.MoveY,Is.Zero);
        }
        [Test] public void UmbrellaHasDeadZoneAndDirectionHysteresis()
        {
            var s=Ready();s.Capture(InputChannel.Umbrella,1);s.AimPointer(1,.1);Assert.That(s.UmbrellaAxis,Is.Zero);
            s.AimPointer(1,.3);Assert.That(s.UmbrellaSide,Is.Zero);s.AimPointer(1,.36);Assert.That(s.UmbrellaSide,Is.EqualTo(1));
            s.AimPointer(1,.3);Assert.That(s.UmbrellaSide,Is.EqualTo(1));s.AimPointer(1,.24);Assert.That(s.UmbrellaSide,Is.Zero);
            s.AimPointer(1,-1);Assert.That(s.UmbrellaSide,Is.EqualTo(-1));s.AimPointer(1,1);Assert.That(s.UmbrellaSide,Is.EqualTo(1));
        }
        [Test] public void CrossingToOppositeBelowEntryThresholdCannotRetainOldSide()
        {
            var s=Ready();s.Capture(InputChannel.Umbrella,1);s.AimPointer(1,-1);s.AimPointer(1,.3);
            Assert.That(s.UmbrellaSide,Is.Zero);
        }
        [Test] public void PauseResetDiscardsOwnersAndHeldKeyboardNeedsNeutralFirst()
        {
            var s=Ready();s.Capture(InputChannel.Movement,1);s.MovePointer(1,1,0);s.SetKeyboard(1,0,1);
            s.SetActive(false);Assert.That(s.MoveX,Is.Zero);Assert.That(s.UmbrellaAxis,Is.Zero);Assert.That(s.Capture(InputChannel.Umbrella,2),Is.False);
            s.SetActive(true);Assert.That(s.MovePointer(1,-1,0),Is.False);s.SetKeyboard(1,0,1);Assert.That(s.MoveX,Is.Zero);Assert.That(s.UmbrellaAxis,Is.Zero);
            s.SetKeyboard(0,0,0);s.SetKeyboard(-1,0,-1);Assert.That(s.MoveX,Is.EqualTo(-1));Assert.That(s.UmbrellaSide,Is.EqualTo(-1));
        }
        [Test] public void ResetClearsAllChannelsAndDoesNotRecaptureOldDrag()
        {
            var s=Ready();s.Capture(InputChannel.Movement,1);s.Capture(InputChannel.Umbrella,2);s.MovePointer(1,1,0);s.AimPointer(2,1);s.Reset();
            Assert.That(s.MoveX,Is.Zero);Assert.That(s.UmbrellaSide,Is.Zero);Assert.That(s.HasPointer(InputChannel.Movement),Is.False);
            Assert.That(s.MovePointer(1,1,0)||s.AimPointer(2,1),Is.False);
        }
        [Test] public void CancelOnlyClearsItsOwnTouchChannel()
        {
            var s=Ready();s.Capture(InputChannel.Movement,1);s.Capture(InputChannel.Umbrella,2);s.MovePointer(1,-1,0);s.AimPointer(2,-1);
            s.Cancel(InputChannel.Movement);Assert.That(s.MoveX,Is.Zero);Assert.That(s.UmbrellaSide,Is.EqualTo(-1));
        }
        [Test] public void DisablingKeyboardSourceKeepsTouchButRequiresNewKeyboardNeutral()
        {
            var s=Ready();s.SetKeyboard(1,0,1);s.Capture(InputChannel.Umbrella,29);s.AimPointer(29,-1);
            s.ClearKeyboard();s.SetKeyboard(1,0,1);
            Assert.That(s.MoveX,Is.Zero);Assert.That(s.Owns(InputChannel.Umbrella,29),Is.True);Assert.That(s.UmbrellaSide,Is.EqualTo(-1));
            s.SetKeyboard(0,0,0);s.SetKeyboard(1,0,1);Assert.That(s.MoveX,Is.EqualTo(1));
        }
    }
}
