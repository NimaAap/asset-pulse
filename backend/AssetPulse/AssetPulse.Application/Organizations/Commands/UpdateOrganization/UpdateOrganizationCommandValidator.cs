using AssetPulse.Domain.Organizations;
using FluentValidation;

namespace AssetPulse.Application.Organizations.Commands.UpdateOrganization;

public sealed class UpdateOrganizationCommandValidator
    : AbstractValidator<UpdateOrganizationCommand>
{
    public UpdateOrganizationCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(name => name.Trim().Length <= Organization.MaxNameLength)
            .WithMessage(
                $"Organization name cannot exceed " +
                $"{Organization.MaxNameLength} characters.");
    }
}