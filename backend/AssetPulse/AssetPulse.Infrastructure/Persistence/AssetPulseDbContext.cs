using AssetPulse.Domain.Common;
using AssetPulse.Domain.Organizations;
using Microsoft.EntityFrameworkCore;

namespace AssetPulse.Infrastructure.Persistence
{
    public class AssetPulseDbContext : DbContext
    {
        public AssetPulseDbContext(DbContextOptions<AssetPulseDbContext> options) : base(options)
        {

        }

        public DbSet<Organization> Organizations => Set<Organization>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssetPulseDbContext).Assembly);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes().ToArray())
            {
                if (typeof(AggregateRoot)
                    .IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType).Ignore(nameof(AggregateRoot.DomainEvents));
                }
            }
        }
    }
}
