using Delivery.Core.Entities;
using Delivery.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Delivery.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Order> Orders => Set<Order>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
        base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration<Order>(
            new OrderConfiguration());
    }
    
}
