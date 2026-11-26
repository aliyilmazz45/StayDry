using UnityEngine;
using StayDry.Run;
using StayDry.Equipment;
public static class Drive
{
    public static string StartRun()
    {
        var flow = Object.FindFirstObjectByType<RunFlowController>();
        var boosts = Object.FindFirstObjectByType<RunBoostController>();
        if (flow != null) flow.Play();
        bool ok = boosts != null && boosts.StartSelected();
        var s = Object.FindFirstObjectByType<RunSessionController>();
        return "start=" + ok + " state=" + s.Session.State;
    }
    public static string Skip()
    {
        var e = Object.FindFirstObjectByType<RunEntryController>();
        bool ok = e.Skip();
        var s = Object.FindFirstObjectByType<RunSessionController>();
        return "skip=" + ok + " state=" + s.Session.State;
    }
    public static string State()
    {
        var s = Object.FindFirstObjectByType<RunSessionController>();
        return s.Session.State + " t=" + s.Session.ActiveSeconds + " st=" + s.Session.StateSeconds;
    }
}
