using AssetPulse.Application.Common.CQRS;
using AssetPulse.Application.Organizations.Dtos;

namespace AssetPulse.Application.Organizations.Queries.GetOrganizationById;

public sealed record GetOrganizationByIdQuery(Guid Id) : IQuery<OrganizationDto>;