using AssetPulse.Domain.Organizations;
using AssetPulse.Domain.Organizations.Events;
using NUnit.Framework;

namespace AssetPulse.UnitTests.Domain.Organizations;

[TestFixture]
public class OrganizationTests
{
    [Test]
    public void Create_WithValidName_ShouldCreateOrganization()
    {
        var organization = Organization.Create("AssetPulse");

        Assert.That(organization.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(organization.Name, Is.EqualTo("AssetPulse"));
    }

    [Test]
    public void Create_WithWhitespace_ShouldTrimName()
    {
        var organization = Organization.Create("  AssetPulse  ");

        Assert.That(organization.Name, Is.EqualTo("AssetPulse"));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Create_WithInvalidName_ShouldThrowException(string? name)
    {
        Assert.Throws<ArgumentException>(
            () => Organization.Create(name!));
    }

    [Test]
    public void Create_WithMaximumLength_ShouldSucceed()
    {
        var name = new string('A', Organization.MaxNameLength);

        var organization = Organization.Create(name);

        Assert.That(organization.Name, Is.EqualTo(name));
    }

    [Test]
    public void Create_WithExcessiveNameLength_ShouldThrowException()
    {
        var name = new string('A', Organization.MaxNameLength + 1);

        Assert.Throws<ArgumentException>(
            () => Organization.Create(name));
    }

    [Test]
    public void Create_ShouldRaiseOrganizationCreatedDomainEvent()
    {
        var organization = Organization.Create("AssetPulse");

        var domainEvent = organization.DomainEvents
            .OfType<OrganizationCreatedDomainEvent>()
            .Single();

        Assert.That(domainEvent.OrganizationId,
            Is.EqualTo(organization.Id));

        Assert.That(organization.DomainEvents, Has.Count.EqualTo(1));
    }

    [Test]
    public void Rename_WithValidName_ShouldUpdateNameAndRaiseEvent()
    {
        var organization = Organization.Create("Old Name");
        organization.ClearDomainEvents();

        organization.Rename("New Name");

        var domainEvent = organization.DomainEvents
            .OfType<OrganizationRenamedDomainEvent>()
            .Single();

        Assert.That(organization.Name, Is.EqualTo("New Name"));
        Assert.That(domainEvent.OrganizationId,
            Is.EqualTo(organization.Id));

        Assert.That(domainEvent.PreviousName, Is.EqualTo("Old Name"));
        Assert.That(domainEvent.NewName, Is.EqualTo("New Name"));
    }

    [Test]
    public void Rename_WithSameName_ShouldNotRaiseEvent()
    {
        var organization = Organization.Create("AssetPulse");
        organization.ClearDomainEvents();

        organization.Rename("AssetPulse");

        Assert.That(organization.DomainEvents, Is.Empty);
    }

    [Test]
    public void Rename_WithInvalidName_ShouldPreserveCurrentState()
    {
        var organization = Organization.Create("AssetPulse");
        organization.ClearDomainEvents();

        Assert.Throws<ArgumentException>(
            () => organization.Rename(""));

        Assert.That(organization.Name, Is.EqualTo("AssetPulse"));
        Assert.That(organization.DomainEvents, Is.Empty);
    }
}