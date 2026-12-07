using System;
using System.IO;
using NUnit.Framework;
using StayDry.Persistence;
using StayDry.Equipment;
using UnityEngine;
namespace StayDry.Tests
{
    public sealed class ProfileStoreTests
    {
        private string dir;
        private ProfileFileRepository Repo()=>new ProfileFileRepository(dir);
        [SetUp] public void Setup(){dir=Path.Combine(Path.GetTempPath(),"StayDryS16Tests",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);}
        [TearDown] public void Cleanup(){if(dir!=null&&Path.GetFullPath(dir).StartsWith(Path.Combine(Path.GetTempPath(),"StayDryS16Tests")+Path.DirectorySeparatorChar))Directory.Delete(dir,true);}
        private ProfileStore Started(out Guid id,int mask=31){var s=new ProfileStore(Repo());id=Guid.NewGuid();Assert.That(s.BeginRun(id,mask),Is.True);Assert.That(s.CommitStart(id,mask),Is.True);return s;}
        [Test] public void MissingFileGivesConsistentDefaults(){var p=new ProfileStore(Repo()).Current;Assert.That(p.gold,Is.Zero);Assert.That(p.gems,Is.EqualTo(PlayerProfile.DefaultGems));Assert.That(p.stocks,Is.EqualTo(new[]{3,3,3,3,3}));Assert.That(p.appearance,Is.EqualTo("default"));Assert.That(p.Valid(),Is.True);}
        [Test] public void StartDebitIsAtomicAndSurvivesReloadWithoutRepeat(){var s=Started(out var id);var re=new ProfileStore(Repo());Assert.That(re.CommitStart(id,31),Is.True);Assert.That(re.Current.stocks,Is.EqualTo(new[]{2,2,2,2,2}));Assert.That(re.CommitStart(Guid.NewGuid(),31),Is.False);Assert.That(re.CommitStart(id,1),Is.False);}
        [Test] public void PendingRunDoesNotSpendAndNextRunRejectsOldMessages(){var s=new ProfileStore(Repo());var a=Guid.NewGuid();Assert.That(s.BeginRun(a,31),Is.True);Assert.That(s.Current.stocks[0],Is.EqualTo(3));var b=Guid.NewGuid();s.BeginRun(b,0);Assert.That(s.CommitStart(a,31),Is.False);s.CommitStart(b,0);Assert.That(s.BankGold(a,7),Is.False);}
        [Test] public void InsufficientStockDoesNotPartiallySpend(){var s=new ProfileStore(Repo());s.SetStocks(new[]{3,3,0,3,3});var id=Guid.NewGuid();s.BeginRun(id,31);Assert.That(s.CommitStart(id,31),Is.False);Assert.That(s.Current.stocks,Is.EqualTo(new[]{3,3,0,3,3}));}
        [Test] public void CoinHighWatermarkBanksOnlyNewDifferenceAcrossReload(){var s=Started(out var id,0);s.BankGold(id,7);s=new ProfileStore(Repo());s.BeginRun(id,0);s.BankGold(id,7);s.BankGold(id,3);s.BankGold(id,10);Assert.That(s.Current.gold,Is.EqualTo(10));Assert.That(s.Current.runGold,Is.EqualTo(10));}
        [Test] public void ContinueCanDebitOnlyOnceEvenAfterReload(){var s=Started(out var id);Assert.That(s.Continue(id),Is.True);s=new ProfileStore(Repo());Assert.That(s.Continue(id),Is.False);Assert.That(s.Current.gems,Is.EqualTo(PlayerProfile.DefaultGems-1));}
        [Test] public void PurchaseHasMonotonicReplayGuardAndNoPartialDebit(){var s=Started(out var id,0);s.BankGold(id,20);Assert.That(s.PurchaseBoost(1,BoostKind.Hat,1,5),Is.True);s=new ProfileStore(Repo());Assert.That(s.PurchaseBoost(1,BoostKind.Hat,1,5),Is.False);Assert.That(s.PurchaseBoost(2,BoostKind.Boots,1,100),Is.False);Assert.That(s.Current.gold,Is.EqualTo(15));Assert.That(s.Current.stocks[2],Is.EqualTo(4));Assert.That(s.PurchaseBoost(2,BoostKind.Boots,1,5),Is.True);}
        [Test] public void SettingsAppearanceAndDefensiveCopiesRoundTrip(){var s=new ProfileStore(Repo());Assert.That(s.SetPreferences(false,.4f,false),Is.True);Assert.That(s.UnlockAppearance("blue_hat"),Is.True);Assert.That(s.SelectAppearance("blue_hat"),Is.True);Assert.That(s.SelectAppearance("not_owned"),Is.False);var clone=s.Current;clone.stocks[0]=99;clone.unlocked[0]="evil";s=new ProfileStore(Repo());Assert.That(s.Current.stocks[0],Is.EqualTo(3));Assert.That(s.Current.appearance,Is.EqualTo("blue_hat"));Assert.That(s.Current.sound,Is.False);Assert.That(s.Current.volume,Is.EqualTo(.4f));Assert.That(s.Current.haptics,Is.False);Assert.That(s.SetPreferences(true,float.NaN,true),Is.False);}
        [Test] public void CorruptMainRecoversPreviousGoodCheckpointAndPreservesEvidence(){var r=Repo();var p=new PlayerProfile();p.gold=7;r.Save(p);p.gold=9;r.Save(p);File.WriteAllText(r.MainPath,"{broken");r=Repo();var restored=r.Load();Assert.That(restored.gold,Is.EqualTo(7));Assert.That(r.Status,Is.EqualTo("RecoveredBackup"));Assert.That(Directory.GetFiles(dir,"*.corrupt-*").Length,Is.EqualTo(1));Assert.That(Repo().Load().gold,Is.EqualTo(7));}
        [Test] public void InvalidMainAndBackupGetDefaultsAndIgnoreUncommittedTemp(){var r=Repo();File.WriteAllText(r.MainPath,"{}");File.WriteAllText(r.MainPath+".bak","{}");File.WriteAllText(r.MainPath+".tmp",JsonUtility.ToJson(new PlayerProfile{gold=99}));Assert.That(r.Load().gold,Is.Zero);Assert.That(Directory.GetFiles(dir,"*.corrupt-*").Length,Is.EqualTo(2));}
        [Test] public void FutureSchemaIsNeverOverwritten(){var r=Repo();string future="{\"schema\":9,\"gold\":42}";File.WriteAllText(r.MainPath,future);var s=new ProfileStore(r);Assert.That(s.Flush(),Is.False);Assert.That(File.ReadAllText(r.MainPath),Is.EqualTo(future));Assert.That(r.ReadOnly,Is.True);}
        [Test] public void LegacySchemaZeroMigratesWithoutInventingRunTransactions(){var r=Repo();var p=new PlayerProfile{schema=0,gold=12};File.WriteAllText(r.MainPath,JsonUtility.ToJson(p));var loaded=r.Load();Assert.That(loaded.schema,Is.EqualTo(1));Assert.That(loaded.gold,Is.EqualTo(12));Assert.That(loaded.startCommitted,Is.False);r.Save(loaded);Assert.That(Repo().Load().Valid(),Is.True);}
        [TestCase("gold")][TestCase("gems")][TestCase("runGold")][TestCase("startCommitted")]
        public void MissingRequiredEconomicFieldRecoversBackup(string field)
        {
            var r=Repo();var p=new PlayerProfile{gold=17};r.Save(p);p.gold=20;p.gems=1;p.run=Guid.NewGuid().ToString();p.startCommitted=true;p.runGold=7;r.Save(p);
            string json=File.ReadAllText(r.MainPath);string damaged=System.Text.RegularExpressions.Regex.Replace(json,@"(?m)^\s*"""+field+@""": [^\r\n]*\r?\n","");Assert.That(damaged,Is.Not.EqualTo(json));File.WriteAllText(r.MainPath,damaged);
            r=Repo();Assert.That(r.Load().gold,Is.EqualTo(17));Assert.That(r.Status,Is.EqualTo("RecoveredBackup"));
        }
        private sealed class FailingRepository:IProfileRepository {public PlayerProfile Load()=>new PlayerProfile();public void Save(PlayerProfile p)=>throw new IOException("disk test");}
        [Test] public void FailedWriteLeavesEveryFieldUnchangedAndExposesError(){var s=new ProfileStore(new FailingRepository());Assert.That(s.BeginRun(Guid.NewGuid(),31),Is.False);Assert.That(s.Current.run,Is.Empty);Assert.That(s.Current.stocks[0],Is.EqualTo(3));Assert.That(s.SetPreferences(false,.4f,false),Is.False);Assert.That(s.Current.sound,Is.True);Assert.That(s.LastError,Does.Contain("disk test"));}
    }
}
