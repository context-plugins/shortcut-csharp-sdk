using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

/// <summary>
/// Epic Workflow is the array of defined Epic States. Epic Workflow can be queried using the API but must be updated in the Shortcut UI.
/// </summary>
public record EpicWorkflow
{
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
    /// The unique ID of the Epic Workflow.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; init; }

    /// <summary>
    /// The date the Epic Workflow was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The date the Epic Workflow was updated.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The unique ID of the default Epic State that new Epics are assigned by default.
    /// </summary>
    [JsonPropertyName("default_epic_state_id")]
    public required long DefaultEpicStateId { get; init; }

    /// <summary>
    /// A map of the Epic States in this Epic Workflow.
    /// </summary>
    [JsonPropertyName("epic_states")]
    public required IReadOnlyList<EpicState> EpicStates
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EpicWorkflow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntityType.ValueEquals(other.EntityType)
            && Id.ValueEquals(other.Id)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && DefaultEpicStateId.ValueEquals(other.DefaultEpicStateId)
            && EpicStates.ValueEquals(other.EpicStates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntityType);
        hash.AddValue(Id);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(DefaultEpicStateId);
        hash.AddValue(EpicStates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
