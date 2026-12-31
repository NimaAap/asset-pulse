using AssetPulse.Application.Organizations.Interfaces;
using AssetPulse.Application.Organizations.Queries.GetOrganizations;
using AssetPulse.Domain.Organizations;
using NSubstitute;
using System.Linq.Expressions;

namespace AssetPulse.UnitTests.Application.Organizations.Queries.GetOrganizations;

[TestFixture]
public class GetOrganizationsQueryHandlerTests
{
    [Test]
    public async Task HandleAsync_WithExistingOrganizations_ShouldReturnDtos()
    {
        var repository = Substitute.For<IOrganizationRepository>();

        IReadOnlyList<Organization> organizations =
        [
            Organization.Create("Company A"),
            Organization.Create("Company B")
        ];

        repository.GetAsync(
            orderBy: Arg.Any<Expression<Func<Organization, object?>>>(),
            skip: 0,
            take: 10,
            cancellationToken: CancellationToken.None)
            .Returns(Task.FromResult(organizations));

        var handler = new GetOrganizationsQueryHandler(repository);

        var result = await handler.HandleAsync(
            new GetOrganizationsQuery(0, 10),
            CancellationToken.None);

        Assert.That(result, Has.Count.EqualTo(2));

        Assert.That(
            result.Select(x => x.Name),
            Is.EqualTo(new[] { "Company A", "Company B" }));

        await repository.Received(1).GetAsync(
            orderBy: Arg.Any<Expression<Func<Organization, object?>>>(),
            skip: 0,
            take: 10,
            cancellationToken: CancellationToken.None);
    }

    [Test]
    public async Task HandleAsync_WithNoOrganizations_ShouldReturnEmptyList()
    {
        var repository = Substitute.For<IOrganizationRepository>();

        IReadOnlyList<Organization> organizations =
            Array.Empty<Organization>();

        repository.GetAsync(
            orderBy: Arg.Any<Expression<Func<Organization, object?>>>(),
            skip: 0,
            take: 100,
            cancellationToken: CancellationToken.None)
            .Returns(Task.FromResult(organizations));

        var handler = new GetOrganizationsQueryHandler(repository);

        var result = await handler.HandleAsync(
            new GetOrganizationsQuery(),
            CancellationToken.None);

        Assert.That(result, Is.Empty);
    }
}