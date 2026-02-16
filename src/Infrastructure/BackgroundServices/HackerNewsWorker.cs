using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Santander.TestTask.Application.HackerNews.Commands.DownloadBestStories;

namespace Santander.TestTask.Infrastructure.BackgroundServices;

public class HackerNewsWorker(IServiceProvider serviceProvider, ILogger<HackerNewsWorker> logger, int syncInterval) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                await mediator.Send(new DownloadTopStoriesCommand(), stoppingToken);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Failed to download best stories");
            }

            await Task.Delay(TimeSpan.FromSeconds(syncInterval), stoppingToken);
        }
    }
}
