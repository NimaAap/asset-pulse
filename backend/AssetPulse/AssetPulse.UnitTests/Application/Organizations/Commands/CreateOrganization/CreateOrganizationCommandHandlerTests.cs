using AssetPulse.Application.Common.Interfaces.Persistence;
using AssetPulse.Application.Organizations.Commands.CreateOrganization;
using AssetPulse.Application.Organizations.Interfaces;
using AssetPulse.Domain.Organizations;
using NSubstitute;

namespace AssetPulse.UnitTests.Application.Organizations.Commands.CreateOrganization;

[TestFixture]
public class CreateOrganizationCommandHandlerTests
{
    [Test]
    public async Task HandleAsync_WithValidCommand_ShouldCreateAndSave()
    {
        var repository = Substitute.For<IOrganizationRepository>();
        var unitOfWork = Substitute.For<IUnitOfWork>();

        var handler = new CreateOrganizationCommandHandler(
            repository, unitOfWork);

        var command = new CreateOrganizationCommand("AssetPulse");

        var id = await handler.HandleAsync(
            command, CancellationToken.None);

        Assert.That(id, Is.Not.EqualTo(Guid.Empty));

        repository.Received(1).Add(
            Arg.Is<Organization>(
                x => x.Id == id && x.Name == command.Name));

        await unitOfWork.Received(1)
            .SaveChangesAsync(CancellationToken.None);
    }
}