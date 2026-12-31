using AssetPulse.Application.Organizations.Commands.UpdateOrganization;
using AssetPulse.Domain.Organizations;
using NUnit.Framework;

namespace AssetPulse.UnitTests.Application.Organizations.Commands.UpdateOrganization;

[TestFixture]
public class UpdateOrganizationCommandValidatorTests
{
    private readonly UpdateOrganizationCommandValidator _validator = new();

    [Test]
    public void Validate_WithValidCommand_ShouldSucceed()
    {
        var command = new UpdateOrganizationCommand(
            Guid.NewGuid(), "New Name");

        Assert.That(_validator.Validate(command).IsValid, Is.True);
    }

    [Test]
    public void Validate_WithEmptyId_ShouldFail()
    {
        var command = new UpdateOrganizationCommand(
            Guid.Empty, "New Name");

        Assert.That(_validator.Validate(command).IsValid, Is.False);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Validate_WithInvalidName_ShouldFail(string? name)
    {
        var command = new UpdateOrganizationCommand(
            Guid.NewGuid(), name!);

        Assert.That(_validator.Validate(command).IsValid, Is.False);
    }

    [Test]
    public void Validate_WithExcessiveNameLength_ShouldFail()
    {
        var name = new string('A', Organization.MaxNameLength + 1);

        var command = new UpdateOrganizationCommand(
            Guid.NewGuid(), name);

        Assert.That(_validator.Validate(command).IsValid, Is.False);
    }
}