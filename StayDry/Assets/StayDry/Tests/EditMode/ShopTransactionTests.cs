using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using StayDry.Shop;
using StayDry.Persistence;
using StayDry.Equipment;
namespace StayDry.Tests
{
    public sealed class ShopTransactionTests
    {
        private sealed class Repository:IProfileRepository
        {
            public PlayerProfile Data=new PlayerProfile();public bool Fail;
            public PlayerProfile Load()=>Data.Clone();public void Save(PlayerProfile p){if(Fail)throw new IOException("test disk full");Data=p.Clone();}
        }
        private Repository repo;private ProfileStore store;
        [SetUp] public void Setup(){repo=new Repository();store=new ProfileStore(repo);var run=Guid.NewGuid();store.BeginRun(run,0);store.CommitStart(run,0);store.BankGold(run,100);}
        [Test] public void CatalogSeparatesFiveSingleStocksFromPermanentAppearances()
        {
            Assert.That(ShopCatalog.Products.Count,Is.EqualTo(5));Assert.That(ShopCatalog.Products.Select(x=>x.Id).Distinct().Count(),Is.EqualTo(5));
            Assert.That(ShopCatalog.Products.Where(x=>x.Type==ShopProductType.Stock).Select(x=>x.Price).ToArray(),Is.EqualTo(new long[]{25,15,10}));Assert.That(ShopCatalog.Products.All(x=>x.Quantity==1),Is.True);Assert.That(ShopCatalog.Find("look_mint").AppearanceId,Is.EqualTo("mint_umbrella"));Assert.That(ShopCatalog.Find("look_mint").Price,Is.EqualTo(60));Assert.That(ShopCatalog.Find("unknown"),Is.Null);
        }
        [Test] public void AppearancePurchaseSpendsOnceAndUnlocksWithoutEquippingOrStats()
        {
            Assert.That(store.PurchaseAppearance(1,"mint_umbrella",60),Is.True);Assert.That(store.Current.gold,Is.EqualTo(40));Assert.That(store.Current.unlocked,Does.Contain("mint_umbrella"));Assert.That(store.Current.appearance,Is.EqualTo("default"));Assert.That(store.Current.stocks,Is.EqualTo(new[]{3,3,3,3,3}));Assert.That(store.Current.gems,Is.EqualTo(PlayerProfile.DefaultGems));
            store=new ProfileStore(repo);Assert.That(store.PurchaseAppearance(1,"mint_umbrella",60),Is.False);Assert.That(store.PurchaseAppearance(2,"mint_umbrella",60),Is.False);Assert.That(store.Current.gold,Is.EqualTo(40));Assert.That(store.SelectAppearance("mint_umbrella"),Is.True);Assert.That(store.Current.gold,Is.EqualTo(40));Assert.That(store.SelectAppearance("default"),Is.True);
        }
        [Test] public void StockAndAppearanceShareOneReplayHighWatermark()
        {
            Assert.That(store.PurchaseAppearance(10,"mint_umbrella",60),Is.True);Assert.That(store.PurchaseBoost(9,BoostKind.Hat,1,10),Is.False);Assert.That(store.PurchaseBoost(10,BoostKind.Hat,1,10),Is.False);Assert.That(store.PurchaseBoost(11,BoostKind.Hat,1,10),Is.True);Assert.That(store.Current.gold,Is.EqualTo(30));Assert.That(store.Current.stocks[2],Is.EqualTo(4));Assert.That(store.Current.lastPurchase,Is.EqualTo(11));
        }
        [Test] public void InsufficientFundsOrInvalidProductLeavesWholeProfileUnchanged()
        {
            Assert.That(store.PurchaseAppearance(1,"mint_umbrella",101),Is.False);Assert.That(store.PurchaseAppearance(1,"../bad",60),Is.False);Assert.That(store.PurchaseAppearance(1,"mint_umbrella",0),Is.False);Assert.That(store.PurchaseAppearance(0,"mint_umbrella",60),Is.False);Assert.That(store.PurchaseAppearance(1,"default",60),Is.False);Assert.That(store.Current.gold,Is.EqualTo(100));Assert.That(store.Current.lastPurchase,Is.Zero);Assert.That(store.Current.unlocked,Is.EqualTo(new[]{"default"}));
        }
        [Test] public void FailedDiskWriteNeverChangesBalanceOwnershipOrReplayNumber()
        {
            repo.Fail=true;Assert.That(store.PurchaseAppearance(1,"mint_umbrella",60),Is.False);Assert.That(store.Current.gold,Is.EqualTo(100));Assert.That(store.Current.lastPurchase,Is.Zero);Assert.That(store.Current.unlocked,Is.EqualTo(new[]{"default"}));repo.Fail=false;Assert.That(store.PurchaseAppearance(1,"mint_umbrella",60),Is.True);Assert.That(new ProfileStore(repo).Current.gold,Is.EqualTo(40));
        }
    }
}
