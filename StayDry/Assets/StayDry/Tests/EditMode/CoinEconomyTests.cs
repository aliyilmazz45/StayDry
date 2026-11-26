using System;
using NUnit.Framework;
using StayDry.Economy;
namespace StayDry.Tests
{
    public sealed class CoinEconomyTests
    {
        [Test] public void SameIdentityCreditsOnceAndAnotherSlotCreditsSeparately(){var w=new RunCoinWallet();var run=Guid.NewGuid();w.Reset(run);w.BeginSequence(1);Assert.That(w.TryCollect(run,1,0),Is.True);Assert.That(w.TryCollect(run,1,0),Is.False);Assert.That(w.TryCollect(run,1,1),Is.True);Assert.That(w.Balance,Is.EqualTo(2));}
        [Test] public void OldRunOldSequenceAndUnknownSequenceCannotCredit(){var w=new RunCoinWallet();var run=Guid.NewGuid();w.Reset(run);w.BeginSequence(2);Assert.That(w.TryCollect(Guid.NewGuid(),2,0),Is.False);Assert.That(w.TryCollect(run,1,0),Is.False);Assert.That(w.TryCollect(run,3,0),Is.False);Assert.That(w.Balance,Is.Zero);}
        [Test] public void ReopeningSequencePreservesClaimsAndRetiredSequenceCannotReturn(){var w=new RunCoinWallet();var run=Guid.NewGuid();w.Reset(run);w.BeginSequence(1);w.TryCollect(run,1,0);Assert.That(w.BeginSequence(1),Is.False);Assert.That(w.TryCollect(run,1,0),Is.False);w.BeginSequence(2);Assert.That(w.BeginSequence(1),Is.False);Assert.That(w.TryCollect(run,1,1),Is.False);Assert.That(w.TryCollect(run,2,0),Is.True);}
        [Test] public void LedgerRemainsSevenBitsDuringLongRun(){var w=new RunCoinWallet();var run=Guid.NewGuid();w.Reset(run);for(int i=1;i<=10000;i++){w.BeginSequence(i);for(int slot=0;slot<7;slot++)w.TryCollect(run,i,slot);}Assert.That(w.Balance,Is.EqualTo(70000));Assert.That(w.ClaimedMask,Is.EqualTo(127));}
        [Test] public void NewRunResetsBalanceAndIdentity(){var w=new RunCoinWallet();w.Reset(Guid.NewGuid());w.BeginSequence(1);w.TryCollect(w.RunId,1,0);w.Reset(Guid.NewGuid());Assert.That(w.Balance,Is.Zero);Assert.That(w.Sequence,Is.Zero);Assert.That(w.ClaimedMask,Is.Zero);}
        [TestCase(-1)][TestCase(7)] public void InvalidSlotCannotCredit(int slot){var w=new RunCoinWallet();w.Reset(Guid.NewGuid());w.BeginSequence(1);Assert.That(w.TryCollect(w.RunId,1,slot),Is.False);}
        [Test] public void SameSeedAndSequenceProduceIdenticalReadableLine(){var a=CoinSequence.Create(20,42,36,t=>t*4);var b=CoinSequence.Create(20,42,36,t=>t*4);Assert.That(a.Lane,Is.EqualTo(b.Lane));for(int i=0;i<7;i++){Assert.That(a.Time(i),Is.EqualTo(36+i*.45).Within(1e-8));Assert.That(a.Position(i),Is.EqualTo(b.Position(i)));if(i>0)Assert.That(a.Position(i)-a.Position(i-1),Is.EqualTo(1.8).Within(1e-8));}Assert.That(a.End,Is.EqualTo(38.7).Within(1e-8));}
        [Test] public void SweptContactCatchesFastCrossingButNotWrongLane(){var c=CoinSequence.Create(1,42,2,t=>t*3);double x=(c.Lane-1)*1.1;Assert.That(c.Touches(0,x,0,x,30,.5),Is.True);Assert.That(c.Touches(0,x+1.1,0,x+1.1,30,.5),Is.False);Assert.That(c.Touches(0,x+1.1,6,x-1.1,6,.5),Is.True);}
        [Test] public void StationaryPointAndReverseReplayGeometryAreStable(){var c=CoinSequence.Create(1,42,2,t=>t*3);double x=(c.Lane-1)*1.1;Assert.That(c.Touches(0,x,6,x,6,.5),Is.True);Assert.That(c.Touches(0,x,30,x,0,.5),Is.True);Assert.That(c.Touches(0,x,0,x,0,.5),Is.False);}
        [Test] public void LaneHashIsBoundedAndVariesWithoutGlobalRandom(){bool[] seen=new bool[3];for(int i=1;i<=100;i++){int lane=CoinSequence.Create(i,42,2,t=>t*3).Lane;Assert.That(lane,Is.InRange(0,2));seen[lane]=true;}Assert.That(seen,Is.All.True);}
        [Test] public void InvalidLayoutInputsFailExplicitly(){Assert.Throws<ArgumentOutOfRangeException>(()=>CoinSequence.Create(0,42,2,t=>t));Assert.Throws<ArgumentOutOfRangeException>(()=>CoinSequence.Create(1,42,double.NaN,t=>t));Assert.Throws<ArgumentNullException>(()=>CoinSequence.Create(1,42,2,null));}
    }
}
