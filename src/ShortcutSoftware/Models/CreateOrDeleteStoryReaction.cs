using System;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

public record CreateOrDeleteStoryReaction
{
    /// <summary>
    /// The emoji short-code to add / remove. E.g. <c>:thumbsup::skin-tone-4:</c>.
    /// </summary>
    [JsonPropertyName("emoji")]
    public required string Emoji
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
