using Santander.TestTask.Domain.Entities;

namespace Santander.TestTask.Application.Common.Interfaces;

public interface IHackerNewsService
{
    Task<List<int>> GetBestStoryIdsAsync(CancellationToken ct);
    Task<HackerNewsItem> GetStoryAsync(int id, CancellationToken ct);
}
