using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

/// <summary>
/// Workflow is the array of defined Workflow States. Workflow can be queried using the API but must be updated in the Shortcut UI.
/// </summary>
public record Workflow
{
    /// <summary>
    /// A description of the workflow.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// An array of IDs of projects within the Workflow.
    /// </summary>
    [JsonPropertyName("project_ids")]
    public required IReadOnlyList<double> ProjectIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map of the states in this Workflow.
    /// </summary>
    [JsonPropertyName("states")]
    public required IReadOnlyList<WorkflowState> States
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the workflow.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date the Workflow was updated.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// Indicates if an owner is automatically assigned when an unowned story is started.
    /// </summary>
    [JsonPropertyName("auto_assign_owner")]
    public required bool AutoAssignOwner { get; init; }

    /// <summary>
    /// The unique ID of the Workflow.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; init; }

    /// <summary>
    /// The ID of the team the workflow belongs to.
    /// </summary>
    [JsonPropertyName("team_id")]
    public required long TeamId { get; init; }

    /// <summary>
    /// The date the Workflow was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The unique ID of the default state that new Stories are entered into.
    /// </summary>
    [JsonPropertyName("default_state_id")]
    public required long DefaultStateId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Workflow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && EntityType.ValueEquals(other.EntityType)
            && ProjectIds.ValueEquals(other.ProjectIds)
            && States.ValueEquals(other.States)
            && Name.ValueEquals(other.Name)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AutoAssignOwner.ValueEquals(other.AutoAssignOwner)
            && Id.ValueEquals(other.Id)
            && TeamId.ValueEquals(other.TeamId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && DefaultStateId.ValueEquals(other.DefaultStateId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(EntityType);
        hash.AddValue(ProjectIds);
        hash.AddValue(States);
        hash.AddValue(Name);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AutoAssignOwner);
        hash.AddValue(Id);
        hash.AddValue(TeamId);
        hash.AddValue(CreatedAt);
        hash.AddValue(DefaultStateId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
