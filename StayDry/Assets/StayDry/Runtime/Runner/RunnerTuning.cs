using System;

namespace StayDry.Runner
{
    [Serializable]
    public sealed class RunnerTuning
    {
        public double LaneSpacing = 1.1;
        public double LaneChangeSeconds = .28;
        public double ForwardSpeed = 3;
        public double MinimumOffset = -1.5;
        public double MaximumOffset = 1;
        public double BackwardOffsetSpeed = 6;
        public double ForwardOffsetSpeed = 2;
        public double NeutralReturnSpeed = 2;
    }
}
