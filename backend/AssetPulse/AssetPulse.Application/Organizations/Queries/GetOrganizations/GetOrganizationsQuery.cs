using AssetPulse.Application.Common.CQRS;
using AssetPulse.Application.Organizations.Dtos;

namespace AssetPulse.Application.Organizations.Queries.GetOrganizations;

public sealed record GetOrganizationsQuery(
    int Skip = 0,
    int Take = 100
) : IQuery<IReadOnlyList<OrganizationDto>>;