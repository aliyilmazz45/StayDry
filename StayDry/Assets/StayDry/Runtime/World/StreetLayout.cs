namespace StayDry.World
{
    /// <summary>
    /// Visual street cross-section (metres). Gameplay water physics starts at the walkway curb
    /// (SplashRules.WalkHalfWidth) and never reads these values; they only place road-side visuals.
    /// Walkway: 3 lanes of 1.1 m (|x| &lt;= 1.65). Curb 1.65..1.90. One vehicle lane 1.90..4.90.
    /// </summary>
    public static class StreetLayout
    {
        public const float CurbInnerX = 1.65f, CurbOuterX = 1.90f, RoadOuterX = 4.90f;
        public const float RoadCenterX = 3.40f;
        public const float RoadSurfaceY = -0.12f;
        public const float PuddleY = RoadSurfaceY + .012f;
    }
}
