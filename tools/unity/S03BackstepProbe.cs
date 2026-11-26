using System;
using UnityEngine;
using UnityEditor;
using StayDry.Run;
using StayDry.Runner;
var runner=UnityEngine.Object.FindAnyObjectByType<RunnerController>();var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();
var keyboard=UnityEngine.Object.FindAnyObjectByType<RunnerKeyboardInput>();keyboard.enabled=false;
session.Resume();var start=runner.transform.position.z;double elapsed=0;float minimum=start;
SessionState.SetFloat("S03.BackStart",start);SessionState.SetFloat("S03.ScoreBefore",(float)runner.Motion.FurthestDistance);
Action<RunStep> handler=null;
handler=step=>
{
 if(step.ActiveDeltaSeconds<=0)return;
 elapsed+=step.ActiveDeltaSeconds;minimum=Mathf.Min(minimum,runner.transform.position.z);
 if(elapsed>=.4)
 {
  SessionState.SetFloat("S03.BackMinimum",minimum);SessionState.SetFloat("S03.BackEnd",runner.transform.position.z);SessionState.SetFloat("S03.ScoreAfter",(float)runner.Motion.FurthestDistance);SessionState.SetFloat("S03.BackOffset",(float)runner.Motion.Offset);
  runner.SetMoveInput(Vector2.zero);session.Pause();session.Stepped-=handler;
 }
};
session.Stepped+=handler;runner.SetMoveInput(new Vector2(0,-1));return new{start,score=runner.Motion.FurthestDistance};
