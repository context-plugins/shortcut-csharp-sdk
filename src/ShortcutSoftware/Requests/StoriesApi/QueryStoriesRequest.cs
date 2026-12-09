using ShortcutSoftware.Models;

namespace ShortcutSoftware.Requests.StoriesApi;

/// <summary>
/// The inputs of the QueryStories operation.
/// </summary>
public sealed record QueryStoriesRequest
{
    public required SearchStories Body { get; init; }
}
