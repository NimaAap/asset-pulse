using AssetPulse.Application.Common.CQRS;
using AssetPulse.Application.Organizations.Dtos;
using AssetPulse.Application.Organizations.Interfaces;

namespace AssetPulse.Application.Organizations.Queries.GetOrganizations;

public sealed class GetOrganizationsQueryHandler(
    IOrganizationRepository repository)
    : IQueryHandler<GetOrganizationsQuery, IReadOnlyList<OrganizationDto>>
{
    public async Task<IReadOnlyList<OrganizationDto>> HandleAsync(
        GetOrganizationsQuery query,
        CancellationToken cancellationToken)
    {
        var organizations = await repository.GetAsync(
            orderBy: x => x.Name,
            skip: query.Skip,
            take: query.Take,
            cancellationToken: cancellationToken);

        return organizations
            .Select(x => new OrganizationDto(x.Id, x.Name))
            .ToList();
    }
}