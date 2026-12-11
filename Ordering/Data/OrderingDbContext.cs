using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Ordering.Data;

public sealed class OrderingDbContext : DbContext
{
    public OrderingDbContext(DbContextOptions<OrderingDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderingDbContext).Assembly);

        // MassTransit Inbox and Outbox entity mappings
        modelBuilder.AddTransactionalOutboxEntities();
    }
}