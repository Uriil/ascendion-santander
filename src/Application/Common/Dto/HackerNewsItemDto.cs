namespace Santander.TestTask.Application.Common.Dto;

public record HackerNewsItemDto
{
    public required string Title { get; init; }

    public required string PostedBy { get; init; }

    public string? Uri { get; init; }

    public required int Score { get; init; }

    public required int CommentCount { get; init; }

    public required DateTimeOffset Time { get; init; }
}
