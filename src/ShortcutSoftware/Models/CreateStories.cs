using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

public record CreateStories
{
    /// <summary>
    /// An array of stories to be created.
    /// </summary>
    [JsonPropertyName("stories")]
    public required IReadOnlyList<CreateStoryParams> Stories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateStories? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Stories.ValueEquals(other.Stories)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Stories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
