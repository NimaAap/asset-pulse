using System.Net;
using System.Net.Http.Json;
using AssetPulse.Api.Contracts.Organizations;
using AssetPulse.Application.Organizations.Dtos;
using AssetPulse.IntegrationTests.Infrastructure;
using NUnit.Framework;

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
}