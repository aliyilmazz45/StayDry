using System;

namespace StayDry.Run
{
    /// <summary>Owns one run's state and clock. Has no Unity, model or economy dependencies.</summary>
    public sealed class RunSession
    {
        private RunState pausedPhase;
        public RunState State { get; private set; } = RunState.Ready;
        public Guid RunId { get; private set; }
        public int RunNumber { get; private set; }
        public double ActiveSeconds { get; private set; }
        public double StateSeconds { get; private set; }
        public bool ContinueUsed { get; private set; }
        public RunState EffectiveState=>State==RunState.Paused?pausedPhase:State;
        public bool CanTrade=>State==RunState.Ready||State==RunState.Lost||State==RunState.Results||(State==RunState.Paused&&pausedPhase==RunState.Running);
        public bool CanCancelEntry=>State==RunState.Entering||(State==RunState.Paused&&pausedPhase==RunState.Entering);
        public bool CancelEntry(){if(!CanCancelEntry)return false;pausedPhase=RunState.Ready;SetState(RunState.Ready);return true;}
        /// <summary>Abandons any active/paused/ended run and returns cleanly to the Ready home state.</summary>
        public void ReturnHome(){pausedPhase=RunState.Ready;ActiveSeconds=0;ContinueUsed=false;SetState(RunState.Ready);}

        /// <summary>Reset distance, traffic, hazards and per-run data here, before the first active tick.</summary>
        public event Action<Guid> RunStarted;
        public event Action<RunState> StateChanged;

        public bool BeginRun()
        {
            if (State != RunState.Ready && State != RunState.Results) return false;
            RestartRun();
            return true;
        }

        public void RestartRun()
        {
            RunId = Guid.NewGuid();
            RunNumber++;
            ActiveSeconds = 0;
            ContinueUsed = false;
            pausedPhase = RunState.Ready;
            // Reset even when restarting while already entering.
            SetState(RunState.Entering);
            RunStarted?.Invoke(RunId);
        }

        public bool CompleteEntry() => Transition(RunState.Entering, RunState.Running);
        public bool Lose() => Transition(RunState.Running, RunState.Lost);
        public bool ShowResults() => Transition(RunState.Lost, RunState.Results);
        public bool CompleteFan() => Transition(RunState.Fan, RunState.Running);

        public bool Pause()
        {
            if (State != RunState.Entering && State != RunState.Running && State != RunState.Fan) return false;
            pausedPhase = State;
            State = RunState.Paused;
            StateChanged?.Invoke(State);
            return true;
        }

        public bool Resume()
        {
            if (State != RunState.Paused) return false;
            State = pausedPhase;
            pausedPhase = RunState.Ready;
            StateChanged?.Invoke(State);
            return true;
        }

        /// <summary>S18 must validate/pay for the continue before calling this transition.</summary>
        public bool BeginFan()
        {
            if (State != RunState.Lost || ContinueUsed) return false;
            ContinueUsed = true;
            SetState(RunState.Fan);
            return true;
        }

        public void Advance(double seconds)
        {
            if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0)
                throw new ArgumentOutOfRangeException(nameof(seconds));
            if (State != RunState.Entering && State != RunState.Running && State != RunState.Fan) return;
            if (double.IsInfinity(StateSeconds + seconds) || double.IsInfinity(ActiveSeconds + seconds))
                throw new ArgumentOutOfRangeException(nameof(seconds), "Clock overflow.");
            StateSeconds += seconds;
            if (State == RunState.Running) ActiveSeconds += seconds;
        }

        private bool Transition(RunState from, RunState to)
        {
            if (State != from) return false;
            SetState(to);
            return true;
        }

        private void SetState(RunState state)
        {
            State = state;
            StateSeconds = 0;
            StateChanged?.Invoke(State);
        }
    }
}
