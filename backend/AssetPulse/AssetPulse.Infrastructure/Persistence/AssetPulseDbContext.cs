using AssetPulse.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace AssetPulse.Infrastructure.Persistence
{
    public class AssetPulseDbContext : DbContext
    {
        public AssetPulseDbContext(DbContextOptions<AssetPulseDbContext> options) : base(options)
        {

        }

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
