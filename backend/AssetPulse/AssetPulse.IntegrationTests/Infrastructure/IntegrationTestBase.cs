using AssetPulse.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace AssetPulse.IntegrationTests.Infrastructure;

public abstract class IntegrationTestBase
{
    private PostgreSqlContainer? _container;
    private CustomWebApplicationFactory? _factory;
    protected IServiceProvider Services => _factory!.Services;

    protected HttpClient Client { get; private set; } = null!;

    [OneTimeSetUp]
    public async Task InitializeAsync()
    {
        _container = new PostgreSqlBuilder("postgres:17")
            .WithDatabase("assetpulse_test")
            .WithUsername("assetpulse_test")
            .WithPassword(Guid.NewGuid().ToString("N"))
            .Build();

        await _container.StartAsync();

        var connectionString = _container.GetConnectionString();

        _factory = new CustomWebApplicationFactory(connectionString);

        await using var scope = _factory.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AssetPulseDbContext>();

        if (dbContext.Database.GetConnectionString() != connectionString)
        {
            throw new InvalidOperationException(
                "Integration tests are not connected to the test database.");
        }

        await dbContext.Database.MigrateAsync();

        Client = _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    [OneTimeTearDown]
    public async Task CleanupAsync()
    {
        Client?.Dispose();

        if (_factory is not null)
            await _factory.DisposeAsync();

        if (_container is not null)
            await _container.DisposeAsync();
    }
}