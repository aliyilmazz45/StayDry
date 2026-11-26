using System.Threading.Tasks;
using UnityEngine;
using StayDry.Run;
public static class DriveFan
{
 static RunSessionController S=>Object.FindFirstObjectByType<RunSessionController>();
 // Visual preview only: enters the pure Fan state without spending a gem (no profile write).
 public static async Task<string> FanAt(float t)
 {
  var s=S;if(s.Session.State==RunState.Paused)s.Resume();
  if(s.Session.State!=RunState.Fan){s.Lose();bool ok=s.Session.BeginFan();if(!ok)return "beginFan failed state="+s.Session.State;}
  while(s.Session.StateSeconds<t){if(s.Session.State==RunState.Paused)s.Resume();await Task.Yield();}
  UnityEditor.EditorApplication.isPaused=true;var p=Object.FindFirstObjectByType<StayDry.Presentation.CharacterPresentation>();
  var lean=p.Bindings!=null?p.Bindings.transform.GetComponentInChildren<Transform>():null;
  return $"st={s.Session.StateSeconds:0.00} lift={StayDry.Presentation.CharacterPresentation.FanLift(s.Session.StateSeconds):0.000} state={s.Session.State}";
 }
}
