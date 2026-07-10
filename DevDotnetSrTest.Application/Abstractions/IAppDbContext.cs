using DevDotnetSrTest.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace DevDotnetSrTest.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Order> Orders { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
