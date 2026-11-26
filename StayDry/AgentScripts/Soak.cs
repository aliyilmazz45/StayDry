using System.Threading.Tasks;
using UnityEngine;
using StayDry.Run;
public static class Soak
{
    static RunSessionController S => Object.FindFirstObjectByType<RunSessionController>();
    public static async Task<string> Go(float activeSeconds, float timeScale)
    {
        Object.FindFirstObjectByType<RunFlowController>().Play();
        Object.FindFirstObjectByType<StayDry.Equipment.RunBoostController>().StartSelected();
        Time.timeScale = timeScale; float maxFrame = 0; int frames = 0; var t0 = Time.realtimeSinceStartup;
        int resumes = 0; while ((S.Session.State == RunState.Entering || S.Session.State == RunState.Running || S.Session.State == RunState.Paused) && S.Session.ActiveSeconds < activeSeconds) { if (S.Session.State == RunState.Paused) { S.Resume(); resumes++; } await Task.Yield(); frames++; maxFrame = Mathf.Max(maxFrame, Time.unscaledDeltaTime); }
        Time.timeScale = 1;
        var hp = Object.FindFirstObjectByType<StayDry.Health.RunHealthController>();
        var world = Object.FindFirstObjectByType<StayDry.World.EndlessWorldController>();
        return $"resumes={resumes} state={S.Session.State} active={S.Session.ActiveSeconds:0.0} hp={hp.State.Current:0.0}/{hp.State.Capacity} frames={frames} real={Time.realtimeSinceStartup - t0:0.0}s maxFrame={maxFrame * 1000:0}ms roads={world.ActiveRoads}/{world.CreatedRoads} env={world.ActiveEnvironment}/{world.CreatedEnvironment} puddles={world.ActivePuddles}/{world.CreatedPuddles} rebases={world.RebaseCount}";
    }
}
