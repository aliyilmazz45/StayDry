using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Input;
using StayDry.Economy;
using StayDry.Health;
using StayDry.Presentation;
if(!Application.isPlaying)throw new Exception("Play required");
var s=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();var r=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var c=UnityEngine.Object.FindAnyObjectByType<RunCoinController>();var input=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var h=UnityEngine.Object.FindAnyObjectByType<RunHealthController>();var hud=UnityEngine.Object.FindAnyObjectByType<HealthHudView>();var camera=UnityEngine.Object.FindAnyObjectByType<RunnerCamera>();var tick=typeof(RunSessionController).GetMethod("AdvanceFrame",BindingFlags.Instance|BindingFlags.NonPublic);
void Check(bool v,string note){if(!v)throw new Exception(note);}
void Step(double dt)=>tick.Invoke(s,new object[]{dt});
void Start(){s.RestartRun();s.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);Step(.01);}
void Follow(int count){for(int i=0;i<count;i++){var seq=c.CurrentSequence;if(seq!=null){if(r.Motion.TargetLane<seq.Lane)input.RequestLaneStep(1);if(r.Motion.TargetLane>seq.Lane)input.RequestLaneStep(-1);}Step(.05);}}
string Text(string f)=>(new SerializedObject(hud).FindProperty(f).objectReferenceValue as UnityEngine.UI.Text).text;
try{
 Start();Check(c.ActiveCoins==7,"Seven visible pickups");var pickup=UnityEngine.Object.FindObjectsByType<CoinPickupView>(FindObjectsSortMode.None).First();var slot=pickup.Visual;long id=c.CurrentSequence.Id;var pose=pickup.transform;slot.Replace(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDryArt_v01/Prefabs/IT01_Coin.prefab"));Check(pickup.transform==pose&&c.CurrentSequence.Id==id&&c.Wallet.Balance==0,"Visual swap must not change identity");
 Follow(110);Check(c.Wallet.Balance==7&&c.ActiveCoins==0,"Collect seven once");Check(!c.Wallet.TryCollect(s.Session.RunId,id,0)&&c.Wallet.Balance==7,"Duplicate replay");Check(Text("coinText")=="ALTIN 7","Coin HUD");double distance=r.Motion.FurthestDistance;Check(distance>16&&distance!=c.Wallet.Balance,"Separate score");
 s.Pause();double paused=s.Session.ActiveSeconds;Step(10);Check(s.Session.ActiveSeconds==paused&&c.Wallet.Balance==7,"Pause");s.Resume();c.enabled=false;Step(10);c.enabled=true;Check(c.Wallet.Balance==7,"Same run preserve");
 s.Lose();Check(Text("lossBody").Contains("Altın: 7"),"Lost summary");s.ShowResults();Check(Text("lossBody").Contains("Altın: 7"),"Results summary");
 c.enabled=false;s.RestartRun();c.enabled=true;Check(c.Wallet.Balance==0,"Missed new run reset");
 Start();Follow(55);long capturedCoins=c.Wallet.Balance;Check(capturedCoins>0&&capturedCoins<7,"Partial line capture");Check(h.State.Current==100,"Intro rewards safe");s.Pause();camera.Snap();
 return new{collected=7,duplicateRejected=true,scoreSeparate=true,distance,hud="ALTIN 7",lostAndResultsGold=7,sameRunPreserved=true,newRunReset=true,visualSwap=true,capturedCoins,active=c.ActiveCoins,created=c.CreatedCoins,health=h.State.Current,bar="lower right",method="Saved RunLoop, same movement/input owner and shared frame kernel"};
}finally{s.Pause();}
