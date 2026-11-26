using System;
using NUnit.Framework;
using UnityEngine;
using StayDry.World;
using StayDry.Traffic;
namespace StayDry.Tests
{
    public sealed class StreamingTests
    {
        private GameObject root,template;private PrefabPool pool;
        [TearDown] public void Cleanup(){pool?.Dispose();if(root!=null)UnityEngine.Object.DestroyImmediate(root);if(template!=null)UnityEngine.Object.DestroyImmediate(template);}
        [Test] public void LongDistanceWindowHasFixedBudgetAndGaplessLogicalEdges()
        {
            for(double z=0;z<=100000;z+=137.25){var w=StreamWindow.Around(z,4,36,160);Assert.That(w.Count,Is.InRange(50,51));Assert.That(w.First*4,Is.LessThanOrEqualTo(z-36));Assert.That((w.Last+1)*4,Is.GreaterThan(z+160));for(long i=w.First;i<w.Last;i++)Assert.That(i*4+4,Is.EqualTo((i+1)*4));}
        }
        [Test] public void NegativeBoundaryAndBackstepUseFloorNotTruncation(){var w=StreamWindow.Around(-.1,4,36,160);Assert.That(w.First,Is.EqualTo(-10));Assert.That(w.Last,Is.EqualTo(39));}
        [Test] public void SeededPuddlesPreserveFirstSitesAndHaveUniqueRunZoneSideIdentity()
        {
            Assert.That(StreamWindow.IsWet(2,20261122),Is.True);Assert.That(StreamWindow.IsWet(5,20261122),Is.True);Assert.That(StreamWindow.IsWet(7,20261122),Is.True);Assert.That(StreamWindow.IsWet(3,20261122),Is.False);
            var run=Guid.NewGuid();Assert.That(StreamWindow.PuddleId(run,2,-1),Is.Not.EqualTo(StreamWindow.PuddleId(run,2,1)));Assert.That(StreamWindow.PuddleId(run,2,-1),Is.Not.EqualTo(StreamWindow.PuddleId(run,5,-1)));Assert.That(StreamWindow.PuddleId(run,2,-1),Is.Not.EqualTo(StreamWindow.PuddleId(Guid.NewGuid(),2,-1)));
        }
        [Test] public void PoolCapsAllocationAndReturnsSameInactiveInstance()
        {
            root=new GameObject("PoolTest");template=new GameObject("Template");pool=new PrefabPool(root.transform,2);Assert.That(pool.TryRent(template,out var a),Is.True);Assert.That(a.activeSelf,Is.False);Assert.That(pool.TryRent(template,out var b),Is.True);Assert.That(a,Is.Not.SameAs(b));Assert.That(pool.TryRent(template,out _),Is.False);a.SetActive(true);Assert.That(pool.Return(a),Is.True);Assert.That(a.activeSelf,Is.False);Assert.That(pool.Return(a),Is.False);Assert.That(pool.TryRent(template,out var again),Is.True);Assert.That(again,Is.SameAs(a));Assert.That(pool.CreatedCount,Is.EqualTo(2));Assert.That(pool.LeasedCount,Is.EqualTo(2));
        }
        [Test] public void ManyReuseCyclesDoNotGrowPoolAndForeignObjectIsRejected()
        {
            root=new GameObject("PoolTest");template=new GameObject("Template");pool=new PrefabPool(root.transform,1);for(int i=0;i<1000;i++){Assert.That(pool.TryRent(template,out var go),Is.True);Assert.That(pool.Return(go),Is.True);}Assert.That(pool.CreatedCount,Is.EqualTo(1));Assert.That(pool.LeasedCount,Is.Zero);Assert.That(pool.Return(template),Is.False);
        }
        [Test] public void InvalidWindowOrPoolConfigurationIsRejected(){Assert.Throws<ArgumentOutOfRangeException>(()=>StreamWindow.Around(double.NaN,4,36,160));Assert.Throws<ArgumentOutOfRangeException>(()=>StreamWindow.Around(0,0,36,160));root=new GameObject("PoolTest");Assert.Throws<ArgumentOutOfRangeException>(()=>new PrefabPool(root.transform,0));}
        [Test] public void SequentialRuntimeTokensRejectOldReplayWithoutKeepingAllPastIds()
        {
            var r=new TrafficReservations();r.Reset("runA");string first=null;
            for(int i=1;i<=10000;i++){Assert.That(r.TryReserveSequential(i,TrafficPattern.MotorcycleLeft,out var id),Is.True);if(i==1)first=id;r.VehicleExited(id,-1);r.Advance(i);}
            Assert.That(r.Count,Is.Zero);Assert.That(r.RememberedGenericTokens,Is.Zero);Assert.That(r.TryReserveSequential(1,TrafficPattern.CarRight,out _),Is.False);r.Reset("runB");Assert.That(r.TryReserveSequential(1,TrafficPattern.MotorcycleLeft,out var next),Is.True);Assert.That(next,Is.Not.EqualTo(first));
        }
    }
}
