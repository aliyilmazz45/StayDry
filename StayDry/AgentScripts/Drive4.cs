using System.Threading.Tasks;
using UnityEngine;
using StayDry.Run;
public static class Drive4
{
    static RunSessionController S => Object.FindFirstObjectByType<RunSessionController>();
    public static async Task<string> Play(float seconds)
    {
        var coins = Object.FindFirstObjectByType<StayDry.Economy.RunCoinController>(); long lastSeq = -1; int lines = 0;
        S.Resume(); double start = S.Session.ActiveSeconds;
        while (S.Session.ActiveSeconds - start < seconds && S.Session.State != RunState.Lost && S.Session.State != RunState.Results)
        {
            if (S.Session.State == RunState.Paused) S.Resume();
            if (coins.CurrentSequence != null && coins.CurrentSequence.Id != lastSeq) { lastSeq = coins.CurrentSequence.Id; lines++; }
            await Task.Yield();
        }
        S.Pause();
        return $"active={S.Session.ActiveSeconds:0.0} state={S.Session.State} coinLines={lines} gold={coins.Wallet.Balance}";
    }
    public static async Task<string> LaneStep(int dir, float pauseAfter)
    {
        var input = Object.FindFirstObjectByType<StayDry.Input.RunInputRouter>(); S.Resume(); bool ok = input.RequestLaneStep(dir); double t0 = S.Session.ActiveSeconds;
        while (S.Session.ActiveSeconds - t0 < pauseAfter) { if (S.Session.State == RunState.Paused) S.Resume(); await Task.Yield(); }
        S.Pause(); return "ok=" + ok + " x=" + Object.FindFirstObjectByType<StayDry.Runner.RunnerController>().transform.position.x.ToString("0.00");
    }
}
