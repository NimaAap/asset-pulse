using AssetPulse.Application.Common.CQRS;
using AssetPulse.Application.Common.Exceptions;
using AssetPulse.Application.Organizations.Dtos;
using AssetPulse.Application.Organizations.Interfaces;
using AssetPulse.Domain.Organizations;

namespace AssetPulse.Application.Organizations.Queries.GetOrganizationById;

public sealed class GetOrganizationByIdQueryHandler(
    IOrganizationRepository repository)
    : IQueryHandler<GetOrganizationByIdQuery, OrganizationDto>
{
    public async Task<OrganizationDto> HandleAsync(
        GetOrganizationByIdQuery query,
        CancellationToken cancellationToken)
    {
        var organization = await repository.GetByIdAsync(
            query.Id,
            cancellationToken);

        if (organization is null)
            throw new NotFoundException(
                nameof(Organization), query.Id);

        return new OrganizationDto(
            organization.Id,
            organization.Name);
    }
}