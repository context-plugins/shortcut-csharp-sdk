using ShortcutSoftware.Models;

namespace ShortcutSoftware.Requests.StoriesApi;

/// <summary>
/// The inputs of the CreateStory operation.
/// </summary>
public sealed record CreateStoryRequest
{
    /// <summary>
    /// Request parameters for creating a story.
    /// </summary>
    public required ApiV3StoriesRequest Body { get; init; }
}
