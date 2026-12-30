using AssetPulse.Application.Common.Interfaces.Events;
using AssetPulse.Application.Common.Interfaces.Persistence;
using AssetPulse.Domain.Common;

namespace AssetPulse.Infrastructure.Persistence
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly AssetPulseDbContext _context;
        private readonly IDomainEventDispatcher _dispatcher;

        private bool _isSaving;

        public UnitOfWork(AssetPulseDbContext context, IDomainEventDispatcher dispatcher)
        {
            _context = context;
            _dispatcher = dispatcher;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (_isSaving)
            {
                throw new InvalidOperationException("Recursive SaveChanges is not allowed.");
            }

            _isSaving = true;

            try
            {
                var dispatchedEvents = new HashSet<IDomainEvent>(ReferenceEqualityComparer.Instance);

                var affectedAggregates = new HashSet<AggregateRoot>(ReferenceEqualityComparer.Instance);

                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var pendingEvents = _context.ChangeTracker
                        .Entries<AggregateRoot>()
                        .Select(entry => entry.Entity)
                        .SelectMany(aggregate => aggregate.DomainEvents
                            .Select(domainEvent => (aggregate, domainEvent)))
                        .Where(item => !dispatchedEvents
                            .Contains(item.domainEvent))
                        .ToArray();

                    if (pendingEvents.Length == 0)
                    {
                        break;
                    }

                    foreach (var (aggregate, domainEvent) in pendingEvents)
                    {
                        if (!dispatchedEvents.Add(domainEvent))
                        {
                            continue;
                        }

                        affectedAggregates.Add(aggregate);

                        await _dispatcher.DispatchAsync(domainEvent, cancellationToken);
                    }
                }

                var result = await _context.SaveChangesAsync(cancellationToken);

                foreach (var aggregate in affectedAggregates)
                {
                    aggregate.ClearDomainEvents();
                }

                return result;
            }
            finally
            {
                _isSaving = false;
            }
        }
    }
}
