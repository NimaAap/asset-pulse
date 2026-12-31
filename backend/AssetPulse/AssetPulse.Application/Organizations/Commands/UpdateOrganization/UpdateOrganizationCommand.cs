using AssetPulse.Application.Common.CQRS;

namespace AssetPulse.Application.Organizations.Commands.UpdateOrganization;

public sealed record UpdateOrganizationCommand(Guid Id, string Name) : ICommand;