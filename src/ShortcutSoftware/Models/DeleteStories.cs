using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Core.Validation.Attributes;

namespace ShortcutSoftware.Models;

public record DeleteStories
{
    /// <summary>
    /// An array of IDs of Stories to delete.
    /// </summary>
    [JsonPropertyName("story_ids")]
    [UniqueItems]
    public required IReadOnlyList<long> StoryIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteStories? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StoryIds.ValueEquals(other.StoryIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StoryIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
