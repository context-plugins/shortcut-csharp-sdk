using ShortcutSoftware.Models.Enums;

namespace ShortcutSoftware.Requests.StoriesApi;

/// <summary>
/// The inputs of the DeleteMultipleStories operation.
/// </summary>
public sealed record DeleteMultipleStoriesRequest
{
    public required ContentType ContentType { get; init; }
}
