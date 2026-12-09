using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

public record CreateIteration
{
    /// <summary>
    /// An array of UUIDs for any Members you want to add as Followers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("follower_ids")]
    public IReadOnlyList<Guid>? FollowerIds { get; init; }

    /// <summary>
    /// An array of UUIDs for any Groups you want to add as Followers. Currently, only one Group association is presented in our web UI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group_ids")]
    public IReadOnlyList<Guid>? GroupIds { get; init; }

    /// <summary>
    /// An array of Labels attached to the Iteration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public IReadOnlyList<CreateLabelParams>? Labels { get; init; }

    /// <summary>
    /// The description of the Iteration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(100000)]
    public string? Description { get; init; }

    /// <summary>
    /// The name of this Iteration.
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(256, MinimumLength = 1)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date this Iteration begins, e.g. 2019-07-01.
    /// </summary>
    [JsonPropertyName("start_date")]
    [MinLength(1)]
    public required string StartDate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date this Iteration ends, e.g. 2019-07-01.
    /// </summary>
    [JsonPropertyName("end_date")]
    [MinLength(1)]
    public required string EndDate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateIteration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FollowerIds.ValueEquals(other.FollowerIds)
            && GroupIds.ValueEquals(other.GroupIds)
            && Labels.ValueEquals(other.Labels)
            && Description.ValueEquals(other.Description)
            && Name.ValueEquals(other.Name)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FollowerIds);
        hash.AddValue(GroupIds);
        hash.AddValue(Labels);
        hash.AddValue(Description);
        hash.AddValue(Name);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
