using System;
using NUnit.Framework;
using StayDry.Equipment;
using StayDry.Run;
namespace StayDry.Tests
{
    public sealed class EntryConsumptionTests
    {
        private static RunLoadout Full(BoostInventory inv){var s=new BoostSelection(inv);for(int i=0;i<5;i++)s.Toggle((BoostKind)i);s.TryBuild(out var load);return load;}
        [Test] public void AuthorizationDoesNotSpendAndCommitSubtractsAllOnce(){var inv=new BoostInventory(3);var run=Guid.NewGuid();int events=0;inv.Changed+=()=>events++;Assert.That(inv.AuthorizeRun(run,Full(inv)),Is.True);Assert.That(inv.Count(BoostKind.Hat),Is.EqualTo(3));Assert.That(inv.TryCommitStart(run),Is.True);Assert.That(inv.TryCommitStart(run),Is.True);for(int i=0;i<5;i++)Assert.That(inv.Count((BoostKind)i),Is.EqualTo(i<3?2:3));Assert.That(events,Is.EqualTo(1));}
        [Test] public void OneMissingStockRejectsWholeTransaction(){var inv=new BoostInventory(3);var load=Full(inv);var run=Guid.NewGuid();inv.AuthorizeRun(run,load);inv.SetCount(BoostKind.Hat,0);Assert.That(inv.TryCommitStart(run),Is.False);for(int i=0;i<5;i++)Assert.That(inv.Count((BoostKind)i),Is.EqualTo(i==2?0:3));Assert.That(inv.StartCommitted,Is.False);}
        [Test] public void CancelledEntryCannotBeReauthorizedOrCommitted(){var inv=new BoostInventory(3);var load=Full(inv);var run=Guid.NewGuid();inv.AuthorizeRun(run,load);Assert.That(inv.CancelStart(run),Is.True);Assert.That(inv.AuthorizeRun(run,load),Is.False);Assert.That(inv.TryCommitStart(run),Is.False);Assert.That(inv.Count(BoostKind.Hat),Is.EqualTo(3));}
        [Test] public void NewRunRetiresOldRequestsWithoutGrowingHistory(){var inv=new BoostInventory(3);var load=Full(inv);var first=Guid.NewGuid();inv.AuthorizeRun(first,load);inv.TryCommitStart(first);var second=Guid.NewGuid();inv.AuthorizeRun(second,load);Assert.That(inv.TryCommitStart(first),Is.False);Assert.That(inv.TryCommitStart(second),Is.True);Assert.That(inv.AuthorizedRun,Is.EqualTo(second));Assert.That(inv.Count(BoostKind.Raincoat),Is.EqualTo(1));}
        [Test] public void SameRunCannotChangeFrozenMask(){var inv=new BoostInventory(3);var full=Full(inv);var empty=new BoostSelection(inv);empty.TryBuild(out var basic);var run=Guid.NewGuid();inv.AuthorizeRun(run,full);Assert.That(inv.AuthorizeRun(run,basic),Is.False);Assert.That(inv.TryCommitStart(run),Is.True);Assert.That(inv.Count(BoostKind.Boots),Is.EqualTo(2));}
        [Test] public void ReentrantStockNotificationCannotDoubleSpend(){var inv=new BoostInventory(3);var load=Full(inv);var run=Guid.NewGuid();int callbacks=0;inv.AuthorizeRun(run,load);inv.Changed+=()=>{callbacks++;Assert.That(inv.TryCommitStart(run),Is.True);};inv.TryCommitStart(run);Assert.That(callbacks,Is.EqualTo(1));Assert.That(inv.Count(BoostKind.Hat),Is.EqualTo(2));}
        [Test] public void BoostlessStartIsFreeButStillIdempotent(){var inv=new BoostInventory(0);new BoostSelection(inv).TryBuild(out var basic);var run=Guid.NewGuid();Assert.That(inv.AuthorizeRun(run,basic),Is.True);Assert.That(inv.TryCommitStart(run),Is.True);Assert.That(inv.TryCommitStart(run),Is.True);Assert.That(inv.StartCommitted,Is.True);Assert.That(inv.Count(BoostKind.Hat),Is.Zero);Assert.That(inv.CancelStart(run),Is.False);}
        [Test] public void EmptyOrUnauthorizedIdentityCannotSpend(){var inv=new BoostInventory(3);Assert.That(inv.TryCommitStart(Guid.NewGuid()),Is.False);Assert.That(inv.AuthorizeRun(Guid.Empty,Full(inv)),Is.False);Assert.That(inv.AuthorizeRun(Guid.NewGuid(),null),Is.False);}
        [TestCase(0)][TestCase(.8)][TestCase(1.8)][TestCase(10)] public void EntryPoseStaysInBoundsAndCompletesOnlyAtBoundary(double time){var pose=EntryPose.At(time);Assert.That(pose.Walk01,Is.InRange(0,1));Assert.That(pose.Canopy01,Is.InRange(0,1));Assert.That(pose.Door01,Is.InRange(0,1));Assert.That(pose.Finished,Is.EqualTo(time>=1.8));if(time==0){Assert.That(pose.Walk01,Is.Zero);Assert.That(pose.Canopy01,Is.Zero);}if(time>=1.8){Assert.That(pose.Walk01,Is.EqualTo(1));Assert.That(pose.Canopy01,Is.EqualTo(1));}}
        [Test] public void EntryPoseRejectsInvalidClock(){Assert.Throws<ArgumentOutOfRangeException>(()=>EntryPose.At(double.NaN));Assert.Throws<ArgumentOutOfRangeException>(()=>EntryPose.At(-1));}
    }
}
