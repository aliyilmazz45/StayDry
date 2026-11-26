using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Run;
using StayDry.Health;
using StayDry.Persistence;
using StayDry.Equipment;
using StayDry.Input;
using StayDry.Umbrella;
namespace StayDry.Tests
{
 public sealed class ContinueRuntimeTests
 {
  private GameObject root;private string dir;private RunSessionController session;private RunHealthController health;private PlayerProfileController profile;private RunBoostController boosts;private RunContinueController flow;private UmbrellaController umbrella;
  private static void Wire(object o,string f,object v)=>o.GetType().GetField(f,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,v);
  private void Setup(int gems=3)
  {
   dir=Path.Combine(Path.GetTempPath(),"StayDryS18",Guid.NewGuid().ToString("N"));new ProfileFileRepository(dir).Save(new PlayerProfile{gems=gems});root=new GameObject("ContinueFixture");root.SetActive(false);session=root.AddComponent<RunSessionController>();session.enabled=false;boosts=root.AddComponent<RunBoostController>();profile=root.AddComponent<PlayerProfileController>();health=root.AddComponent<RunHealthController>();var input=root.AddComponent<RunInputRouter>();umbrella=root.AddComponent<UmbrellaController>();flow=root.AddComponent<RunContinueController>();
   Wire(boosts,"session",session);Wire(boosts,"profile",profile);Wire(profile,"session",session);Wire(profile,"boosts",boosts);Wire(profile,"directoryOverride",dir);Wire(health,"session",session);Wire(input,"session",session);Wire(umbrella,"session",session);Wire(umbrella,"input",input);
   Wire(flow,"session",session);Wire(flow,"profile",profile);Wire(flow,"health",health);Wire(flow,"input",input);Wire(flow,"umbrella",umbrella);Wire(flow,"boosts",boosts);Wire(flow,"requireWorldBindings",false);root.SetActive(true);for(int i=0;i<5;i++)boosts.Toggle((BoostKind)i);boosts.StartSelected();session.CompleteEntry();Tick(10);health.ApplyDamage(200);
  }
  private void Tick(double dt)=>typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(session,new object[]{dt});
  [TearDown] public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);if(dir!=null&&Directory.Exists(dir)&&Path.GetFullPath(dir).StartsWith(Path.Combine(Path.GetTempPath(),"StayDryS18")+Path.DirectorySeparatorChar))Directory.Delete(dir,true);}
  [UnityTest] public IEnumerator ContinueDebitsOnceAndRestoresBaseCapacityWithoutRestart()
  {
   Setup();var run=session.Session.RunId;Assert.That(flow.TryContinue(),Is.True);Assert.That(flow.TryContinue(),Is.False);session.BeginFan();Assert.That(profile.Store.Current.gems,Is.EqualTo(2));Tick(1.25);Assert.That(flow.Progress,Is.EqualTo(.5).Within(1e-8));Assert.That(health.State.Capacity,Is.EqualTo(100));Assert.That(health.State.Current,Is.EqualTo(50));Tick(1.25);Assert.That(session.Session.State,Is.EqualTo(RunState.Running));Assert.That(session.Session.RunId,Is.EqualTo(run));Assert.That(session.Session.ActiveSeconds,Is.EqualTo(10));Assert.That(health.State.Current,Is.EqualTo(100));Assert.That(health.State.Wetness01,Is.Zero);Assert.That(umbrella.State.SideProtection,Is.EqualTo(.7).Within(1e-8));for(int i=0;i<5;i++)Assert.That(boosts.Inventory.Count((BoostKind)i),Is.EqualTo(i<3?2:3));Assert.That(new ProfileStore(new ProfileFileRepository(dir)).Current.gems,Is.EqualTo(2));yield return null;
  }
  [UnityTest] public IEnumerator PauseAndDisableFreezeFanWithoutASecondDebit()
  {
   Setup();Assert.That(flow.TryContinue(),Is.True);Tick(1);session.Pause();Tick(50);Assert.That(flow.Progress,Is.EqualTo(.4));flow.enabled=false;flow.enabled=true;Assert.That(profile.Store.Current.gems,Is.EqualTo(2));session.Resume();Tick(1.5);Assert.That(session.Session.State,Is.EqualTo(RunState.Running));Assert.That(session.Session.ActiveSeconds,Is.EqualTo(10));yield return null;
  }
  [UnityTest] public IEnumerator TwoActiveSecondsProtectThenSecondLossGoesToResults()
  {
   Setup();Assert.That(flow.TryContinue(),Is.True);Tick(8);Assert.That(session.Session.ActiveSeconds,Is.EqualTo(10));Assert.That(health.ApplyDamage(100),Is.Zero);Tick(1.9);Assert.That(health.ApplyDamage(100),Is.Zero);Tick(.1);Assert.That(health.ApplyDamage(100),Is.EqualTo(100));Assert.That(session.Session.State,Is.EqualTo(RunState.Results));Assert.That(flow.TryContinue(),Is.False);Assert.That(profile.Store.Current.gems,Is.EqualTo(2));yield return null;
  }
  [UnityTest] public IEnumerator FocusLossFreezesFanUntilExplicitResume()
  {
   Setup();Assert.That(flow.TryContinue(),Is.True);Tick(1.25);session.gameObject.SendMessage("OnApplicationFocus",false,SendMessageOptions.DontRequireReceiver);Tick(30);Assert.That(session.Session.State,Is.EqualTo(RunState.Paused));Assert.That(flow.Progress,Is.EqualTo(.5));Assert.That(session.Session.ActiveSeconds,Is.EqualTo(10));session.Resume();Tick(1.25);Assert.That(session.Session.State,Is.EqualTo(RunState.Running));Assert.That(profile.Store.Current.gems,Is.EqualTo(2));yield return null;
  }
  [UnityTest] public IEnumerator NoGemsCannotStartFanOrRevive()
  {
   Setup(0);Assert.That(flow.TryContinue(),Is.False);session.BeginFan();Assert.That(session.Session.State,Is.EqualTo(RunState.Lost));Assert.That(health.State.Current,Is.Zero);session.ShowResults();Assert.That(session.Session.State,Is.EqualTo(RunState.Results));yield return null;
  }
  private sealed class Fail:IProfileRepository {public PlayerProfile Data;public PlayerProfile Load()=>Data.Clone();public void Save(PlayerProfile p)=>throw new IOException("test full disk");}
  [UnityTest] public IEnumerator DiskFailureNeverSpendsOrLeavesLost()
  {
   Setup();Wire(profile,"store",new ProfileStore(new Fail{Data=profile.Store.Current}));Assert.That(flow.TryContinue(),Is.False);Assert.That(session.Session.State,Is.EqualTo(RunState.Lost));Assert.That(profile.Store.Current.gems,Is.EqualTo(3));Assert.That(health.State.Current,Is.Zero);yield return null;
  }
 }
}
