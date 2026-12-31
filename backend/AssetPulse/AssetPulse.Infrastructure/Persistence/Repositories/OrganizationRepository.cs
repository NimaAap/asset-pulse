using AssetPulse.Application.Organizations.Interfaces;
using AssetPulse.Domain.Organizations;

namespace AssetPulse.Infrastructure.Persistence.Repositories;

public sealed class OrganizationRepository(AssetPulseDbContext context) : Repository<Organization>(context), IOrganizationRepository
{
}