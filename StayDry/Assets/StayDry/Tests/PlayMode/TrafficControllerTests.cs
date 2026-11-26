using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Input;
using StayDry.Umbrella;
using StayDry.Splash;
using StayDry.Traffic;
namespace StayDry.Tests
{
    public sealed class TrafficControllerTests
    {
        private GameObject root;
        private RunSessionController session;
        private RunnerController runner;
        private RunHealthController health;
        private UmbrellaController umbrella;
        private SplashWorldController splash;
        private TrafficController traffic;
        private static void Wire(object target,string field,object value)=>target.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(target,value);
        private T Create<T>(string name,Action<T> configure) where T:Component
        {
            var go=new GameObject(name);go.transform.SetParent(root.transform);go.SetActive(false);var component=go.AddComponent<T>();configure(component);go.SetActive(true);return component;
        }
        private void Setup()
        {
            root=new GameObject("S08Test");session=Create<RunSessionController>("Session",x=>{});runner=Create<RunnerController>("Player",x=>{x.GetComponent<CharacterController>().radius=.22f;});runner.SetSession(session);
            health=Create<RunHealthController>("Health",x=>Wire(x,"session",session));var input=Create<RunInputRouter>("Input",x=>Wire(x,"session",session));umbrella=Create<UmbrellaController>("Umbrella",x=>{Wire(x,"session",session);Wire(x,"input",input);});
            var left=Create<PuddleController>("Left",x=>Wire(x,"centerZ",0d));var right=Create<PuddleController>("Right",x=>{Wire(x,"sourceSide",1);Wire(x,"centerZ",0d);});
            splash=Create<SplashWorldController>("Splash",x=>{Wire(x,"session",session);Wire(x,"runner",runner);Wire(x,"health",health);Wire(x,"umbrella",umbrella);Wire(x,"puddles",new[]{left,right});});
            var template=Create<TrafficVehicleView>("VehicleTemplate",x=>{});template.gameObject.SetActive(false);
            traffic=Create<TrafficController>("Traffic",x=>{Wire(x,"session",session);Wire(x,"runner",runner);Wire(x,"splash",splash);Wire(x,"motorcyclePrefab",template);Wire(x,"carPrefab",template);Wire(x,"minibusPrefab",template);});
            session.BeginRun();session.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);
        }
        private void Step(double dt)
        {
            session.Session.Advance(dt);double active=session.Session.State==RunState.Running?dt:0;var step=new RunStep(session.Session.RunId,session.Session.State,active,active,session.Session.ActiveSeconds);
            typeof(TrafficController).GetMethod("OnStep",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(traffic,new object[]{step});
            typeof(UmbrellaController).GetMethod("OnStep",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(umbrella,new object[]{step});
            typeof(SplashWorldController).GetMethod("OnAfterStep",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(splash,new object[]{step});
        }
        [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator VehicleCanLeaveWhileWaterStillLocksBothRoads()
        {
            Setup();Assert.That(traffic.TrySpawnPattern(TrafficPattern.CarLeft,0),Is.True);Step(4.65);Assert.That(traffic.ActiveVehicleCount,Is.Zero);Assert.That(splash.Waves.Count,Is.EqualTo(1));Assert.That(traffic.State.Roads,Is.EqualTo(RoadMask.Both));Assert.That(traffic.TrySpawnPattern(TrafficPattern.MotorcycleRight,24),Is.False);Step(.1);Assert.That(traffic.State.Roads,Is.EqualTo(RoadMask.None));Assert.That(traffic.TrySpawnPattern(TrafficPattern.MotorcycleRight,24),Is.True);yield return null;
        }
        [UnityTest] public IEnumerator MotorPairProducesTwoDistinctPassesAndOnlyTwoRoadLegalOverlap()
        {
            Setup();Assert.That(traffic.TrySpawnPattern(TrafficPattern.MotorcyclePair,0),Is.True);Assert.That(traffic.ActiveVehicleCount,Is.EqualTo(2));Assert.That(traffic.TrySpawnPattern(TrafficPattern.CarRight,24),Is.False);Step(4.3);Assert.That(splash.EmittedCount,Is.EqualTo(2));Assert.That(health.State.Current,Is.EqualTo(100));Assert.That(traffic.State.Roads,Is.EqualTo(RoadMask.Both));Step(.4);Assert.That(traffic.State.Roads,Is.EqualTo(RoadMask.None));yield return null;
        }
        [UnityTest] public IEnumerator PauseAndSameRunReenableDoNotClearWaterReservation()
        {
            Setup();traffic.TrySpawnPattern(TrafficPattern.CarLeft,0);Step(4.65);session.Pause();Step(1);Assert.That(traffic.State.Now,Is.EqualTo(4.65).Within(.0001));traffic.enabled=false;traffic.enabled=true;Assert.That(traffic.State.Roads,Is.EqualTo(RoadMask.Both));session.Resume();Step(.1);Assert.That(traffic.State.Roads,Is.EqualTo(RoadMask.None));yield return null;
        }
        [UnityTest] public IEnumerator DisablingCancelsUnseenVehiclesWithoutRetroactiveSplash()
        {
            Setup();Assert.That(traffic.TrySpawnPattern(TrafficPattern.MinibusLeft,0),Is.True);Step(1);traffic.enabled=false;Step(10);traffic.enabled=true;Assert.That(traffic.ActiveVehicleCount,Is.Zero);Assert.That(splash.EmittedCount,Is.Zero);Assert.That(traffic.State.Roads,Is.EqualTo(RoadMask.None));yield return null;
        }
        [UnityTest] public IEnumerator MissedNewRunClearsTrafficViewsTokensAndCounters()
        {
            Setup();traffic.TrySpawnPattern(TrafficPattern.CarLeft,0);var id=traffic.RunId;traffic.enabled=false;session.RestartRun();session.CompleteEntry();traffic.enabled=true;Assert.That(traffic.RunId,Is.Not.EqualTo(id));Assert.That(traffic.RunId,Is.EqualTo(session.Session.RunId));Assert.That(traffic.SpawnedGroups,Is.Zero);Assert.That(traffic.State.Count,Is.Zero);Assert.That(traffic.ActiveVehicleCount,Is.Zero);yield return null;
        }
        [UnityTest] public IEnumerator FastVehicleDoesNotSkipPuddleAndUnsafeWarningRequestIsRejected()
        {
            Setup();Assert.That(traffic.TrySpawnPattern(TrafficPattern.CarLeft,0,.5),Is.False);Assert.That(traffic.TrySpawnPattern(TrafficPattern.CarLeft,-100,4),Is.False);Wire(traffic,"carSpeed",100d);Assert.That(traffic.TrySpawnPattern(TrafficPattern.CarLeft,0),Is.True);Step(5);Assert.That(splash.EmittedCount,Is.EqualTo(1));Assert.That(health.State.Current,Is.EqualTo(90).Within(.001));Assert.That(traffic.ActiveVehicleCount,Is.Zero);yield return null;
        }
    }
}
