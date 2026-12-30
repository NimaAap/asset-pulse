using AssetPulse.Application.Common.Interfaces.Events;
using AssetPulse.Domain.Common;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace AssetPulse.Infrastructure.Events
{
    public sealed class DomainEventDispatcher : IDomainEventDispatcher
    {
        private readonly IServiceProvider _serviceProvider;

        private static readonly MethodInfo DispatchMethod =
            typeof(DomainEventDispatcher).GetMethod(
                nameof(DispatchCoreAsync),
                BindingFlags.Instance | BindingFlags.NonPublic)!;

        public DomainEventDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public Task DispatchAsync(
            IDomainEvent domainEvent,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(domainEvent);

            return (Task)DispatchMethod
                .MakeGenericMethod(domainEvent.GetType())
                .Invoke(this, new object[]
                {
                domainEvent,
                cancellationToken
                })!;
        }

        private async Task DispatchCoreAsync<TEvent>(
            TEvent domainEvent,
            CancellationToken cancellationToken)
            where TEvent : IDomainEvent
        {
            var handlers = _serviceProvider
                .GetServices<IDomainEventHandler<TEvent>>();

            foreach (var handler in handlers)
            {
                await handler.HandleAsync(
                    domainEvent,
                    cancellationToken);
            }
        }
    }
}
