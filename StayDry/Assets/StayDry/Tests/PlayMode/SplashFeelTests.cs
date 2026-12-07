using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Run;
using StayDry.Splash;
namespace StayDry.Tests
{
 public class SplashFeelTests
 {
  GameObject root;static void Wire(object o,string f,object v)=>o.GetType().GetField(f,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,v);
  [TearDown]public void Cleanup(){if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
  SplashWaveView Setup(out RunSessionController session,out Transform shape)
  {
   root=new GameObject("SplashFeel");session=root.AddComponent<RunSessionController>();var w=root.AddComponent<SplashWorldController>();Wire(w,"session",session);var child=new GameObject("View");child.transform.SetParent(root.transform);var view=child.AddComponent<SplashWaveView>();shape=new GameObject("Shape").transform;shape.SetParent(child.transform);Wire(view,"shapeRoot",shape);var fragments=new Transform[12];for(int i=0;i<12;i++){fragments[i]=new GameObject("Drop").transform;fragments[i].SetParent(shape);}Wire(view,"fragments",fragments);view.Initialize(new SplashWave("motor",VehicleKind.Motorcycle,-1,0,1.5,0,8),w);session.Session.RestartRun();session.Session.CompleteEntry();return view;
  }
  static void Render(SplashWaveView v)=>typeof(SplashWaveView).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(v,null);
  [UnityTest]public IEnumerator MotorAftermathRemainsVisibleAfterDamageWindow(){var v=Setup(out var s,out var shape);s.Session.Advance(.45);Render(v);Assert.That(shape.gameObject.activeSelf,Is.True,"Readable airborne/falling water must outlive .2125s damage");yield return null;}
  [UnityTest]public IEnumerator FinalDropletsShrinkBeforeRelease(){var v=Setup(out var s,out var shape);s.Session.Advance(.35);Render(v);float before=shape.GetChild(0).localScale.magnitude;s.Session.Advance(.50);Render(v);Assert.That(shape.GetChild(0).localScale.magnitude,Is.LessThan(before*.8f));yield return null;}
  // 2026-11-26b user report: the arc must not visually carry water past the physical reach (SplashRules lane table).
  [UnityTest]public IEnumerator DropletsNeverLandBeyondThePhysicalReach(){var v=Setup(out var s,out var shape);double reach=SplashRules.LaneWidth;for(int k=0;k<40;k++){s.Session.Advance(.03);Render(v);if(!shape.gameObject.activeSelf)break;for(int i=0;i<shape.childCount;i++){var drop=shape.GetChild(i);if(drop.name!="Drop")continue;Assert.That(drop.localPosition.x*1,Is.LessThanOrEqualTo(reach+.01),"motorcycle water stays inside the first lane");}}yield return null;}
  [UnityTest]public IEnumerator OuterLaneMinibusArcNeverOvershootsIntoSafeFarLane()
  {
   root=new GameObject("MinibusFeel");var s=root.AddComponent<RunSessionController>();var w=root.AddComponent<SplashWorldController>();Wire(w,"session",s);var child=new GameObject("View");child.transform.SetParent(root.transform);var view=child.AddComponent<SplashWaveView>();var shape=new GameObject("Shape").transform;shape.SetParent(child.transform);Wire(view,"shapeRoot",shape);var fragments=new Transform[12];for(int i=0;i<12;i++){fragments[i]=new GameObject("Drop").transform;fragments[i].SetParent(shape);}Wire(view,"fragments",fragments);view.Initialize(new SplashWave("bus",VehicleKind.Minibus,-1,0,1.5,0,12),w);s.Session.RestartRun();s.Session.CompleteEntry();
   double reach=SplashRules.WalkwayReach(VehicleKind.Minibus);
   Assert.That(reach,Is.EqualTo(2*SplashRules.LaneWidth));
   for(int k=0;k<40;k++){s.Session.Advance(.03);Render(view);if(!shape.gameObject.activeSelf)break;for(int i=0;i<shape.childCount;i++){var drop=shape.GetChild(i);if(drop.name!="Drop")continue;Assert.That(drop.localPosition.x,Is.LessThanOrEqualTo(reach+.01),"outer-lane minibus water must stop before the safe far walking lane");}}
   yield return null;
  }
  [UnityTest]public IEnumerator PauseAndPoolResetCannotAdvanceOrLeakBurst(){var v=Setup(out var s,out var shape);s.Session.Advance(.15);Render(v);var p=shape.GetChild(0).position;s.Session.Pause();s.Session.Advance(2);Render(v);Assert.That(shape.GetChild(0).position,Is.EqualTo(p));v.ResetForPool();Assert.That(shape.gameObject.activeSelf,Is.False);yield return null;}
 }
}
