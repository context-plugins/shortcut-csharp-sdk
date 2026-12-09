using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

/// <summary>
/// (Deprecated) A Milestone is a collection of Epics that represent a release or some other large initiative that you are working on. Milestones have become Objectives, so you should use Objective-related API resources instead of Milestone ones.
/// </summary>
public record Milestone
{
    /// <summary>
    /// The Shortcut application url for the Milestone.
    /// </summary>
    [JsonPropertyName("app_url")]
    public required string AppUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Milestone's description.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A boolean indicating whether the Milestone has been archived or not.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }

    /// <summary>
    /// A true/false boolean indicating if the Milestone has been started.
    /// </summary>
    [JsonPropertyName("started")]
    public required bool Started { get; init; }

    /// <summary>
    /// A string description of this resource.
    /// </summary>
    [JsonPropertyName("entity_type")]
    public required string EntityType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A manual override for the time/date the Milestone was completed.
    /// </summary>
    [JsonPropertyName("completed_at_override")]
    public required DateTimeOffset? CompletedAtOverride { get; init; }

    /// <summary>
    /// The time/date the Milestone was started.
    /// </summary>
    [JsonPropertyName("started_at")]
    public required DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The time/date the Milestone was completed.
    /// </summary>
    [JsonPropertyName("completed_at")]
    public required DateTimeOffset? CompletedAt { get; init; }

    /// <summary>
    /// The name of the Milestone.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("global_id")]
    public required string GlobalId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A true/false boolean indicating if the Milestone has been completed.
    /// </summary>
    [JsonPropertyName("completed")]
    public required bool Completed { get; init; }

    /// <summary>
    /// The workflow state that the Milestone is in.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A manual override for the time/date the Milestone was started.
    /// </summary>
    [JsonPropertyName("started_at_override")]
    public required DateTimeOffset? StartedAtOverride { get; init; }

    /// <summary>
    /// The time/date the Milestone was updated.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// An array of Categories attached to the Milestone.
    /// </summary>
    [JsonPropertyName("categories")]
    public required IReadOnlyList<Category> Categories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID of the Milestone.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; init; }

    /// <summary>
    /// The IDs of the Key Results associated with the Objective.
    /// </summary>
    [JsonPropertyName("key_result_ids")]
    public required IReadOnlyList<Guid> KeyResultIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A number representing the position of the Milestone in relation to every other Milestone within the Workspace.
    /// </summary>
    [JsonPropertyName("position")]
    public required long Position { get; init; }

    [JsonPropertyName("stats")]
    public required Stats Stats
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time/date the Milestone was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Milestone? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppUrl.ValueEquals(other.AppUrl)
            && Description.ValueEquals(other.Description)
            && Archived.ValueEquals(other.Archived)
            && Started.ValueEquals(other.Started)
            && EntityType.ValueEquals(other.EntityType)
            && CompletedAtOverride.ValueEquals(other.CompletedAtOverride)
            && StartedAt.ValueEquals(other.StartedAt)
            && CompletedAt.ValueEquals(other.CompletedAt)
            && Name.ValueEquals(other.Name)
            && GlobalId.ValueEquals(other.GlobalId)
            && Completed.ValueEquals(other.Completed)
            && State.ValueEquals(other.State)
            && StartedAtOverride.ValueEquals(other.StartedAtOverride)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Categories.ValueEquals(other.Categories)
            && Id.ValueEquals(other.Id)
            && KeyResultIds.ValueEquals(other.KeyResultIds)
            && Position.ValueEquals(other.Position)
            && Stats.ValueEquals(other.Stats)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AppUrl);
        hash.AddValue(Description);
        hash.AddValue(Archived);
        hash.AddValue(Started);
        hash.AddValue(EntityType);
        hash.AddValue(CompletedAtOverride);
        hash.AddValue(StartedAt);
        hash.AddValue(CompletedAt);
        hash.AddValue(Name);
        hash.AddValue(GlobalId);
        hash.AddValue(Completed);
        hash.AddValue(State);
        hash.AddValue(StartedAtOverride);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Categories);
        hash.AddValue(Id);
        hash.AddValue(KeyResultIds);
        hash.AddValue(Position);
        hash.AddValue(Stats);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
