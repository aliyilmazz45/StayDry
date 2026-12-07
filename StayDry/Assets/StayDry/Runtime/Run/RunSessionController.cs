using System;
using UnityEngine;
using StayDry.Equipment;

namespace StayDry.Run
{
    /// <summary>The scene's clock owner. Behaviour components reference this, never a visual model.</summary>
    [DisallowMultipleComponent]
    public sealed class RunSessionController : MonoBehaviour
    {
        private RunSession session;
        private object menuOwner;
        public bool MenuBlocked=>menuOwner!=null;
        public void SetMenuBlock(object owner,bool blocked){if(owner==null)throw new ArgumentNullException(nameof(owner));if(blocked){if(menuOwner!=null&&!ReferenceEquals(menuOwner,owner))throw new InvalidOperationException("One menu gate owner");menuOwner=owner;}else if(ReferenceEquals(menuOwner,owner))menuOwner=null;}
        private RunBoostController boostOwner;
        private RunContinueController continueOwner;
        public void BindContinueOwner(RunContinueController owner){if(continueOwner!=null&&continueOwner!=owner)throw new InvalidOperationException("One continue owner");continueOwner=owner;}
        internal bool EnterPaidFan(RunContinueController owner)=>continueOwner==owner&&Session.BeginFan();
        internal bool ExitPaidFan(RunContinueController owner)=>continueOwner==owner&&Session.CompleteFan();
        public RunSession Session => session ?? (session = new RunSession());
        public RunLoadout Loadout {get;private set;}

        /// <summary>Movement, traffic, hazards and difficulty subscribe; do not run their own timers.</summary>
        public event Action<RunStep> Stepped;
        /// <summary>Contact resolution runs after every movement/umbrella subscriber, using the same clock.</summary>
        public event Action<RunStep> AfterStepped;
        public event Action<RunStep> PreparingStep;
        /// <summary>Finish time-based health after contacts, before scheduling future encounters.</summary>
        public event Action<RunStep> ResolvingHealth;
        public event Action<RunStep> CompletedStep;
        /// <summary>Availability guards may pause before any active time is committed.</summary>
        public event Action BeforeAdvance;

        private void Awake()
        {
            _ = Session;
            if(Application.platform==RuntimePlatform.Android)Application.targetFrameRate=60;
        }

        private void Update()=>AdvanceFrame(Time.unscaledDeltaTime);
        private void AdvanceFrame(double delta)
        {
            BeforeAdvance?.Invoke();
            var state = Session.State;
            Session.Advance(delta);
            bool active = state == RunState.Running;
            bool phase = active || state == RunState.Entering || state == RunState.Fan;
            var step=new RunStep(Session.RunId,state,active?delta:0,phase?delta:0,Session.ActiveSeconds);
            PreparingStep?.Invoke(step);
            Stepped?.Invoke(step);
            AfterStepped?.Invoke(step);
            ResolvingHealth?.Invoke(step);
            CompletedStep?.Invoke(step);
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Session.Pause();
        }

        private void OnApplicationFocus(bool focused){if(!focused)Session.Pause();}
        private void OnDisable() => Session.Pause();

        public void BeginRun(){if(MenuBlocked)return;if(Session.State==RunState.Ready||Session.State==RunState.Results){Loadout=null;Session.BeginRun();}}
        public void BindBoostOwner(RunBoostController owner){if(boostOwner!=null&&boostOwner!=owner)throw new InvalidOperationException("One boost owner per session");boostOwner=owner;}
        public void CompleteEntry()
        {
            if(MenuBlocked||Session.State!=RunState.Entering)return;
            var id=Session.RunId;
            if(boostOwner!=null){if(!boostOwner.TryCommitStart(Session.RunId))return;}
            else if(Loadout!=null)return;
            Session.CompleteEntry();boostOwner?.PublishStart(id);
        }
        public bool CancelEntry(){if(!Session.CanCancelEntry)return false;Loadout=null;return Session.CancelEntry();}
        public void ReturnHome(){Loadout=null;Session.ReturnHome();}
        public void Pause() => Session.Pause();
        public void Resume(){if(!MenuBlocked)Session.Resume();}
        public void Lose() => Session.Lose();
        public void BeginFan(){if(continueOwner!=null)continueOwner.TryContinue();else Session.BeginFan();}
        public void CompleteFan(){if(continueOwner!=null)continueOwner.TryCompleteFan();else Session.CompleteFan();}
        public void ShowResults() => Session.ShowResults();
        public void RestartRun(){if(MenuBlocked)return;Loadout=null;Session.RestartRun();}
        public void RestartWithLoadout(RunLoadout snapshot){if(MenuBlocked)return;Loadout=snapshot??throw new ArgumentNullException(nameof(snapshot));Session.RestartRun();}
    }
}
