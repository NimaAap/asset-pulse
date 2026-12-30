using AssetPulse.Domain.Common;

namespace AssetPulse.Application.Common.Interfaces.Events
{
    public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
    {
        Task HandleAsync(
            TEvent domainEvent,
            CancellationToken cancellationToken = default);
    }
}
