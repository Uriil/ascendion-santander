using System.Collections.Concurrent;
using Santander.TestTask.Application.Common.Interfaces;
using Santander.TestTask.Domain.Entities;

namespace Santander.TestTask.Application.HackerNews.Commands.DownloadBestStories;

public class DownloadTopStoriesCommand : IRequest;

public class DownloadTopStoriesCommandHandler(IApplicationDbContext context, IHackerNewsService hackerNewsService, int maxDegreeOfParallelism) : IRequestHandler<DownloadTopStoriesCommand>
{
    public async Task Handle(DownloadTopStoriesCommand request, CancellationToken cancellationToken)
    {
        List<HackerNewsItem> stories = await GetStoriesAsync(cancellationToken);
        
        await SyncStoriesAsync(cancellationToken, stories);
    }

    private async Task SyncStoriesAsync(CancellationToken cancellationToken, List<HackerNewsItem> stories)
    {
        var currentStories = await context.HackerNewsItems.ToListAsync(cancellationToken);
        
        // add
        foreach (var story in stories.Where(s => currentStories.All(p => p.Id != s.Id)))
        {
            context.HackerNewsItems.Add(story);
        }

        // update
        foreach (var story in currentStories.Join(stories, p=>p.HackerNewsId, p=>p.HackerNewsId, (currentItem, newItem) => new {Current = currentItem, New = newItem}))
        {
            story.Current.Title = story.New.Title;
            story.Current.CommentsCount = story.New.CommentsCount;
            story.Current.Score = story.New.Score;
            story.Current.Comments = story.New.Comments;
            story.Current.Url = story.New.Url;
            story.Current.By = story.New.By;
            story.Current.Type = story.New.Type;
            story.Current.Time = story.New.Time;
        }

        // delete
        foreach (var story in currentStories.Where(s => stories.All(p => p.Id != s.Id)))
        {
            context.HackerNewsItems.Remove(story);
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<List<HackerNewsItem>> GetStoriesAsync(CancellationToken cancellationToken)
    {
        var topStories = await hackerNewsService.GetBestStoryIdsAsync(cancellationToken);

        var storiesBag = new ConcurrentBag<HackerNewsItem>();

        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = maxDegreeOfParallelism,
            CancellationToken = cancellationToken
        };

        await Parallel.ForEachAsync(topStories, options, async (id, ct) =>
        {
            var story = await hackerNewsService.GetStoryAsync(id, ct);
            storiesBag.Add(story);
        });

        var stories = storiesBag.ToList();
        return stories;
    }
}
