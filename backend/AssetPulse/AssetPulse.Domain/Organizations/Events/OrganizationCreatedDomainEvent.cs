using AssetPulse.Domain.Common;

namespace AssetPulse.Domain.Organizations.Events;

public sealed record OrganizationCreatedDomainEvent(Guid OrganizationId, DateTimeOffset OccurredOnUtc) : IDomainEvent;