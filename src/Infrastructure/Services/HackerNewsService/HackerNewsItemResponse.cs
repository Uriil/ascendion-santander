using System.Text.Json.Serialization;

namespace Santander.TestTask.Infrastructure.Services.HackerNewsService;

public record HackerNewsItemResponse
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("by")]
    public required string By { get; init; }

    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("url")]
    public string? Url { get; init; }

    [JsonPropertyName("score")]
    public int Score { get; init; }

    [JsonPropertyName("descendants")]
    public int Descendants { get; init; }

    [JsonPropertyName("kids")]
    public IReadOnlyList<int> Kids { get; init; } = Array.Empty<int>();

    [JsonPropertyName("time")]
    public required long Time { get; init; }
}
