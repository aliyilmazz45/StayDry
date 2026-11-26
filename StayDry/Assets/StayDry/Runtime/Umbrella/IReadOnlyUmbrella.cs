namespace StayDry.Umbrella
{
    public enum UmbrellaPhase { Overhead, HeldLeft, HeldRight, Cooldown }
    public interface IReadOnlyUmbrella
    {
        UmbrellaPhase Phase { get; }
        int EffectiveSide { get; }
        double UsedSeconds { get; }
        double RemainingHoldSeconds { get; }
        double CooldownRemaining { get; }
        bool RequiresNeutral { get; }
        bool BlocksRain { get; }
        double SideProtection { get; }
        double SplashMultiplier(int sourceSide);
    }
}
