using DevDotnetSrTest.Application.Abstractions;
using DevDotnetSrTest.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace DevDotnetSrTest.Infra.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
