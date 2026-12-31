using AssetPulse.Application.Common.Exceptions;
using AssetPulse.Application.Common.Interfaces.Persistence;
using AssetPulse.Application.Organizations.Commands.UpdateOrganization;
using AssetPulse.Application.Organizations.Interfaces;
using AssetPulse.Domain.Organizations;
using NSubstitute;

namespace AssetPulse.UnitTests.Application.Organizations.Commands.UpdateOrganization;

[TestFixture]
public class UpdateOrganizationCommandHandlerTests
{
    private IOrganizationRepository _repository = null!;
    private IUnitOfWork _unitOfWork = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = Substitute.For<IOrganizationRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
    }

    [Test]
    public async Task HandleAsync_WithExistingOrganization_ShouldRenameAndSave()
    {
        var organization = Organization.Create("Old Name");

        _repository.GetByIdAsync(
            organization.Id, CancellationToken.None)
            .Returns(Task.FromResult<Organization?>(organization));

        var handler = new UpdateOrganizationCommandHandler(
            _repository, _unitOfWork);

        var command = new UpdateOrganizationCommand(
            organization.Id, "New Name");

        await handler.HandleAsync(command, CancellationToken.None);

        Assert.That(organization.Name, Is.EqualTo("New Name"));

        await _unitOfWork.Received(1)
            .SaveChangesAsync(CancellationToken.None);
    }

    [Test]
    public async Task HandleAsync_WithUnknownId_ShouldThrowNotFoundException()
    {
        var id = Guid.NewGuid();

        _repository.GetByIdAsync(id, CancellationToken.None)
            .Returns(Task.FromResult<Organization?>(null));

        var handler = new UpdateOrganizationCommandHandler(
            _repository, _unitOfWork);

        Assert.ThrowsAsync<NotFoundException>(
            async () => await handler.HandleAsync(
                new UpdateOrganizationCommand(id, "New Name"),
                CancellationToken.None));

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}