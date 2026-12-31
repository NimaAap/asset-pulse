using AssetPulse.Api.Contracts.Organizations;
using AssetPulse.Application.Organizations.Dtos;
using AssetPulse.IntegrationTests.Infrastructure;
using System.Net;
using System.Net.Http.Json;
using AssetPulse.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AssetPulse.IntegrationTests.Api.Organizations;

[TestFixture]
[NonParallelizable]
public class OrganizationEndpointsTests : IntegrationTestBase
{
    [Test]
    public async Task CreateAndRetrieveOrganization_ShouldSucceed()
    {
        var request = new CreateOrganizationRequest(
            "Integration Test Organization");

        using var createResponse = await Client.PostAsJsonAsync(
            "/api/organizations",
            request);

        Assert.That(
            createResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.Created));

        var created = await createResponse.Content
            .ReadFromJsonAsync<CreateOrganizationResponse>();

        Assert.That(created, Is.Not.Null);
        Assert.That(created!.Id, Is.Not.EqualTo(Guid.Empty));

        using var getResponse = await Client.GetAsync(
            $"/api/organizations/{created.Id}");

        Assert.That(
            getResponse.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        var organization = await getResponse.Content
            .ReadFromJsonAsync<OrganizationDto>();

        Assert.That(organization, Is.Not.Null);
        Assert.That(organization!.Id, Is.EqualTo(created.Id));
        Assert.That(organization.Name, Is.EqualTo(request.Name));
    }

    [SetUp]
    public async Task ResetDatabaseAsync()
    {
        await using var scope = Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AssetPulseDbContext>();

        await dbContext.Organizations.ExecuteDeleteAsync();
    }

    private async Task<Guid> CreateOrganizationAsync(string name)
    {
        using var response = await Client.PostAsJsonAsync(
            "/api/organizations",
            new CreateOrganizationRequest(name));

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.Created));

        var result = await response.Content
            .ReadFromJsonAsync<CreateOrganizationResponse>();

        Assert.That(result, Is.Not.Null);

        return result!.Id;
    }

    [Test]
    public async Task UpdateOrganization_ShouldPersistNewName()
    {
        var id = await CreateOrganizationAsync("Old Name");

        using var response = await Client.PutAsJsonAsync(
            $"/api/organizations/{id}",
            new UpdateOrganizationRequest("New Name"));

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.NoContent));

        var organization = await Client.GetFromJsonAsync<OrganizationDto>(
            $"/api/organizations/{id}");

        Assert.That(organization!.Name, Is.EqualTo("New Name"));
    }

    [Test]
    public async Task GetOrganization_WithUnknownId_ShouldReturn404()
    {
        using var response = await Client.GetAsync(
            $"/api/organizations/{Guid.NewGuid()}");

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task UpdateOrganization_WithUnknownId_ShouldReturn404()
    {
        using var response = await Client.PutAsJsonAsync(
            $"/api/organizations/{Guid.NewGuid()}",
            new UpdateOrganizationRequest("New Name"));

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.NotFound));
    }

    [TestCase("")]
    [TestCase("   ")]
    public async Task CreateOrganization_WithInvalidName_ShouldReturn400(
    string name)
    {
        using var response = await Client.PostAsJsonAsync(
            "/api/organizations",
            new CreateOrganizationRequest(name));

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest));

        var organizations = await Client.GetFromJsonAsync<List<OrganizationDto>>(
            "/api/organizations");

        Assert.That(organizations, Is.Empty);
    }

    [Test]
    public async Task GetOrganizations_WithPagination_ShouldReturnCorrectPage()
    {
        await CreateOrganizationAsync("Company C");
        await CreateOrganizationAsync("Company A");
        await CreateOrganizationAsync("Company B");

        var result = await Client.GetFromJsonAsync<List<OrganizationDto>>(
            "/api/organizations?skip=1&take=1");

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result![0].Name, Is.EqualTo("Company B"));
    }

    [TestCase(-1, 10)]
    [TestCase(0, 101)]
    public async Task GetOrganizations_WithInvalidPagination_ShouldReturn400(
    int skip,
    int take)
    {
        using var response = await Client.GetAsync(
            $"/api/organizations?skip={skip}&take={take}");

        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.BadRequest));
    }


}