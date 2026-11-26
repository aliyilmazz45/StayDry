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
using StayDry.World;
namespace StayDry.Tests
{
    public sealed class StreamingWorldTests
    {
        private GameObject root;
        private RunSessionController session;
        private RunnerController runner;
        private RunHealthController health;
        private UmbrellaController umbrella;
        private SplashWorldController splash;
        private EndlessWorldController stream;
        private static void Wire(object obj,string field,object value)=>obj.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(obj,value);
        private T Create<T>(string name,Action<T> configure) where T:Component
        {
            var go=new GameObject(name);go.transform.SetParent(root.transform);go.SetActive(false);var c=go.AddComponent<T>();configure(c);go.SetActive(true);return c;
        }
        private void Setup()
        {
            root=new GameObject("S09Test");session=Create<RunSessionController>("Session",x=>{});runner=Create<RunnerController>("Runner",x=>{});runner.SetSession(session);
            health=Create<RunHealthController>("Health",x=>Wire(x,"session",session));var input=Create<RunInputRouter>("Input",x=>Wire(x,"session",session));umbrella=Create<UmbrellaController>("Umbrella",x=>{Wire(x,"session",session);Wire(x,"input",input);});
            splash=Create<SplashWorldController>("Splash",x=>{Wire(x,"session",session);Wire(x,"runner",runner);Wire(x,"health",health);Wire(x,"umbrella",umbrella);Wire(x,"puddles",Array.Empty<PuddleController>());});
            var road=Create<StreetSegment>("RoadTemplate",x=>{var a=new GameObject("Entry").transform;a.SetParent(x.transform);var b=new GameObject("Exit").transform;b.SetParent(x.transform);b.localPosition=Vector3.forward*4;Wire(x,"entry",a);Wire(x,"exit",b);var floor=x.gameObject.AddComponent<BoxCollider>();floor.center=new Vector3(0,-.2f,2);floor.size=new Vector3(14,.4f,4);});road.gameObject.SetActive(false);
            var env=new GameObject("EnvironmentTemplate");env.transform.SetParent(root.transform);env.SetActive(false);var p=Create<PuddleController>("PuddleTemplate",x=>{});p.gameObject.SetActive(false);
            stream=Create<EndlessWorldController>("Stream",x=>{Wire(x,"session",session);Wire(x,"runner",runner);Wire(x,"roadPrefab",road);Wire(x,"environmentPrefab",env);Wire(x,"puddlePrefab",p);Wire(x,"splash",splash);});
            session.BeginRun();session.CompleteEntry();
        }
        [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator FirstRentFromActiveSourceDoesNotEnableBeforeConfiguration()
        {
            root=new GameObject("PoolLifecycleTest");var prefab=new GameObject("ActiveSource");prefab.transform.SetParent(root.transform);prefab.AddComponent<PoolActivationProbe>();PoolActivationProbe.Enables=0;
            using(var pool=new PrefabPool(root.transform,1))
            {
                Assert.That(pool.TryRent(prefab,out var item),Is.True);Assert.That(item.activeSelf,Is.False);Assert.That(PoolActivationProbe.Enables,Is.Zero);
                item.name="Configured";item.SetActive(true);Assert.That(PoolActivationProbe.Enables,Is.EqualTo(1));pool.Return(item);
                Assert.That(pool.TryRent(prefab,out var reused),Is.True);Assert.That(reused,Is.SameAs(item));Assert.That(PoolActivationProbe.Enables,Is.EqualTo(1));reused.SetActive(true);Assert.That(PoolActivationProbe.Enables,Is.EqualTo(2));
            }
            yield return null;
        }
        [UnityTest] public IEnumerator StreamingAcrossThousandsOfSegmentsReusesBoundedRoadAndPuddleObjects()
        {
            Setup();for(int i=0;i<1000;i++)stream.EnsureWindowAt(i*12+.1);Assert.That(stream.ActiveRoads,Is.InRange(50,51));Assert.That(stream.CreatedRoads,Is.LessThanOrEqualTo(64));Assert.That(stream.ActivePuddles,Is.GreaterThan(0));Assert.That(stream.CreatedPuddles,Is.LessThanOrEqualTo(24));yield return null;
        }
        [UnityTest] public IEnumerator DynamicPuddleCannotBeReconfiguredOrReleasedWhileItsWaveIsActive()
        {
            Setup();var p=Create<PuddleController>("Dynamic",x=>{});p.Configure("dynamic",-1,0,splash);Assert.That(splash.RegisterPuddle(p),Is.True);session.Session.Advance(.1);Assert.That(splash.SubmitVehicleSweep(session.Session.RunId,"pass",VehicleKind.Car,-1,10,-10,0,.1),Is.True);Assert.That(splash.UnregisterPuddle(p),Is.False);Assert.Throws<InvalidOperationException>(()=>p.Configure("other",-1,20,splash));yield return null;
        }
        [UnityTest] public IEnumerator ClosedRegisteredPassCannotReplayEvenAfterDedupHistoryIsReleased()
        {
            Setup();var p=Create<PuddleController>("Dynamic",x=>{});p.Configure("dynamic",-1,0,splash);splash.RegisterPuddle(p);splash.BindTrafficOwner(session);Assert.That(splash.RegisterTrafficPass(session,"pass"),Is.True);session.Session.Advance(.1);Assert.That(splash.SubmitVehicleSweep(session.Session.RunId,"pass",VehicleKind.Car,-1,10,-10,0,.1),Is.True);Assert.That(p.Definition.SeenPassCount,Is.EqualTo(1));Assert.That(splash.CloseTrafficPass(session,"pass"),Is.True);Assert.That(p.Definition.SeenPassCount,Is.Zero);Assert.That(splash.SubmitVehicleSweep(session.Session.RunId,"pass",VehicleKind.Car,-1,10,-10,0,.1),Is.False);yield return null;
        }
    }
}
