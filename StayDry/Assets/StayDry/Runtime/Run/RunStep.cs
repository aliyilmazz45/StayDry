using System;

namespace StayDry.Run
{
    /// <summary>The shared frame delivered to systems. Simulation uses ActiveDeltaSeconds only.</summary>
    public readonly struct RunStep
    {
        public readonly Guid RunId;
        public readonly RunState State;
        public readonly double ActiveDeltaSeconds;
        public readonly double PhaseDeltaSeconds;
        public readonly double ActiveSeconds;

        public RunStep(Guid runId, RunState state, double activeDeltaSeconds, double phaseDeltaSeconds, double activeSeconds)
        {
            RunId = runId;
            State = state;
            ActiveDeltaSeconds = activeDeltaSeconds;
            PhaseDeltaSeconds = phaseDeltaSeconds;
            ActiveSeconds = activeSeconds;
        }
    }
}
