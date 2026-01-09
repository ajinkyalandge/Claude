using AGDataRewards.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AGDataRewards.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Event> Events { get; }
    DbSet<Product> Products { get; }
    DbSet<PointTransaction> PointTransactions { get; }
    DbSet<Redemption> Redemptions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
