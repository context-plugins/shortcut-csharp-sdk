using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

/// <summary>
/// Results schema for paginated Epic listing.
/// </summary>
public record EpicPaginatedResults
{
    /// <summary>
    /// Array of Epic objects on the current page
    /// </summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<EpicSlim> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The next page number if there are more results, or null for the last page
    /// </summary>
    [JsonPropertyName("next")]
    public required long? Next { get; init; }

    /// <summary>
    /// The total number of Epics matching the query over all pages
    /// </summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EpicPaginatedResults? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Data.ValueEquals(other.Data)
            && Next.ValueEquals(other.Next)
            && Total.ValueEquals(other.Total)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Data);
        hash.AddValue(Next);
        hash.AddValue(Total);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
