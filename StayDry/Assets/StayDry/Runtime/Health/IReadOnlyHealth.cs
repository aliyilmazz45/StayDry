namespace StayDry.Health
{
    public interface IReadOnlyHealth
    {
        double Capacity { get; }
        double Current { get; }
        double Wetness01 { get; }
        bool IsDepleted { get; }
    }
}
