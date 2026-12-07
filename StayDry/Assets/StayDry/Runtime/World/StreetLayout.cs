namespace StayDry.World
{
    /// <summary>
    /// Visual street cross-section (metres). Gameplay water physics starts at the walkway curb
    /// (SplashRules.WalkHalfWidth) and never reads these values; they only place road-side visuals.
    /// Walkway: 3 lanes of 1.1 m (|x| &lt;= 1.65). Curb 1.65..1.90.
    /// Two same-direction vehicle lanes per side: inner 1.90..4.70 (center 3.30), outer 4.70..7.50 (center 6.10).
    /// </summary>
    public static class StreetLayout
    {
        public const float CurbInnerX = 1.65f, CurbOuterX = 1.90f;
        public const float RoadLaneWidth = 2.80f;
        public const float InnerRoadCenterX = CurbOuterX + RoadLaneWidth * 0.5f;   // 3.30
        public const float LaneDividerX = CurbOuterX + RoadLaneWidth;              // 4.70
        public const float OuterRoadCenterX = LaneDividerX + RoadLaneWidth * 0.5f; // 6.10
        public const float RoadOuterX = LaneDividerX + RoadLaneWidth;              // 7.50
        public const float RoadCenterX = InnerRoadCenterX;
        public const float RoadSurfaceY = -0.12f;
        public const float PuddleY = RoadSurfaceY + .012f;
        public const float BuildingFrontX = 10.2f;

        public static float LaneCenterX(int roadLane) => roadLane == 1 ? OuterRoadCenterX : InnerRoadCenterX;
    }
}
