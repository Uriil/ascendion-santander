using System.Reflection;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Santander.TestTask.Application.Common.Behaviours;
using Santander.TestTask.Application.Common.Dto;
using Santander.TestTask.Application.Common.Interfaces;
using Santander.TestTask.Application.HackerNews.Commands.DownloadBestStories;
using Santander.TestTask.Application.HackerNews.Queries.GetTopN;

namespace Santander.TestTask.Application;

public static class DependencyInjection
{
    public static void AddApplicationServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddAutoMapper(cfg => 
            cfg.AddMaps(Assembly.GetExecutingAssembly()));

        var cacheInterval = builder.Configuration.GetValue<int>("LocalCacheDurationInSeconds");
        builder.Services.AddTransient<IRequestHandler<GetTopNQuery, IReadOnlyCollection<HackerNewsItemDto>>, GetQuoteQueryHandler>(
            sp => new GetQuoteQueryHandler(sp.GetRequiredService<IApplicationDbContext>(), sp.GetRequiredService<IMapper>(), 
                sp.GetRequiredService<IMemoryCache>(), cacheInterval));

        var maxDegreeOfParallelism = builder.Configuration.GetValue<int>("MaxDegreeOfParallelism");
        builder.Services.AddTransient<IRequestHandler<DownloadTopStoriesCommand>, DownloadTopStoriesCommandHandler>(
            sp => new DownloadTopStoriesCommandHandler(sp.GetRequiredService<IApplicationDbContext>(), sp.GetRequiredService<IHackerNewsService>(),
                maxDegreeOfParallelism));


        builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

        builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        builder.Services.AddMediatR(cfg => {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.AddOpenRequestPreProcessor(typeof(LoggingBehaviour<>));
            cfg.AddOpenBehavior(typeof(UnhandledExceptionBehaviour<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
        });
    }
}
