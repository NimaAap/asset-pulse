using AssetPulse.Application.Common.CQRS;
using AssetPulse.Application.Common.Interfaces.Persistence;
using AssetPulse.Application.Organizations.Interfaces;
using AssetPulse.Domain.Organizations;

namespace AssetPulse.Application.Organizations.Commands.CreateOrganization;

public sealed class CreateOrganizationCommandHandler(
    IOrganizationRepository repository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateOrganizationCommand, Guid>
{
    public async Task<Guid> HandleAsync(
        CreateOrganizationCommand command,
        CancellationToken cancellationToken)
    {
        var organization = Organization.Create(command.Name);

        repository.Add(organization);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return organization.Id;
    }
}