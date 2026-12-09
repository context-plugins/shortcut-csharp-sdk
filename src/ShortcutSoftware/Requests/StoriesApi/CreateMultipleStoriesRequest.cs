using ShortcutSoftware.Models;

namespace ShortcutSoftware.Requests.StoriesApi;

/// <summary>
/// The inputs of the CreateMultipleStories operation.
/// </summary>
public sealed record CreateMultipleStoriesRequest
{
    public required CreateStories Body { get; init; }
}
