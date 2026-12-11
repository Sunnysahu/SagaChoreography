using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Shipping.Data
{
    public sealed class ShippingDbContext : DbContext
    {
        public ShippingDbContext(
            DbContextOptions<ShippingDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ShippingDbContext).Assembly);

            modelBuilder.AddTransactionalOutboxEntities();
        }
    }
}
