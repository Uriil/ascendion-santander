using Microsoft.Extensions.Caching.Memory;
using Santander.TestTask.Application.Common.Dto;
using Santander.TestTask.Application.Common.Interfaces;

namespace Santander.TestTask.Application.HackerNews.Queries.GetTopN;

public class GetTopNQuery : IRequest<IReadOnlyCollection<HackerNewsItemDto>>
{
    public required int TopN { get; set; }
}

public class GetQuoteQueryHandler(IApplicationDbContext context, IMapper mapper, IMemoryCache memoryCache, int interval) : IRequestHandler<GetTopNQuery, IReadOnlyCollection<HackerNewsItemDto>>
{
    public async Task<IReadOnlyCollection<HackerNewsItemDto>> Handle(GetTopNQuery request, CancellationToken cancellationToken)
    {
        const string cacheKey = "all-top-stories";
        var bestStories = await memoryCache.GetOrCreateAsync(cacheKey, async entry =>
        {
            var bestStories = await context.HackerNewsItems.AsNoTracking().OrderByDescending(p => p.Score).ToListAsync(cancellationToken);
            var result = mapper.Map<List<HackerNewsItemDto>>(bestStories);
            entry.SetAbsoluteExpiration(TimeSpan.FromSeconds(interval));
            return result;
        });
        
        var topNStories = bestStories!.Take(request.TopN).ToList();

        return topNStories;
    }
}
