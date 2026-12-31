using AssetPulse.Application.Common.Exceptions;
using AssetPulse.Application.Organizations.Interfaces;
using AssetPulse.Application.Organizations.Queries.GetOrganizationById;
using AssetPulse.Domain.Organizations;
using NSubstitute;

namespace AssetPulse.UnitTests.Application.Organizations.Queries.GetOrganizationById;

[TestFixture]
public class GetOrganizationByIdQueryHandlerTests
{
    [Test]
    public async Task HandleAsync_WithExistingId_ShouldReturnOrganizationDto()
    {
        var repository = Substitute.For<IOrganizationRepository>();

        var organization = Organization.Create("AssetPulse");

        repository.GetByIdAsync(
            organization.Id, CancellationToken.None)
            .Returns(Task.FromResult<Organization?>(organization));

        var handler = new GetOrganizationByIdQueryHandler(repository);

        var result = await handler.HandleAsync(
            new GetOrganizationByIdQuery(organization.Id),
            CancellationToken.None);

        Assert.That(result.Id, Is.EqualTo(organization.Id));
        Assert.That(result.Name, Is.EqualTo(organization.Name));
    }

    [Test]
    public void HandleAsync_WithUnknownId_ShouldThrowNotFoundException()
    {
        var repository = Substitute.For<IOrganizationRepository>();
        var id = Guid.NewGuid();

        repository.GetByIdAsync(id, CancellationToken.None)
            .Returns(Task.FromResult<Organization?>(null));

        var handler = new GetOrganizationByIdQueryHandler(repository);

        Assert.ThrowsAsync<NotFoundException>(
            async () => await handler.HandleAsync(
                new GetOrganizationByIdQuery(id),
                CancellationToken.None));
    }
}