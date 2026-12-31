using FluentValidation;

namespace AssetPulse.Application.Organizations.Queries.GetOrganizations;

public sealed class GetOrganizationsQueryValidator
    : AbstractValidator<GetOrganizationsQuery>
{
    public GetOrganizationsQueryValidator()
    {
        RuleFor(x => x.Skip)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Take)
            .InclusiveBetween(1, 100);
    }
}