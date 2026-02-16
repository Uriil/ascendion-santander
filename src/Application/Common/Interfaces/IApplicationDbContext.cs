using Santander.TestTask.Domain.Entities;

namespace Santander.TestTask.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<HackerNewsItem> HackerNewsItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
