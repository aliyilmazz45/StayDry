using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Equipment;
using StayDry.Presentation;
using StayDry.Input;
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var b=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var r=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var c=UnityEngine.Object.FindAnyObjectByType<CharacterPresentation>();var h=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var input=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var entry=UnityEngine.Object.FindAnyObjectByType<RunEntryController>();var root=r.Visual.Root;var camera=r.CameraTarget;var pivot=r.UmbrellaPivot;var body=r.GetComponent<CharacterController>();var radius=body.radius;var height=body.height;var centre=body.center;
void Check(bool ok,string message){if(!ok)throw new Exception(message);}void Tick(double dt)=>typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(s,new object[]{dt});void Grip()=>typeof(CharacterPresentation).GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(c,null);
float maxGrip=0,minRunAngle=1000;var result=new System.Collections.Generic.List<string>();
for(int mask=0;mask<8;mask++)
{
 if(s.Session.CanCancelEntry)entry.Cancel();b.OpenPreparation();b.ClearSelection();for(int i=0;i<3;i++)if((mask&(1<<i))!=0)b.Toggle((BoostKind)i);if(mask==7){b.Toggle(BoostKind.UmbrellaProtection);b.Toggle(BoostKind.UmbrellaCooldown);}Check(b.StartSelected(),"Gear start");Check(c.GearMask==mask&&c.CurrentPose==CharacterPose.DoorExit,"Gear snapshot and entry pose");entry.Skip();input.SetKeyboardInput(Vector2.zero,0);Tick(.2);Grip();Check(c.CurrentPose==CharacterPose.Run&&c.Bindings!=null,"Run clip bound");var leg=c.Bindings.GetComponentsInChildren<SkinnedMeshRenderer>(true).SelectMany(x=>x.bones).First(t=>t!=null&&t.name=="UpperLeg.L");var first=leg.localRotation;Tick(.2);Grip();float angle=Quaternion.Angle(first,leg.localRotation);minRunAngle=Mathf.Min(minRunAngle,angle);Check(angle>1,"Leg must animate");maxGrip=Mathf.Max(maxGrip,c.GripError);Check(c.GripError<.04,"Hand contact");s.Pause();var frozen=leg.localRotation;Tick(10);Check(Quaternion.Angle(frozen,leg.localRotation)<.01,"Pause freezes real rig");Check(r.Visual.Root==root&&r.CameraTarget==camera&&r.UmbrellaPivot==pivot&&body.radius==radius&&body.height==height&&body.center==centre,"Stable movement/anchors/collision");double expected=100+((mask&1)!=0?50:0)+((mask&2)!=0?30:0)+((mask&4)!=0?20:0);Check(h.State.Capacity==expected,"Only gear snapshot changes stats");result.Add(mask+":"+r.Visual.CurrentVisual.name+":"+c.CurrentPose);
}
s.Resume();input.SetKeyboardInput(Vector2.zero,0);Tick(.01);Check(input.RequestLaneStep(-1),"Swipe request");Tick(.1);Check(c.CurrentPose==CharacterPose.StepLeft,"Left clip");Tick(.3);var worn=r.Visual.CurrentVisual;b.OpenPreparation();b.Toggle(BoostKind.Raincoat);Check(r.Visual.CurrentVisual==worn&&c.GearMask==7,"Paused preview cannot change active outfit");b.CancelPreparation();s.Resume();h.ApplyDamage(20);Tick(.01);Check(c.CurrentPose==CharacterPose.WetReaction,"Splash reaction");Tick(.4);Check(c.CurrentPose==CharacterPose.Run,"Reaction ends on active clock");s.Pause();Grip();return new{outfits=8,records=result.ToArray(),minimumRunBoneAngle=minRunAngle,maximumGripError=maxGrip,pausedRigFrozen=true,leftStep=true,wetReaction=true,activeOutfitImmutable=true,stableRootCameraPivotCollider=true,fullCapacity=h.State.Capacity,currentHealth=h.State.Current,gear=c.GearMask,model=r.Visual.CurrentVisual.name};
