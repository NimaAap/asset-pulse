using AssetPulse.Domain.Common;

namespace AssetPulse.UnitTests.Domain.Common
{
    [TestFixture]
    public class AggregateRootTests
    {
        private sealed record TestDomainEvent(
            DateTimeOffset OccurredOnUtc) : IDomainEvent;

        private sealed class TestAggregate(Guid id)
            : AggregateRoot(id)
        {
            public void AddEvent(IDomainEvent domainEvent)
            {
                RaiseDomainEvent(domainEvent);
            }
        }

        [Test]
        public void Constructor_ShouldHaveNoDomainEvents()
        {
            var aggregate = new TestAggregate(Guid.NewGuid());

            Assert.That(aggregate.DomainEvents, Is.Empty);
        }

        [Test]
        public void RaiseDomainEvent_ShouldRegisterEvent()
        {
            var aggregate = new TestAggregate(Guid.NewGuid());
            var domainEvent = new TestDomainEvent(DateTimeOffset.UtcNow);

            aggregate.AddEvent(domainEvent);

            Assert.That(aggregate.DomainEvents,
                Does.Contain(domainEvent));
        }

        [Test]
        public void ClearDomainEvents_ShouldRemoveAllEvents()
        {
            var aggregate = new TestAggregate(Guid.NewGuid());

            aggregate.AddEvent(
                new TestDomainEvent(DateTimeOffset.UtcNow));

            aggregate.ClearDomainEvents();

            Assert.That(aggregate.DomainEvents, Is.Empty);
        }
    }
}
