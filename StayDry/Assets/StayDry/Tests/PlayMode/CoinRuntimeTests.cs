using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Economy;
namespace StayDry.Tests
{
    public sealed class CoinRuntimeTests
    {
        private GameObject root;
        private RunSessionController session;
        private RunnerController runner;
        private RunCoinController coins;
        private static void Wire(object o,string f,object v)=>o.GetType().GetField(f,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,v);
        private T Create<T>(Action<T> configure) where T:Component{var g=new GameObject(typeof(T).Name);g.transform.SetParent(root.transform);g.SetActive(false);var c=g.AddComponent<T>();configure(c);g.SetActive(true);return c;}
        private void Setup(){root=new GameObject("CoinTest");session=Create<RunSessionController>(x=>{});session.enabled=false;var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.SetParent(root.transform);floor.transform.position=new Vector3(0,-.2f,0);floor.transform.localScale=new Vector3(20,.4f,2000);runner=Create<RunnerController>(x=>{});runner.SetSession(session);var prefab=new GameObject("CoinSource",typeof(CoinPickupView));prefab.transform.SetParent(root.transform);prefab.SetActive(false);coins=Create<RunCoinController>(x=>{Wire(x,"session",session);Wire(x,"runner",runner);Wire(x,"coinPrefab",prefab);});session.BeginRun();session.CompleteEntry();}
        private void Tick(double dt)=>typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{dt});
        private void Follow(int frames){for(int i=0;i<frames;i++){var seq=coins.CurrentSequence;if(seq!=null){if(runner.Motion.TargetLane<seq.Lane)runner.RequestLaneStep(1);if(runner.Motion.TargetLane>seq.Lane)runner.RequestLaneStep(-1);}Tick(.05);}}
        [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator SevenQuietRewardsAreCollectedInsideTheShortestCleanWindow()
        {
            Setup();
            var schedule=new StayDry.Traffic.EncounterDirector(20261122);
            var director=Create<StayDry.Traffic.EncounterDirectorController>(x=>{});director.enabled=false;
            Wire(director,"<Director>k__BackingField",schedule);Wire(coins,"director",director);
            long quietGold=0,previous=0;double latest=0;
            coins.Changed+=()=>
            {
                long added=coins.Wallet.Balance-previous;previous=coins.Wallet.Balance;
                if(added<=0||coins.CurrentSequence==null||coins.CurrentSequence.Id!=(long)Math.Round(schedule.QuietStart*1000)+2)return;
                quietGold+=added;latest=session.Session.ActiveSeconds;
                Assert.That(latest,Is.InRange(schedule.QuietStart,schedule.QuietStart+3),"All seven quiet rewards must fit the minimum three-second clean window.");
            };
            Follow((int)Math.Ceiling((schedule.QuietStart+5)/.05));
            Assert.That(quietGold,Is.EqualTo(7));Assert.That(latest,Is.GreaterThan(schedule.QuietStart));
            yield return null;
        }
        [UnityTest] public IEnumerator SweptMovementCollectsSevenOnceAndKeepsScoreSeparate(){Setup();Follow(110);Assert.That(coins.Wallet.Balance,Is.EqualTo(7));Assert.That(runner.Motion.FurthestDistance,Is.GreaterThan(15));Assert.That(coins.ActiveCoins,Is.Zero);Follow(20);Assert.That(coins.Wallet.Balance,Is.EqualTo(7));yield return null;}
        [UnityTest] public IEnumerator PauseAndSameRunDisablePreserveMoneyNewRunClearsIt(){Setup();Follow(110);Assert.That(coins.Wallet.Balance,Is.EqualTo(7));session.Pause();Tick(20);Assert.That(coins.Wallet.Balance,Is.EqualTo(7));session.Resume();coins.enabled=false;Tick(10);coins.enabled=true;Assert.That(coins.Wallet.Balance,Is.EqualTo(7));coins.enabled=false;session.RestartRun();coins.enabled=true;Assert.That(coins.Wallet.Balance,Is.Zero);yield return null;}
        [UnityTest] public IEnumerator LateFirstFrameCannotCollectCoinsThatWereNeverVisible(){Setup();Tick(3);Assert.That(coins.Wallet.Balance,Is.Zero);Assert.That(coins.CurrentSequence,Is.Not.Null);Tick(10);Assert.That(coins.Wallet.Balance,Is.Zero);Assert.That(coins.ActiveCoins,Is.Zero);yield return null;}
        [UnityTest] public IEnumerator OriginShiftDoesNotMoveLogicalCoinsOrLosePickups(){Setup();Tick(.01);runner.ApplyOriginShift(128);Follow(110);Assert.That(coins.Wallet.Balance,Is.EqualTo(7));Assert.That(runner.OriginDistance,Is.EqualTo(128));yield return null;}
        [UnityTest] public IEnumerator LostResultsAndFanCannotGenerateMoney(){Setup();Tick(.01);Assert.That(coins.ActiveCoins,Is.EqualTo(7));session.Lose();Tick(5);Assert.That(coins.Wallet.Balance,Is.Zero);session.BeginFan();Tick(5);Assert.That(coins.Wallet.Balance,Is.Zero);session.CompleteFan();session.Lose();session.ShowResults();Tick(5);Assert.That(coins.Wallet.Balance,Is.Zero);yield return null;}
        [UnityTest] public IEnumerator FirstEnableMidSequenceCannotCatchUpMissedCoins(){Setup();coins.enabled=false;Tick(3);coins.enabled=true;Tick(.05);Assert.That(coins.Wallet.Balance,Is.Zero);Assert.That(coins.ActiveCoins,Is.InRange(1,4));Follow(100);Assert.That(coins.Wallet.Balance,Is.InRange(0,4));yield return null;}
    }
}

