using AssetPulse.Application.Common.CQRS;
using AssetPulse.Application.Common.Exceptions;
using AssetPulse.Application.Common.Interfaces.Persistence;
using AssetPulse.Application.Organizations.Interfaces;
using AssetPulse.Domain.Organizations;

namespace AssetPulse.Application.Organizations.Commands.UpdateOrganization;

public sealed class UpdateOrganizationCommandHandler(
    IOrganizationRepository repository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateOrganizationCommand>
{
    public async Task HandleAsync(UpdateOrganizationCommand command, CancellationToken cancellationToken)
    {
        var organization = await repository.GetByIdAsync(command.Id, cancellationToken);

        if (organization is null)
        {
            throw new NotFoundException(nameof(Organization), command.Id);
        }

        organization.Rename(command.Name);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}