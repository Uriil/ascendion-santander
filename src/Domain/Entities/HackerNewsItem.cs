namespace Santander.TestTask.Domain.Entities;

public record HackerNewsItem
{
    public int Id { get; init; }

    public required int HackerNewsId { get; set; }

    public required string Title { get; set; }

    public required string By { get; set; }

    public required string Type { get; set; }

    public string? Url { get; set; }

    public int Score { get; set; }

    public int CommentsCount { get; set; }

    public required string Comments { get; set; }

    public required DateTimeOffset Time { get; set; }
}
