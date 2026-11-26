using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using StayDry.Equipment;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Umbrella;
using StayDry.Health;
using StayDry.Economy;
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var b=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();var view=UnityEngine.Object.FindAnyObjectByType<BoostPreparationView>();var h=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var um=UnityEngine.Object.FindAnyObjectByType<UmbrellaController>();var coins=UnityEngine.Object.FindAnyObjectByType<RunCoinController>();var keyboard=UnityEngine.Object.FindAnyObjectByType<RunnerKeyboardInput>();var r=UnityEngine.Object.FindAnyObjectByType<RunnerController>();
var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);void Tick(double dt)=>tick.Invoke(s,new object[]{dt});void Check(bool valid,string note){if(!valid)throw new Exception(note);}void Near(double value,double expected,string note)=>Check(Math.Abs(value-expected)<1e-6,note+": "+value);
var so=new SerializedObject(view);UnityEngine.UI.Button Button(string field)=>(UnityEngine.UI.Button)so.FindProperty(field).objectReferenceValue;
UnityEngine.UI.Button Item(int i)=>(UnityEngine.UI.Button)so.FindProperty("boostButtons").GetArrayElementAtIndex(i).objectReferenceValue;
void Click(UnityEngine.UI.Button button){Canvas.ForceUpdateCanvases();var data=new PointerEventData(EventSystem.current){pointerId=1414,button=PointerEventData.InputButton.Left};ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerDownHandler);ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerUpHandler);ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerClickHandler);}
void All(){b.ClearSelection();for(int i=0;i<5;i++)Click(Item(i));Check(b.Selection.Mask==31,"All selected");}
void Stocks(){for(int i=0;i<5;i++)Check(b.Inventory.Count((BoostKind)i)==3,"No S14 consumption");}
int visual=r.Visual.CurrentVisual.GetInstanceID();
try{
 Check(b.IsOpen&&s.Session.State==RunState.Ready,"Cold preparation");Tick(20);Near(s.Session.ActiveSeconds,0,"Ready clock");Check(coins.Wallet.Balance==0,"No menu gold");
 b.Inventory.SetCount(BoostKind.Hat,0);Check(!Item(2).interactable,"Stock0 button");Click(Item(2));Check(!b.Selection.Selected(BoostKind.Hat),"Stock0 rejects click");b.Inventory.SetCount(BoostKind.Hat,3);
 All();Stocks();Click(Button("startButton"));Near(h.State.Capacity,200,"Full capacity");Near(h.State.Current,200,"Full health");Near(um.State.SideProtection,.8,"Protection");Check(!b.IsOpen&&s.Session.State==RunState.Running,"Started");var id=s.Session.RunId;Click(Button("startButton"));Check(s.Session.RunId==id,"Double hidden click");Stocks();Check(r.Visual.CurrentVisual.GetInstanceID()==visual,"Appearance unchanged");
 h.ApplyDamage(20);h.enabled=false;h.enabled=true;Near(h.State.Current,180,"No bonus refill");keyboard.RestartRun();Check(b.IsOpen&&b.Selection.Mask==0&&s.Session.State==RunState.Paused,"Restart opens fresh prep");Tick(20);Near(s.Session.ActiveSeconds,0,"Preparation pause");keyboard.TogglePause();Check(s.Session.State==RunState.Paused,"Space cannot resume behind prep");Click(Item(0));Click(Button("cancelButton"));Check(!b.IsOpen&&s.Session.RunId==id&&s.Session.State==RunState.Running,"Cancel same run");Near(h.State.Current,180,"Cancel no apply");Stocks();
 keyboard.RestartRun();Check(b.Selection.Mask==0,"No previous automatic loadout");Click(Button("startButton"));Near(h.State.Capacity,100,"Free base capacity");Near(um.State.SideProtection,.7,"Base protection");Stocks();
 keyboard.RestartRun();Click(Item(0));b.Inventory.SetCount(BoostKind.Raincoat,0);Check(!Button("startButton").interactable,"Stale selected stock blocks start");var staleId=s.Session.RunId;Click(Button("startButton"));Check(s.Session.RunId==staleId,"Invalid start no new run");Click(Item(0));Check(Button("startButton").interactable,"Deselect unavailable boost");b.Inventory.SetCount(BoostKind.Raincoat,3);All();Stocks();
 return new{fiveTypes=true,zeroStockRejected=true,allMask=b.Selection.Mask,capacity200=true,protection80=true,snapshotImmutable=true,stockPerType=3,noConsumption=true,duplicateStartRejected=true,sameRunCancel=true,bonusNotRefilled=true,base100=true,noAutomaticReselection=true,appearanceUnchanged=true,staleStockBlocksStart=true,menuStopsClockAndGold=true,keyboardPauseGuard=true,finalMenu=b.IsOpen};
}finally{if(!b.IsOpen)s.Pause();}
