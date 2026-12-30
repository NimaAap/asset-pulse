using AssetPulse.Domain.Common;

namespace AssetPulse.Application.Common.Interfaces.Events
{

    public interface IDomainEventDispatcher
    {
        Task DispatchAsync(
            IDomainEvent domainEvent,
            CancellationToken cancellationToken = default);
    }
}
