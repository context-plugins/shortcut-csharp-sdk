using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

public record CustomFieldValueIds
{
    /// <summary>
    /// The values that have been added.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adds")]
    public IReadOnlyList<Guid>? Adds { get; init; }

    /// <summary>
    /// The values that have been removed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removes")]
    public IReadOnlyList<Guid>? Removes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomFieldValueIds? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Adds.ValueEquals(other.Adds)
            && Removes.ValueEquals(other.Removes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Adds);
        hash.AddValue(Removes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
