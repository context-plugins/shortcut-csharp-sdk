using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

/// <summary>
/// Emoji reaction on a comment.
/// </summary>
public record StoryReaction
{
    /// <summary>
    /// Emoji text of the reaction.
    /// </summary>
    [JsonPropertyName("emoji")]
    public required string Emoji
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Permissions who have reacted with this.
    /// </summary>
    [JsonPropertyName("permission_ids")]
    public required IReadOnlyList<Guid> PermissionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StoryReaction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Emoji.ValueEquals(other.Emoji)
            && PermissionIds.ValueEquals(other.PermissionIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Emoji);
        hash.AddValue(PermissionIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
