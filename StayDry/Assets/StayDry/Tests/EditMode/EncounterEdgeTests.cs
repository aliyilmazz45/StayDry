using System;
using NUnit.Framework;
using StayDry.Traffic;
using StayDry.Run;
namespace StayDry.Tests
{
 public sealed class EncounterEdgeTests
 {
  [TestCase(TrafficPattern.MotorcycleLeft,1.04)][TestCase(TrafficPattern.CarRight,1.83)][TestCase(TrafficPattern.MinibusLeft,2.31)]
  public void FrontBumperAndPlayerEnterOppositePuddleEdgesTogether(TrafficPattern pattern,double offset)
  {
   var curve=RunSpeedProfiles.Vehicle(TrafficRules.Kind(pattern));var p=new EncounterPlan(1,pattern,60,200,curve.Value(60),4,speedCurve:curve,waveSpeed:8,edgeAligned:true);
   Assert.That(p.FrontOffset,Is.EqualTo(offset));double atWave=p.StartZ-curve.Distance(60,64);Assert.That(atWave-offset,Is.EqualTo(p.CrossingZ+1.5).Within(1e-8));
  }
  [Test] public void ProductionTrafficSourceUsesEdgeContact(){var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/StayDry/Prefabs/TrafficRoot.prefab");Assert.That(prefab.GetComponent<TrafficController>().EdgeAligned,Is.True);}
  [Test] public void DirectorPredictsPlayerAtNearEdgeRatherThanCentre()
  {
   var d=new EncounterDirector(20261122);var k=new EncounterKinematics{RampedSpeeds=true,WaveSpeed=8,EdgeAligned=true};double now=d.NextAttemptAt;Assert.That(d.TryPlan(now,0,k,out var plan),Is.True);Assert.That(plan.CrossingZ-1.5,Is.EqualTo(k.PredictPlayerDistance(now,EncounterDirector.LeadBase)).Within(1e-8));
  }
 }
}
