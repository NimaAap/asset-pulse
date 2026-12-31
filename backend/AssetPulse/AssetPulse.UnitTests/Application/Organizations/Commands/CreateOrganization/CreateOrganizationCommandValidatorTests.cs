using AssetPulse.Application.Organizations.Commands.CreateOrganization;
using AssetPulse.Domain.Organizations;

namespace AssetPulse.UnitTests.Application.Organizations.Commands.CreateOrganization;

[TestFixture]
public class CreateOrganizationCommandValidatorTests
{
    private readonly CreateOrganizationCommandValidator _validator = new();

    [Test]
    public void Validate_WithValidName_ShouldSucceed()
    {
        var command = new CreateOrganizationCommand("AssetPulse");

        var result = _validator.Validate(command);

        Assert.That(result.IsValid, Is.True);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Validate_WithInvalidName_ShouldFail(string? name)
    {
        var result = _validator.Validate(
            new CreateOrganizationCommand(name!));

        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    public void Validate_WithExcessiveNameLength_ShouldFail()
    {
        var name = new string('A', Organization.MaxNameLength + 1);

        var result = _validator.Validate(
            new CreateOrganizationCommand(name));

        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    public void Validate_WithTrimmedMaximumLength_ShouldSucceed()
    {
        var name = $" {new string('A', Organization.MaxNameLength)} ";

        var result = _validator.Validate(
            new CreateOrganizationCommand(name));

        Assert.That(result.IsValid, Is.True);
    }
}