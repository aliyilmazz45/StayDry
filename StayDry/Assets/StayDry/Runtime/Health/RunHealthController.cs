using System;
using StayDry.Run;
using UnityEngine;
using StayDry.Umbrella;

namespace StayDry.Health
{
    [DisallowMultipleComponent,DefaultExecutionOrder(50)]
    public sealed class RunHealthController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private bool weatherEnabled;
        [SerializeField] private UmbrellaController umbrella;
        private WeatherTimeline weather;
        public double LastWetAt=>weather==null?0:weather.LastWetAt;
        public double RainApplied=>weather==null?0:weather.RainApplied;
        public double Recovered=>weather==null?0:weather.Restored;
        public bool WeatherEnabled=>weatherEnabled;
        public int MissingExposureSamples {get;private set;}
        private readonly HealthState state=new HealthState();
        private Guid runId;
        private double protectedUntil;
        public double ProtectionRemaining=>session==null?0:Math.Max(0,protectedUntil-session.Session.ActiveSeconds);
        public void SetFanProgress(double progress){if(session==null||session.Session.State!=RunState.Fan||runId!=session.Session.RunId)return;state.FanProgress(progress);Changed?.Invoke();}
        public void FinishFan(double seconds){if(session==null||session.Session.State!=RunState.Fan)return;state.FanProgress(1);weather.RestartCleanClock(session.Session.ActiveSeconds);protectedUntil=session.Session.ActiveSeconds+seconds;Changed?.Invoke();}
        public IReadOnlyHealth State=>state;
        public Guid RunId=>runId;
        public event Action Changed;

        private void OnEnable()
        {
            if(session==null)return;
            session.Session.RunStarted+=ResetRun;session.Session.StateChanged+=OnStateChanged;session.ResolvingHealth+=CompleteWeather;
            if(weather==null||runId!=session.Session.RunId)ResetRun(session.Session.RunId);
            else if(weatherEnabled)weather.SynchronizeWithoutCatchup(session.Session.ActiveSeconds);
        }
        private void OnDisable(){if(session!=null){session.Session.RunStarted-=ResetRun;session.Session.StateChanged-=OnStateChanged;session.ResolvingHealth-=CompleteWeather;}}
        private void OnStateChanged(RunState s){if(s==RunState.Ready&&session!=null)ResetRun(session.Session.RunId);}
        private void ResetRun(Guid id){runId=id;protectedUntil=0;state.Reset(session.Loadout?.InitialCapacity??100);weather=new WeatherTimeline(state);MissingExposureSamples=0;Changed?.Invoke();}
        private bool Active=>isActiveAndEnabled&&session!=null&&session.Session.State==RunState.Running&&!state.IsDepleted;
        private void CompleteWeather(RunStep step)
        {
            if(weatherEnabled&&Active&&step.RunId==runId&&step.State==RunState.Running)AdvanceWeatherTo(step.ActiveSeconds);
        }
        private void AdvanceWeatherTo(double time)
        {
            if(!weatherEnabled||time<=weather.Now)return;
            if(weather.Now<protectedUntil)weather.SynchronizeWithoutCatchup(Math.Min(time,protectedUntil));
            if(time<=weather.Now)return;
            if(umbrella==null){session.Pause();return;}
            if(!umbrella.TryGetSideExposure(weather.Now,time,out var start,out var end))
            {
                // Unobserved lifecycle time is not retroactive damage or free healing.
                MissingExposureSamples++;weather.SynchronizeWithoutCatchup(time);return;
            }
            double before=state.Current;
            weather.Advance(start,false);weather.Advance(end,true);weather.Advance(time,false);
            if(state.IsDepleted)session.Lose();
            if(state.Current!=before)Changed?.Invoke();
        }

        /// <summary>All future rain/wave sources apply final raw loss here after their protection calculation.</summary>
        public double ApplyDamage(double amount)=>ApplyDamageAt(amount,session==null?0:session.Session.ActiveSeconds);
        public double ApplyDamageAt(double amount,double time)=>ApplyDamageAt(amount,time,false);
        // Splash publishes the resolved contact before loss can open the results screen.
        internal double ApplyDamageAt(double amount,double time,bool deferLoss)
        {
            HealthState.ValidateDamage(amount);
            if(double.IsNaN(time)||double.IsInfinity(time)||time<0)throw new ArgumentOutOfRangeException(nameof(time));
            if(!Active||time<protectedUntil-1e-9)return 0;
            if(weatherEnabled)
            {
                if(time<weather.Now-1e-9||time>session.Session.ActiveSeconds+1e-9)return 0;
                AdvanceWeatherTo(Math.Max(weather.Now,Math.Min(time,session.Session.ActiveSeconds)));if(!Active)return 0;
            }
            double applied=weatherEnabled?weather.Damage(amount):state.Damage(amount);
            if(applied<=0)return 0;
            if(state.IsDepleted&&!deferLoss)session.Lose();
            Changed?.Invoke();return applied;
        }
    }
}
