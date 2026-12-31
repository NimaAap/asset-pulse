using AssetPulse.Domain.Common;

namespace AssetPulse.Domain.Organizations.Events;

public sealed record OrganizationRenamedDomainEvent(Guid OrganizationId, string PreviousName, string NewName, DateTimeOffset OccurredOnUtc) : IDomainEvent;