namespace AssetPulse.Domain.Common
{
    public interface IDomainEvent
    {
        DateTimeOffset OccurredOnUtc { get; }
    }
}
