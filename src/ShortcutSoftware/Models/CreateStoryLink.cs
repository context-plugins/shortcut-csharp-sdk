using System;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models.Enums;

namespace ShortcutSoftware.Models;

public record CreateStoryLink
{
    [JsonPropertyName("verb")]
    public required Verb Verb
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the subject Story.
    /// </summary>
    [JsonPropertyName("subject_id")]
    public required long SubjectId { get; init; }

    /// <summary>
    /// The ID of the object Story.
    /// </summary>
    [JsonPropertyName("object_id")]
    public required long ObjectId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
