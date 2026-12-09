using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

/// <summary>
/// The results of the Objective search query.
/// </summary>
public record ObjectiveSearchResults
{
    /// <summary>
    /// The total number of matches for the search query. The first 1000 matches can be paged through via the API.
    /// </summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    /// <summary>
    /// A list of search results.
    /// </summary>
    [JsonPropertyName("data")]
    public required IReadOnlyList<ObjectiveSearchResult> Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL path and query string for the next page of search results.
    /// </summary>
    [JsonPropertyName("next")]
    public required string? Next { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ObjectiveSearchResults? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Total.ValueEquals(other.Total)
            && Data.ValueEquals(other.Data)
            && Next.ValueEquals(other.Next)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Total);
        hash.AddValue(Data);
        hash.AddValue(Next);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
