using AssetPulse.Application.Common.Interfaces.Events;
using AssetPulse.Application.Common.Interfaces.Persistence;
using AssetPulse.Application.Organizations.Interfaces;
using AssetPulse.Infrastructure.Events;
using AssetPulse.Infrastructure.Persistence;
using AssetPulse.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AssetPulse.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(
                connectionString);

            services.AddDbContext<AssetPulseDbContext>(options =>
            {
                options.UseNpgsql(connectionString);
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
            services.AddScoped<IOrganizationRepository, OrganizationRepository>();

            return services;
        }
    }
}
