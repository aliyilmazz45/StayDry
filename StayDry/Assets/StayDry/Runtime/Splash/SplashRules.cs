using System;
namespace StayDry.Splash
{
    public enum VehicleKind { Motorcycle, Car, Minibus }
    public static class SplashRules
    {
        public const double LaneWidth=1.1,WalkHalfWidth=1.65;
        /// <summary>
        /// Physical splash reach onto the 3-lane walkway measured from the source curb.
        /// Motorcycle (inner road lane, splashes 1 lane) -> 1 walking lane (1.1 m).
        /// Car (inner road lane, splashes 2 lanes) -> 2 walking lanes (2.2 m).
        /// Minibus (outer road lane, splashes 3 lanes: inner car lane + 2 walking lanes) -> 2 walking lanes (2.2 m), leaving the far walking lane safe.
        /// </summary>
        public static double WalkwayReach(VehicleKind kind)
        {
            ValidateKind(kind);
            return kind==VehicleKind.Motorcycle?LaneWidth:2*LaneWidth;
        }
        public static double Damage(VehicleKind kind,int side,double x,double radius=0)
        {
            ValidateKind(kind);ValidateSide(side);Finite(x);NonNegative(radius);
            // Distance of the capsule's nearest edge from the source curb.
            double distance=(x-side*WalkHalfWidth)*-side-radius;
            const double tolerance=1e-9;
            if(distance>2*WalkHalfWidth+tolerance||distance+2*radius < -tolerance)return 0;
            // The swept reach is inclusive. A tangent capsule uses the near side's
            // single amount, so an outer zero-damage band cannot hide a later hit.
            int laneFromSource=distance<=LaneWidth+tolerance?0:distance<=2*LaneWidth+tolerance?1:2;
            if(kind==VehicleKind.Motorcycle)return laneFromSource==0?20:0;
            if(kind==VehicleKind.Car)return laneFromSource==0?20:laneFromSource==1?10:0;
            // Minibus drives in the outer road lane (2-lane road): 3-lane splash crosses the inner road lane + 2 walking lanes (30 / 20 / 0).
            return laneFromSource==0?30:laneFromSource==1?20:0;
        }
        internal static void Finite(double value){if(double.IsNaN(value)||double.IsInfinity(value))throw new ArgumentOutOfRangeException(nameof(value));}
        internal static void NonNegative(double value){Finite(value);if(value<0)throw new ArgumentOutOfRangeException(nameof(value));}
        internal static void Positive(double value){Finite(value);if(value<=0)throw new ArgumentOutOfRangeException(nameof(value));}
        internal static void ValidateSide(int side){if(side!=-1&&side!=1)throw new ArgumentOutOfRangeException(nameof(side));}
        internal static void ValidateKind(VehicleKind kind){if(kind<VehicleKind.Motorcycle||kind>VehicleKind.Minibus)throw new ArgumentOutOfRangeException(nameof(kind));}
    }
}
