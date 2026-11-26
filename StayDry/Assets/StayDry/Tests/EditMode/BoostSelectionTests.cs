using System;
using NUnit.Framework;
using StayDry.Equipment;
namespace StayDry.Tests
{
    public sealed class BoostSelectionTests
    {
        [Test] public void AllCombinationsKeepGearCapacityAndUmbrellaBoostsAreNotOffered()
        {
            for(int mask=0;mask<32;mask++){var inv=new BoostInventory(3);var choice=new BoostSelection(inv);for(int i=0;i<5;i++)if((mask&(1<<i))!=0)choice.Toggle((BoostKind)i);Assert.That(choice.TryBuild(out var run),Is.True);Assert.That(run.InitialCapacity,Is.EqualTo(100+((mask&1)!=0?50:0)+((mask&2)!=0?30:0)+((mask&4)!=0?20:0)));Assert.That(run.Mask,Is.EqualTo(mask&7));Assert.That(run.SideProtection,Is.EqualTo(.7).Within(1e-8));Assert.That(run.CooldownReduction,Is.EqualTo(0));for(int i=0;i<5;i++)Assert.That(inv.Count((BoostKind)i),Is.EqualTo(3));}
        }
        [TestCase(0)][TestCase(1)][TestCase(2)][TestCase(3)][TestCase(4)] public void ZeroStockCannotBeSelected(int kind){var inv=new BoostInventory(0);var choice=new BoostSelection(inv);Assert.That(choice.Toggle((BoostKind)kind),Is.False);Assert.That(choice.Mask,Is.Zero);Assert.That(choice.TryBuild(out var run),Is.True);Assert.That(run.InitialCapacity,Is.EqualTo(100));}
        [Test] public void ToggleIsOnePerKindAndNeverSpends(){var inv=new BoostInventory(1);var choice=new BoostSelection(inv);Assert.That(choice.Toggle(BoostKind.Hat),Is.True);Assert.That(choice.Selected(BoostKind.Hat),Is.True);choice.Toggle(BoostKind.Hat);Assert.That(choice.Selected(BoostKind.Hat),Is.False);choice.Toggle(BoostKind.Hat);Assert.That(inv.Count(BoostKind.Hat),Is.EqualTo(1));}
        [Test] public void StaleSelectionBlocksSnapshotButCanBeDeselected(){var inv=new BoostInventory(1);var choice=new BoostSelection(inv);choice.Toggle(BoostKind.Boots);inv.SetCount(BoostKind.Boots,0);Assert.That(choice.TryBuild(out var run),Is.False);Assert.That(run,Is.Null);Assert.That(choice.Toggle(BoostKind.Boots),Is.True);Assert.That(choice.TryBuild(out run),Is.True);}
        [Test] public void SnapshotDoesNotChangeWhenSelectionOrStockChanges(){var inv=new BoostInventory(1);var choice=new BoostSelection(inv);for(int i=0;i<5;i++)choice.Toggle((BoostKind)i);choice.TryBuild(out var frozen);choice.Clear();inv.SetCount(BoostKind.Raincoat,0);Assert.That(frozen.InitialCapacity,Is.EqualTo(200));Assert.That(frozen.Mask,Is.EqualTo(7));Assert.That(frozen.SideProtection,Is.EqualTo(.7));Assert.That(frozen.CooldownReduction,Is.EqualTo(0));Assert.That(choice.Toggle(BoostKind.UmbrellaProtection),Is.False);Assert.That(choice.Toggle(BoostKind.UmbrellaCooldown),Is.False);}
        [Test] public void ClearMakesNextRunFreeBaseWithoutRestoringOrSpendingStock(){var inv=new BoostInventory(2);var choice=new BoostSelection(inv);choice.Toggle(BoostKind.Raincoat);choice.Clear();choice.TryBuild(out var run);Assert.That(run.Mask,Is.Zero);Assert.That(run.InitialCapacity,Is.EqualTo(100));Assert.That(inv.Count(BoostKind.Raincoat),Is.EqualTo(2));}
        [Test] public void InvalidInputsFailWithoutChangingStock(){Assert.Throws<ArgumentOutOfRangeException>(()=>new BoostInventory(-1));var inv=new BoostInventory(3);Assert.Throws<ArgumentOutOfRangeException>(()=>inv.SetCount(BoostKind.Hat,-1));Assert.Throws<ArgumentOutOfRangeException>(()=>inv.Count((BoostKind)5));Assert.Throws<ArgumentOutOfRangeException>(()=>new BoostSelection(inv).Toggle((BoostKind)(-1)));Assert.That(inv.Count(BoostKind.Hat),Is.EqualTo(3));}
    }
}
