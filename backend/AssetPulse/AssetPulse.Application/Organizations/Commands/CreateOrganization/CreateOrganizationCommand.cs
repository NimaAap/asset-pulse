using AssetPulse.Application.Common.CQRS;

namespace AssetPulse.Application.Organizations.Commands.CreateOrganization;

public sealed record CreateOrganizationCommand(string Name) : ICommand<Guid>;