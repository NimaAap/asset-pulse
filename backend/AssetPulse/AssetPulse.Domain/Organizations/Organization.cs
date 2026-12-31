using AssetPulse.Domain.Common;
using AssetPulse.Domain.Organizations.Events;

namespace AssetPulse.Domain.Organizations;

public sealed class Organization : AggregateRoot
{
    public const int MaxNameLength = 200;

    public string Name { get; private set; }

    private Organization(Guid id, string name) : base(id)
    {
        Name = name;
    }

    public static Organization Create(string name)
    {
        var organization = new Organization(
            Guid.NewGuid(),
            ValidateName(name));

        organization.RaiseDomainEvent(
            new OrganizationCreatedDomainEvent(
                organization.Id,
                DateTimeOffset.UtcNow));

        return organization;
    }

    public void Rename(string name)
    {
        var validatedName = ValidateName(name);

        if (Name == validatedName)
            return;

        var previousName = Name;

        Name = validatedName;

        RaiseDomainEvent(
            new OrganizationRenamedDomainEvent(
                Id,
                previousName,
                Name,
                DateTimeOffset.UtcNow));
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Organization name is required.",
                nameof(name));

        name = name.Trim();

        if (name.Length > MaxNameLength)
            throw new ArgumentException(
                $"Organization name cannot exceed {MaxNameLength} characters.",
                nameof(name));

        return name;
    }
}