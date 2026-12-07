using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Run;
using StayDry.Runner;
using StayDry.World;
using StayDry.Traffic;
using StayDry.Splash;
using StayDry.Health;
using StayDry.Input;
using StayDry.Umbrella;
namespace StayDry.Tests
{
    public sealed class EncounterRuntimeTests
    {
        private GameObject root;
        private RunSessionController session;
        private RunnerController runner;
        private EndlessWorldController world;
        private TrafficController traffic;
        private SplashWorldController splash;
        private EncounterDirectorController source;
        private EncounterWarningView warning;
        private static void Wire(object obj,string field,object value)=>obj.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(obj,value);
        private T Create<T>(string name,Action<T> configure) where T:Component
        {
            var go=new GameObject(name);go.transform.SetParent(root.transform);go.SetActive(false);var c=go.AddComponent<T>();configure(c);go.SetActive(true);return c;
        }
        private void Setup()
        {
            root=new GameObject("S10Test");session=Create<RunSessionController>("Clock",x=>{});session.enabled=false;
            runner=Create<RunnerController>("Runner",x=>{});runner.SetSession(session);
            var capsule=runner.GetComponent<CharacterController>();capsule.radius=.22f;capsule.height=1.9f;capsule.center=new Vector3(0,.95f,0);
            var health=Create<RunHealthController>("Health",x=>Wire(x,"session",session));health.enabled=false;
            var input=Create<RunInputRouter>("Input",x=>Wire(x,"session",session));var umbrella=Create<UmbrellaController>("Umbrella",x=>{Wire(x,"session",session);Wire(x,"input",input);});
            splash=Create<SplashWorldController>("Water",x=>{Wire(x,"session",session);Wire(x,"runner",runner);Wire(x,"health",health);Wire(x,"umbrella",umbrella);Wire(x,"puddles",Array.Empty<PuddleController>());});
            var road=Create<StreetSegment>("RoadTemplate",x=>{var a=new GameObject("Entry").transform;a.SetParent(x.transform);var b=new GameObject("Exit").transform;b.SetParent(x.transform);b.localPosition=Vector3.forward*4;Wire(x,"entry",a);Wire(x,"exit",b);var c=x.gameObject.AddComponent<BoxCollider>();c.center=new Vector3(0,-.2f,2);c.size=new Vector3(14,.4f,4);});road.gameObject.SetActive(false);
            var env=new GameObject("EnvTemplate");env.transform.SetParent(root.transform);env.SetActive(false);var p=Create<PuddleController>("PuddleTemplate",x=>{});p.gameObject.SetActive(false);
            world=Create<EndlessWorldController>("World",x=>{Wire(x,"session",session);Wire(x,"runner",runner);Wire(x,"splash",splash);Wire(x,"roadPrefab",road);Wire(x,"environmentPrefab",env);Wire(x,"puddlePrefab",p);});
            var vehicle=Create<TrafficVehicleView>("VehicleTemplate",x=>{});vehicle.gameObject.SetActive(false);
            traffic=Create<TrafficController>("Traffic",x=>{Wire(x,"session",session);Wire(x,"runner",runner);Wire(x,"splash",splash);Wire(x,"terrain",world);Wire(x,"motorcyclePrefab",vehicle);Wire(x,"carPrefab",vehicle);Wire(x,"minibusPrefab",vehicle);});
            var canvas=new GameObject("Canvas",typeof(RectTransform),typeof(Canvas));canvas.transform.SetParent(root.transform);canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var panel=new GameObject("Warning",typeof(RectTransform),typeof(CanvasGroup),typeof(UnityEngine.UI.Text));panel.transform.SetParent(canvas.transform,false);var rect=(RectTransform)panel.transform;rect.anchorMin=new Vector2(.1f,.65f);rect.anchorMax=new Vector2(.9f,.75f);rect.offsetMin=rect.offsetMax=Vector2.zero;
            panel.GetComponent<UnityEngine.UI.Text>().font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");warning=panel.AddComponent<EncounterWarningView>();Wire(warning,"session",session);Wire(warning,"text",panel.GetComponent<UnityEngine.UI.Text>());Wire(warning,"panel",panel.GetComponent<CanvasGroup>());Canvas.ForceUpdateCanvases();
            source=Create<EncounterDirectorController>("Director",x=>{Wire(x,"session",session);Wire(x,"runner",runner);Wire(x,"world",world);Wire(x,"traffic",traffic);Wire(x,"warning",warning);});
            session.BeginRun();session.CompleteEntry();
        }
        private void Step(double seconds)
        {
            var advance=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);for(int i=0;i<Math.Round(seconds/.05);i++)advance.Invoke(session,new object[]{.05});
        }
        [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
        [UnityTest] public IEnumerator S11RampPreservesExactEncounterAlignmentAndPauseResumeSpeed()
        {
            Setup();Wire(runner,"useSpeedRamp",true);Wire(runner,"allowLongitudinalInput",false);Wire(traffic,"useSpeedRamp",true);Wire(splash,"waveSpeed",12d);Wire(world,"ahead",210d);session.RestartRun();session.CompleteEntry();
            int emitted=0;double maxError=0;splash.WaveEmitted+=wave=>{emitted++;maxError=Math.Max(maxError,Math.Abs(wave.CenterZ-StayDry.Run.RunSpeedProfiles.Player.Distance(0,wave.EmittedAt)));};
            Step(210);Assert.That(emitted,Is.GreaterThan(10));Assert.That(maxError,Is.LessThan(.0001));Assert.That(runner.Motion.ForwardSpeed,Is.EqualTo(StayDry.Run.RunSpeedProfiles.Player.Maximum));Assert.That(runner.Motion.BaselineDistance,Is.EqualTo(StayDry.Run.RunSpeedProfiles.Player.Distance(0,210)).Within(.00001));
            session.Pause();double time=session.Session.ActiveSeconds,distance=runner.Motion.Distance;Step(10);Assert.That(session.Session.ActiveSeconds,Is.EqualTo(time));Assert.That(runner.Motion.Distance,Is.EqualTo(distance));session.Resume();Step(.1);Assert.That(runner.Motion.ForwardSpeed,Is.EqualTo(StayDry.Run.RunSpeedProfiles.Player.Maximum));
            runner.SetMoveInput(Vector2.down);Step(.5);Assert.That(runner.Motion.Offset,Is.Zero);
            session.Lose();session.BeginFan();double fanTime=session.Session.ActiveSeconds;Step(10);Assert.That(session.Session.ActiveSeconds,Is.EqualTo(fanTime));session.CompleteFan();Step(.1);Assert.That(runner.Motion.ForwardSpeed,Is.EqualTo(StayDry.Run.RunSpeedProfiles.Player.Maximum));
            session.RestartRun();Assert.That(runner.Motion.ForwardSpeed,Is.EqualTo(StayDry.Run.RunSpeedProfiles.Player.Start));yield return null;
        }
        [UnityTest] public IEnumerator PipelinedTwoLaneTrafficShowsConsecutivePuddlesAndAmbientOuterCars()
        {
            Setup();
            Wire(runner,"useSpeedRamp",true);Wire(runner,"allowLongitudinalInput",false);
            Wire(traffic,"useSpeedRamp",true);Wire(traffic,"edgeAligned",true);Wire(traffic,"compensateWaterFlight",true);
            Wire(traffic,"allowPipelinedTraffic",true);Wire(traffic,"ambientOuterTraffic",true);
            Wire(splash,"waveSpeed",12d);Wire(world,"behind",28d);Wire(world,"ahead",210d);
            session.RestartRun();session.CompleteEntry();
            int maxSimultaneousPlans=0,maxSimultaneousPuddles=0,ambientSeen=0;
            bool sawOuterMinibusPuddle=false;
            for(int i=0;i<1600;i++) // 80 active seconds
            {
                Step(.05);
                if(source.ActivePlans.Count>maxSimultaneousPlans)maxSimultaneousPlans=source.ActivePlans.Count;
                if(world.ActivePuddles>maxSimultaneousPuddles)maxSimultaneousPuddles=world.ActivePuddles;
                if(traffic.ActiveAmbientCount>0)ambientSeen++;
                if(world.HasEncounterPuddleInLane(-1,1)||world.HasEncounterPuddleInLane(1,1))sawOuterMinibusPuddle=true;
                if(source.Director.IsQuiet(session.Session.ActiveSeconds))
                {
                    Assert.That(traffic.ActiveVehicleCount,Is.Zero);
                    Assert.That(splash.Waves.Count,Is.Zero);
                }
            }
            Assert.That(maxSimultaneousPlans,Is.GreaterThanOrEqualTo(2),"player must see 2+ consecutive encounters simultaneously");
            Assert.That(maxSimultaneousPuddles,Is.GreaterThanOrEqualTo(2),"player must see 2+ puddles ahead simultaneously");
            Assert.That(ambientSeen,Is.GreaterThan(20),"outer lane must carry non-splashing ambient traffic");
            Assert.That(sawOuterMinibusPuddle,Is.True,"minibuses must spawn puddles in the outer lane (RoadLane=1)");
            Assert.That(source.Director.AcceptedCount,Is.GreaterThan(22),"arcade traffic density must escalate substantially over 80s");
            yield return null;
        }
        [UnityTest] public IEnumerator RealClockProducesTrafficAndKeepsQuietWindowsEmpty()
        {
            Setup();int quietChecks=0;for(int i=0;i<2000;i++){Step(.05);if(source.Director.IsQuiet(session.Session.ActiveSeconds)){Assert.That(traffic.ActiveVehicleCount,Is.Zero);Assert.That(splash.Waves.Count,Is.Zero);quietChecks++;}}
            Assert.That(source.Director.AcceptedCount,Is.GreaterThan(6));Assert.That(quietChecks,Is.GreaterThan(100));Assert.That(source.RetainedDecisionCount,Is.LessThanOrEqualTo(64));Assert.That(world.CreatedPuddles,Is.LessThanOrEqualTo(24));Assert.That(traffic.RememberedRuntimeTokens,Is.Zero);yield return null;
        }
        [UnityTest] public IEnumerator MissingVisibleWarningCannotSpawnAndLossOfWarningPausesActiveThreat()
        {
            Setup();warning.enabled=false;Step(20);Assert.That(traffic.SpawnedGroups,Is.Zero);Assert.That(source.Director.AcceptedCount,Is.Zero);
            warning.enabled=true;Step(1.5);Assert.That(traffic.SpawnedGroups,Is.GreaterThan(0));warning.enabled=false;Step(.05);Assert.That(session.Session.State,Is.EqualTo(RunState.Paused));yield return null;
        }
        [UnityTest] public IEnumerator PauseAndSameRunEnablePreserveScheduleButMissedNewRunResetsIt()
        {
            Setup();Step(10);var director=source.Director;int accepted=director.AcceptedCount;double due=director.NextAttemptAt;session.Pause();Step(5);Assert.That(source.Director.AcceptedCount,Is.EqualTo(accepted));Assert.That(source.Director.NextAttemptAt,Is.EqualTo(due));
            source.enabled=false;source.enabled=true;Assert.That(source.Director,Is.SameAs(director));
            source.enabled=false;session.RestartRun();source.enabled=true;Assert.That(source.Director,Is.Not.SameAs(director));Assert.That(source.Director.AcceptedCount,Is.Zero);yield return null;
        }
        [UnityTest] public IEnumerator LateFrameUsesCurrentBaselineWithoutBurstingPastSpawns()
        {
            Setup();typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{20d});Assert.That(source.Director.AcceptedCount,Is.EqualTo(1));Assert.That(source.LastPlan.SpawnAt,Is.EqualTo(20));Assert.That(source.LastPlan.CrossingZ,Is.EqualTo(60+3*StayDry.Traffic.EncounterDirector.LeadBase).Within(.001));yield return null;
        }
        [UnityTest] public IEnumerator TransparentWarningAncestorOrTextCannotAuthorizeTraffic()
        {
            Setup();var canvas=warning.GetComponentInParent<Canvas>();var group=canvas.gameObject.AddComponent<CanvasGroup>();group.alpha=0;Step(20);Assert.That(traffic.SpawnedGroups,Is.Zero);
            group.alpha=1;var label=warning.GetComponent<UnityEngine.UI.Text>();label.color=new Color(1,1,1,0);Step(1);Assert.That(traffic.SpawnedGroups,Is.Zero);label.color=Color.white;Step(1.5);Assert.That(traffic.SpawnedGroups,Is.GreaterThan(0));yield return null;
        }
        [UnityTest] public IEnumerator LostWarningPausesBeforeMovementTrafficAndDamageConsumers()
        {
            Setup();while(source.LastPlan==null)Step(.05);warning.enabled=false;RunState observed=RunState.Running;session.Stepped+=step=>observed=session.Session.State;Step(.05);Assert.That(observed,Is.EqualTo(RunState.Paused));yield return null;
        }
        [UnityTest] public IEnumerator WarningLossFreezesClockAndCannotSkipSweepOnResumeAfterDelayedFrame()
        {
            Setup();while(source.LastPlan==null)Step(.05);double time=session.Session.ActiveSeconds,distance=runner.Motion.Distance;warning.enabled=false;
            typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{10d});
            Assert.That(session.Session.State,Is.EqualTo(RunState.Paused));Assert.That(session.Session.ActiveSeconds,Is.EqualTo(time));Assert.That(runner.Motion.Distance,Is.EqualTo(distance));
            warning.enabled=true;session.Resume();Step(4.6);Assert.That(splash.EmittedCount,Is.GreaterThan(0));yield return null;
        }
    }
}
