using DevDotnetSrTest.Application.Abstractions;
using DevDotnetSrTest.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace DevDotnetSrTest.UnitTests.Application;

public sealed class TestAppDbContext(DbContextOptions<TestAppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(builder =>
        {
            builder.HasKey(order => order.Id);
            builder.Property(order => order.CustomerId).IsRequired();
            builder.Property(order => order.Status).HasConversion<int>().IsRequired();
            builder.Property(order => order.CreatedAt).IsRequired();
            builder.Ignore(order => order.TotalAmount);
            builder.HasMany(order => order.Items)
                .WithOne()
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Navigation(order => order.Items)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<OrderItem>(builder =>
        {
            builder.HasKey(item => item.Id);
            builder.Property(item => item.ProductName).IsRequired().HasMaxLength(200);
            builder.Property(item => item.Quantity).IsRequired();
            builder.Property(item => item.UnitPrice).IsRequired();
            builder.Ignore(item => item.LineTotal);
        });
    }
}
