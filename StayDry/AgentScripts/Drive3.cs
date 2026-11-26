using System.Threading.Tasks;
using UnityEngine;
using StayDry.Run;
public static class Drive3
{
    static RunSessionController S => Object.FindFirstObjectByType<RunSessionController>();
    // Resume, then pause at the first moment a splash wave is in flight (after minActive seconds).
    public static async Task<string> UntilSplash(float minActive, float maxActive)
    {
        S.Resume(); var w = Object.FindFirstObjectByType<StayDry.Splash.SplashWorldController>();
        while (S.Session.State == RunState.Running || S.Session.State == RunState.Entering)
        {
            double a = S.Session.ActiveSeconds;
            if (a > minActive) foreach (var wave in w.Waves) if (a - wave.EmittedAt > .16 && a - wave.EmittedAt < .3) { S.Pause(); return "splash a=" + a + " kind=" + wave.Kind; }
            if (a > maxActive) { S.Pause(); return "none a=" + a; }
            await Task.Yield();
        }
        return "state " + S.Session.State;
    }
}
