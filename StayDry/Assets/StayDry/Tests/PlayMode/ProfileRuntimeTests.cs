using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Persistence;
using StayDry.Run;
using StayDry.Equipment;
using StayDry.Economy;
namespace StayDry.Tests
{
    public sealed class ProfileRuntimeTests
    {
        private GameObject root;private string dir;private RunSessionController session;private RunBoostController boosts;private RunCoinController coins;private PlayerProfileController profile;
        private static void Wire(object target,string field,object value)=>target.GetType().GetField(field,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(target,value);
        private void Setup()
        {
            dir=Path.Combine(Path.GetTempPath(),"StayDryS16Runtime",Guid.NewGuid().ToString("N"));root=new GameObject("ProfileTest");root.SetActive(false);
            session=root.AddComponent<RunSessionController>();session.enabled=false;boosts=root.AddComponent<RunBoostController>();coins=root.AddComponent<RunCoinController>();profile=root.AddComponent<PlayerProfileController>();
            Wire(boosts,"session",session);Wire(boosts,"profile",profile);Wire(profile,"session",session);Wire(profile,"boosts",boosts);Wire(profile,"coins",coins);Wire(profile,"directoryOverride",dir);root.SetActive(true);
        }
        [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);if(dir!=null&&Directory.Exists(dir)&&Path.GetFullPath(dir).StartsWith(Path.Combine(Path.GetTempPath(),"StayDryS16Runtime")+Path.DirectorySeparatorChar))Directory.Delete(dir,true);}
        [UnityTest] public IEnumerator EntryCancelCostsNothingButActiveStartPersistsExactlyOnce()
        {
            Setup();boosts.Toggle(BoostKind.Hat);Assert.That(boosts.StartSelected(),Is.True);Assert.That(profile.Store.Current.stocks[2],Is.EqualTo(3));boosts.CancelEntry();Assert.That(new ProfileStore(new ProfileFileRepository(dir)).Current.stocks[2],Is.EqualTo(3));
            boosts.Toggle(BoostKind.Hat);boosts.StartSelected();session.CompleteEntry();session.CompleteEntry();Assert.That(session.Session.State,Is.EqualTo(RunState.Running));Assert.That(profile.Store.Current.stocks[2],Is.EqualTo(2));Assert.That(boosts.Inventory.Count(BoostKind.Hat),Is.EqualTo(2));
            profile.enabled=false;profile.enabled=true;Assert.That(boosts.Inventory.Count(BoostKind.Hat),Is.EqualTo(2));Assert.That(profile.Store.Current.stocks[2],Is.EqualTo(2));yield return null;
        }
        [UnityTest] public IEnumerator GoldAndSettingsSurviveReloadAndRunWalletStaysSeparate()
        {
            Setup();boosts.StartSelected();session.CompleteEntry();coins.Wallet.Reset(session.Session.RunId);coins.Wallet.BeginSequence(1);coins.Wallet.TryCollect(session.Session.RunId,1,0);coins.Wallet.TryCollect(session.Session.RunId,1,1);Assert.That(profile.Flush(),Is.True);
            profile.SetPreferences(false,.4f,false);profile.UnlockAppearance("later_blue");profile.SelectAppearance("later_blue");profile.enabled=false;profile.enabled=true;
            Assert.That(profile.Store.Current.gold,Is.EqualTo(2));Assert.That(profile.Store.Current.appearance,Is.EqualTo("later_blue"));Assert.That(profile.Store.Current.volume,Is.EqualTo(.4f));Assert.That(AudioListener.volume,Is.Zero);profile.Flush();Assert.That(profile.Store.Current.gold,Is.EqualTo(2));
            boosts.OpenPreparation();boosts.StartSelected();Assert.That(profile.Store.Current.gold,Is.EqualTo(2));yield return null;
        }
        private sealed class Broken:IProfileRepository{private PlayerProfile p;public Broken(PlayerProfile p){this.p=p;}public PlayerProfile Load()=>p;public void Save(PlayerProfile p)=>throw new IOException("test disk full");}
        [UnityTest] public IEnumerator DiskFailureAtEntryDoesNotSpendOrStartAndExplainsReason()
        {
            Setup();boosts.Toggle(BoostKind.Raincoat);boosts.StartSelected();Wire(profile,"store",new ProfileStore(new Broken(profile.Store.Current)));session.CompleteEntry();Assert.That(session.Session.State,Is.EqualTo(RunState.Entering));Assert.That(boosts.Inventory.Count(BoostKind.Raincoat),Is.EqualTo(3));Assert.That(profile.Store.Current.stocks[0],Is.EqualTo(3));Assert.That(profile.Message,Does.Contain("Kayıt"));Assert.That(boosts.CancelEntry(boosts.StartFailureReason),Is.True);yield return null;
        }
        [UnityTest] public IEnumerator DisabledProfileCannotAuthorizeAnUnrecordedStart()
        {
            Setup();boosts.Toggle(BoostKind.Boots);boosts.StartSelected();profile.enabled=false;session.CompleteEntry();Assert.That(session.Session.State,Is.EqualTo(RunState.Entering));Assert.That(boosts.Inventory.Count(BoostKind.Boots),Is.EqualTo(3));profile.enabled=true;session.CompleteEntry();Assert.That(session.Session.State,Is.EqualTo(RunState.Running));Assert.That(boosts.Inventory.Count(BoostKind.Boots),Is.EqualTo(2));yield return null;
        }
        private sealed class CountingRepo:IProfileRepository{public PlayerProfile Data;public int Saves;public CountingRepo(PlayerProfile p){Data=p.Clone();}public PlayerProfile Load()=>Data.Clone();public void Save(PlayerProfile p){Data=p.Clone();Saves++;}}
        [UnityTest] public IEnumerator RunningCoinPickupsAccumulateInMemoryWithoutDiskHitchAndFlushOnPause()
        {
            Setup();var repo=new CountingRepo(profile.Store.Current);Wire(profile,"store",new ProfileStore(repo));
            boosts.StartSelected();session.CompleteEntry();int savesAtStart=repo.Saves;
            coins.Wallet.Reset(session.Session.RunId);coins.Wallet.BeginSequence(1);
            for(int i=0;i<5;i++){Assert.That(coins.Wallet.TryCollect(session.Session.RunId,1,i),Is.True);typeof(PlayerProfileController).GetMethod("BankCoins",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(profile,null);}
            Assert.That(repo.Saves,Is.EqualTo(savesAtStart),"collecting coins during Running must never perform blocking disk writes");
            Assert.That(profile.Store.Gold,Is.EqualTo(5));
            session.Pause();
            Assert.That(repo.Saves,Is.EqualTo(savesAtStart+1),"pausing flushes accumulated coins atomically once");
            Assert.That(repo.Data.gold,Is.EqualTo(5));
            yield return null;
        }
    }
}
