using AssetPulse.Application.Organizations.Queries.GetOrganizations;

namespace AssetPulse.UnitTests.Application.Organizations.Queries.GetOrganizations;

[TestFixture]
public class GetOrganizationsQueryValidatorTests
{
    private readonly GetOrganizationsQueryValidator _validator = new();

    [TestCase(0, 1, true)]
    [TestCase(0, 100, true)]
    [TestCase(-1, 10, false)]
    [TestCase(0, 0, false)]
    [TestCase(0, 101, false)]
    public void Validate_WithDifferentPaginationValues_ShouldReturnExpectedResult(
        int skip,
        int take,
        bool expected)
    {
        var query = new GetOrganizationsQuery(skip, take);

        var result = _validator.Validate(query);

        Assert.That(result.IsValid, Is.EqualTo(expected));
    }
}