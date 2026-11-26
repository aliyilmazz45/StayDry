using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Shop;
using StayDry.Persistence;
using StayDry.Equipment;
using StayDry.Run;
namespace StayDry.Tests
{
    public sealed class ShopRuntimeTests
    {
        private GameObject root;private string dir;private RunSessionController session;private RunBoostController boosts;private PlayerProfileController profile;private RunShopController shop;
        private static void Wire(object o,string field,object value)=>o.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,value);
        private void Setup(long gold=200)
        {
            dir=Path.Combine(Path.GetTempPath(),"StayDryS17Runtime",Guid.NewGuid().ToString("N"));new ProfileFileRepository(dir).Save(new PlayerProfile{gold=gold});
            root=new GameObject("ShopFixture");root.SetActive(false);session=root.AddComponent<RunSessionController>();session.enabled=false;boosts=root.AddComponent<RunBoostController>();profile=root.AddComponent<PlayerProfileController>();shop=root.AddComponent<RunShopController>();
            Wire(boosts,"session",session);Wire(boosts,"profile",profile);Wire(profile,"session",session);Wire(profile,"boosts",boosts);Wire(profile,"directoryOverride",dir);Wire(shop,"session",session);Wire(shop,"boosts",boosts);Wire(shop,"profile",profile);root.SetActive(true);
        }
        [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);if(dir!=null&&Directory.Exists(dir)&&Path.GetFullPath(dir).StartsWith(Path.Combine(Path.GetTempPath(),"StayDryS17Runtime")+Path.DirectorySeparatorChar))Directory.Delete(dir,true);}
        [UnityTest] public IEnumerator BuySynchronizesInventoryAndDuplicateConfirmationCannotRepeat()
        {
            Setup();Assert.That(shop.Open(),Is.True);Assert.That(shop.RequestPurchase("stock_hat"),Is.True);long op=shop.PendingOperation;Assert.That(profile.Store.Current.gold,Is.EqualTo(200));Assert.That(shop.ConfirmPurchase(op),Is.True);Assert.That(shop.ConfirmPurchase(op),Is.False);Assert.That(profile.Store.Current.gold,Is.EqualTo(190));Assert.That(profile.Store.Current.stocks[2],Is.EqualTo(4));Assert.That(boosts.Inventory.Count(BoostKind.Hat),Is.EqualTo(4));Assert.That(new ProfileStore(new ProfileFileRepository(dir)).Current.gold,Is.EqualTo(190));shop.Close();boosts.Toggle(BoostKind.Hat);boosts.StartSelected();session.CompleteEntry();Assert.That(boosts.Inventory.Count(BoostKind.Hat),Is.EqualTo(3));Assert.That(profile.Store.Current.stocks[2],Is.EqualTo(3));yield return null;
        }
        [UnityTest] public IEnumerator CancelAndBackPreserveSelectionsAndCannotStartBehindShop()
        {
            Setup();boosts.Toggle(BoostKind.Raincoat);Assert.That(shop.Open(),Is.True);Assert.That(boosts.StartSelected(),Is.False);shop.RequestPurchase("stock_boots");var op=shop.PendingOperation;shop.CancelPurchase();Assert.That(shop.ConfirmPurchase(op),Is.False);shop.RequestPurchase("stock_hat");shop.Close();Assert.That(profile.Store.Current.gold,Is.EqualTo(200));Assert.That(boosts.Selection.Mask,Is.EqualTo(1));Assert.That(boosts.IsOpen,Is.True);Assert.That(shop.ConfirmPurchase(op),Is.False);yield return null;
        }
        [UnityTest] public IEnumerator InsufficientBalanceAndUnknownProductsHaveNoSideEffects()
        {
            Setup(0);Assert.That(shop.Open(),Is.True);Assert.That(shop.RequestPurchase("unknown"),Is.False);Assert.That(shop.RequestPurchase("stock_hat"),Is.True);Assert.That(shop.ConfirmPurchase(shop.PendingOperation),Is.False);Assert.That(shop.Message,Does.Contain("altın"));Assert.That(profile.Store.Current.gold,Is.Zero);Assert.That(boosts.Inventory.Count(BoostKind.Hat),Is.EqualTo(3));Assert.That(profile.Store.Current.lastPurchase,Is.Zero);yield return null;
        }
        [UnityTest] public IEnumerator AppearancePurchaseAndSelectStaySeparateAndSurviveReload()
        {
            Setup();Assert.That(shop.Open(),Is.True);shop.RequestPurchase("look_mint");Assert.That(shop.ConfirmPurchase(shop.PendingOperation),Is.True);Assert.That(profile.Store.Current.gold,Is.EqualTo(140));Assert.That(profile.Store.Current.appearance,Is.EqualTo("default"));Assert.That(shop.SelectAppearance("mint_umbrella"),Is.True);Assert.That(profile.Store.Current.gold,Is.EqualTo(140));Assert.That(shop.RequestPurchase("look_mint"),Is.False);profile.enabled=false;profile.enabled=true;Assert.That(profile.Store.Current.appearance,Is.EqualTo("mint_umbrella"));Assert.That(shop.SelectAppearance("default"),Is.True);Assert.That(profile.Store.Current.stocks,Is.EqualTo(new[]{3,3,3,3,3}));yield return null;
        }
        private StayDry.Presentation.UmbrellaAppearanceView CreateAppearance(out StayDry.Presentation.VisualSlot open,out StayDry.Presentation.VisualSlot closed)
        {
            StayDry.Presentation.VisualSlot Slot(string name){var g=new GameObject(name);g.transform.SetParent(root.transform);var visual=new GameObject("VisualRoot");visual.transform.SetParent(g.transform);var slot=g.AddComponent<StayDry.Presentation.VisualSlot>();Wire(slot,"visualRoot",visual.transform);return slot;}
            open=Slot("OpenSlot");closed=Slot("ClosedSlot");var red=new GameObject("RedPrefab");red.transform.SetParent(root.transform);var mint=new GameObject("MintPrefab");mint.transform.SetParent(root.transform);open.Replace(red);closed.Replace(red);
            var owner=new GameObject("Appearance");owner.transform.SetParent(root.transform);owner.SetActive(false);var view=owner.AddComponent<StayDry.Presentation.UmbrellaAppearanceView>();Wire(view,"profile",profile);Wire(view,"openSlot",open);Wire(view,"closedSlot",closed);Wire(view,"defaultOpen",red);Wire(view,"defaultClosed",red);Wire(view,"mintOpen",mint);Wire(view,"mintClosed",mint);owner.SetActive(true);return view;
        }
        [UnityTest] public IEnumerator SelectedAppearanceChangesOnlyVisualsAndIgnoresBalanceNotifications()
        {
            Setup();var view=CreateAppearance(out var open,out var closed);var openRoot=open.Root;var closedRoot=closed.Root;var openPose=open.transform.localToWorldMatrix;profile.UnlockAppearance("mint_umbrella");profile.SelectAppearance("mint_umbrella");Assert.That(open.CurrentVisual.name,Does.StartWith("MintPrefab"));Assert.That(closed.CurrentVisual.name,Does.StartWith("MintPrefab"));var rendered=open.CurrentVisual;profile.SetPreferences(true,.5f,true);Assert.That(open.CurrentVisual,Is.SameAs(rendered));Assert.That(open.Root,Is.SameAs(openRoot));Assert.That(closed.Root,Is.SameAs(closedRoot));Assert.That(open.transform.localToWorldMatrix,Is.EqualTo(openPose));Assert.That(profile.Store.Current.stocks,Is.EqualTo(new[]{3,3,3,3,3}));profile.SelectAppearance("default");Assert.That(open.CurrentVisual.name,Does.StartWith("RedPrefab"));yield return null;
        }
        [UnityTest] public IEnumerator AppearanceLoadsSavedChoiceAndReappliesAfterExternalVisualSwap()
        {
            Setup();profile.UnlockAppearance("mint_umbrella");profile.SelectAppearance("mint_umbrella");profile.enabled=false;profile.enabled=true;var view=CreateAppearance(out var open,out var closed);Assert.That(open.CurrentVisual.name,Does.StartWith("MintPrefab"));var other=new GameObject("OtherArt");other.transform.SetParent(root.transform);open.Replace(other);Assert.That(open.CurrentVisual.name,Does.StartWith("MintPrefab"));Assert.That(profile.Store.Current.appearance,Is.EqualTo("mint_umbrella"));yield return null;
        }
        private sealed class Fault:IProfileRepository {public PlayerProfile Data;public bool Fail;public PlayerProfile Load()=>Data.Clone();public void Save(PlayerProfile p){if(Fail)throw new IOException("test full disk");Data=p.Clone();}}
        [UnityTest] public IEnumerator FailedDiskWriteKeepsQuoteAndAllBalancesForExplicitRetry()
        {
            Setup();var repo=new Fault{Data=profile.Store.Current};Wire(profile,"store",new ProfileStore(repo));Assert.That(shop.Open(),Is.True);shop.RequestPurchase("stock_hat");long op=shop.PendingOperation;repo.Fail=true;Assert.That(shop.ConfirmPurchase(op),Is.False);Assert.That(profile.Store.Current.gold,Is.EqualTo(200));Assert.That(boosts.Inventory.Count(BoostKind.Hat),Is.EqualTo(3));Assert.That(shop.PendingOperation,Is.EqualTo(op));repo.Fail=false;Assert.That(shop.ConfirmPurchase(op),Is.True);Assert.That(profile.Store.Current.gold,Is.EqualTo(190));yield return null;
        }
        [UnityTest] public IEnumerator ReentrantStockNotificationsCannotDoubleSpend()
        {
            Setup();Assert.That(shop.Open(),Is.True);shop.RequestPurchase("stock_hat");long op=shop.PendingOperation;int attempts=0;boosts.Inventory.Changed+=()=>{attempts++;Assert.That(shop.ConfirmPurchase(op),Is.False);};Assert.That(shop.ConfirmPurchase(op),Is.True);Assert.That(attempts,Is.EqualTo(1));Assert.That(profile.Store.Current.gold,Is.EqualTo(190));yield return null;
        }
        [UnityTest] public IEnumerator PausedRunAndClockSurviveShoppingAndReturn()
        {
            Setup();boosts.StartSelected();session.CompleteEntry();var run=session.Session.RunId;boosts.OpenPreparation();boosts.Toggle(BoostKind.Hat);Assert.That(shop.Open(),Is.True);typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{10d});Assert.That(session.Session.ActiveSeconds,Is.Zero);shop.Close();Assert.That(boosts.Selection.Mask,Is.EqualTo(4));Assert.That(boosts.CancelPreparation(),Is.True);Assert.That(session.Session.State,Is.EqualTo(RunState.Running));Assert.That(session.Session.RunId,Is.EqualTo(run));Assert.That(shop.Open(),Is.False);yield return null;
        }
        [UnityTest] public IEnumerator CancelledQuoteCannotConfirmAReplacementWithTheSameOldToken()
        {
            Setup();Assert.That(shop.Open(),Is.True);shop.RequestPurchase("stock_hat");long cancelled=shop.PendingOperation;shop.CancelPurchase();shop.RequestPurchase("stock_raincoat");Assert.That(shop.ConfirmPurchase(cancelled),Is.False);Assert.That(profile.Store.Current.gold,Is.EqualTo(200));Assert.That(shop.PendingProduct.Id,Is.EqualTo("stock_raincoat"));Assert.That(shop.PendingOperation,Is.GreaterThan(cancelled));shop.Close();shop.Open();shop.RequestPurchase("stock_boots");Assert.That(shop.PendingOperation,Is.GreaterThan(cancelled));yield return null;
        }
        [UnityTest] public IEnumerator PausedFanAndDisabledProfileCannotAuthorizeCommerce()
        {
            Setup();Assert.That(shop.Open(),Is.True);shop.RequestPurchase("stock_hat");long op=shop.PendingOperation;profile.enabled=false;Assert.That(shop.ConfirmPurchase(op),Is.False);Assert.That(profile.Store.Current.gold,Is.EqualTo(200));shop.Close();profile.enabled=true;boosts.StartSelected();session.CompleteEntry();session.Lose();session.BeginFan();boosts.OpenPreparation();Assert.That(session.Session.State,Is.EqualTo(RunState.Paused));Assert.That(shop.Open(),Is.False);yield return null;
        }
        [UnityTest] public IEnumerator DisablingShopInvalidatesQuotesAndEnteringCannotShop()
        {
            Setup();Assert.That(shop.Open(),Is.True);shop.RequestPurchase("stock_hat");long op=shop.PendingOperation;shop.enabled=false;shop.enabled=true;Assert.That(shop.ConfirmPurchase(op),Is.False);boosts.StartSelected();Assert.That(session.Session.State,Is.EqualTo(RunState.Entering));Assert.That(shop.Open(),Is.False);yield return null;
        }
    }
}
