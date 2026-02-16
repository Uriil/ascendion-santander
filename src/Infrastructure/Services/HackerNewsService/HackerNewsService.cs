using System.Net.Http.Json;
using AutoMapper;
using Santander.TestTask.Application.Common.Interfaces;
using Santander.TestTask.Domain.Entities;

namespace Santander.TestTask.Infrastructure.Services.HackerNewsService;

public class HackerNewsService(HttpClient httpClient, IMapper mapper) : IHackerNewsService
{
    public async Task<List<int>> GetBestStoryIdsAsync(CancellationToken ct)
    {
        var response = await httpClient.GetFromJsonAsync<List<int>>("v0/beststories.json", ct);
        return response!;
    }

    public async Task<HackerNewsItem> GetStoryAsync(int id, CancellationToken ct)
    {
        var response = await httpClient.GetFromJsonAsync<HackerNewsItemResponse>($"v0/item/{id}.json", ct);
        return mapper.Map<HackerNewsItem>(response);
    }
}
