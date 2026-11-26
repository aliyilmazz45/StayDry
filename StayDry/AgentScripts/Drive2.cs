using System.Threading.Tasks;
using UnityEngine;
using StayDry.Run;
using StayDry.Equipment;
public static class Drive2
{
    static RunSessionController S => Object.FindFirstObjectByType<RunSessionController>();
    public static string OpenPrep() { Object.FindFirstObjectByType<RunFlowController>().Play(); return S.Session.State.ToString(); }
    public static string Toggle(int k) { return Object.FindFirstObjectByType<RunBoostController>().Toggle((BoostKind)k).ToString(); }
    public static async Task<string> StartAndPauseAt(float t)
    {
        var b = Object.FindFirstObjectByType<RunBoostController>(); bool ok = b.StartSelected();
        while (S.Session.State == RunState.Entering && S.Session.StateSeconds < t) await Task.Yield();
        S.Pause(); return "ok=" + ok + " st=" + S.Session.StateSeconds;
    }
    public static async Task<string> ResumeFor(float t)
    {
        S.Resume(); double start = S.Session.EffectiveState == RunState.Entering ? S.Session.StateSeconds : S.Session.ActiveSeconds;
        while (true) { double now = S.Session.EffectiveState == RunState.Entering ? S.Session.StateSeconds : S.Session.ActiveSeconds; if (S.Session.State == RunState.Running && S.Session.ActiveSeconds > 0 && now - start >= t) break; if (S.Session.State == RunState.Entering && now - start >= t) break; await Task.Yield(); }
        S.Pause(); return S.Session.EffectiveState + " a=" + S.Session.ActiveSeconds + " s=" + S.Session.StateSeconds;
    }
    public static string Resume() { S.Resume(); return S.Session.State.ToString(); }
}
