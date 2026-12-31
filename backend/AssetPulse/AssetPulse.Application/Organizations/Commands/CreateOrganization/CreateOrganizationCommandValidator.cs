using AssetPulse.Domain.Organizations;
using FluentValidation;

namespace AssetPulse.Application.Organizations.Commands.CreateOrganization;

public sealed class CreateOrganizationCommandValidator
    : AbstractValidator<CreateOrganizationCommand>
{
    public CreateOrganizationCommandValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Organization name is required.")
            .Must(name => name.Trim().Length <= Organization.MaxNameLength)
            .WithMessage(
                $"Organization name cannot exceed " +
                $"{Organization.MaxNameLength} characters.");
    }
}