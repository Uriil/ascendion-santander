using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;
using Santander.TestTask.Application.Common.Dto;
using Santander.TestTask.Application.HackerNews.Queries.GetTopN;
using Santander.TestTask.Web.Settings;

namespace Santander.TestTask.Web.Endpoints;

public class HackerNews : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder, IServiceProvider services)
    {
        var settings = services.GetRequiredService<IOptions<WebCacheSettings>>().Value;
        groupBuilder.MapGet(GetTopNAsync, "top-n/{TopN}").CacheOutput(p=> p.Expire(TimeSpan.FromSeconds(settings.DurationInSeconds)));
    }

    public async Task<Ok<IReadOnlyCollection<HackerNewsItemDto>>> GetTopNAsync(ISender sender, [AsParameters] GetTopNQuery query)
    {
        var result = await sender.Send(query);

        return TypedResults.Ok(result);
    }
}
