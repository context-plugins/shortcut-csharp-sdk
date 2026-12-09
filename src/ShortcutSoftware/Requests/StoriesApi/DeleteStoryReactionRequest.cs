using ShortcutSoftware.Models.Enums;

namespace ShortcutSoftware.Requests.StoriesApi;

/// <summary>
/// The inputs of the DeleteStoryReaction operation.
/// </summary>
public sealed record DeleteStoryReactionRequest
{
    /// <summary>
    /// The ID of the Story that the Comment is in.
    /// </summary>
    public required long StoryPublicId { get; init; }

    /// <summary>
    /// The ID of the Comment.
    /// </summary>
    public required long CommentPublicId { get; init; }

    public required ContentType ContentType { get; init; }
}
