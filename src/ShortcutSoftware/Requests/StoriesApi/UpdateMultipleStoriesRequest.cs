using ShortcutSoftware.Models;

namespace ShortcutSoftware.Requests.StoriesApi;

/// <summary>
/// The inputs of the UpdateMultipleStories operation.
/// </summary>
public sealed record UpdateMultipleStoriesRequest
{
    public required UpdateStories Body { get; init; }
}
