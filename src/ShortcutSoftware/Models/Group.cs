using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

/// <summary>
/// A Group.
/// </summary>
public record Group
{
    /// <summary>
    /// The Shortcut application url for the Group.
    /// </summary>
    [JsonPropertyName("app_url")]
    public required string AppUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the Group.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether or not the Group is archived.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }

    /// <summary>
    /// A string description of this resource.
    /// </summary>
    [JsonPropertyName("entity_type")]
    public required string EntityType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("card_aging_mode")]
    public required JsonElement CardAgingMode { get; init; }

    /// <summary>
    /// The hex color to be displayed with the Group (for example, "#ff0000").
    /// </summary>
    [JsonPropertyName("color")]
    [MinLength(1)]
    [RegularExpression("^#[a-fA-F0-9]{6}$")]
    public required string? Color { get; init; }

    /// <summary>
    /// The number of days an in-progress Story can go without activity before it is considered stale.
    /// </summary>
    [JsonPropertyName("card_aging_threshold_days")]
    public required long? CardAgingThresholdDays { get; init; }

    /// <summary>
    /// The number of stories assigned to the group which are in a started workflow state.
    /// </summary>
    [JsonPropertyName("num_stories_started")]
    public required long NumStoriesStarted { get; init; }

    /// <summary>
    /// The mention name of the Group.
    /// </summary>
    [JsonPropertyName("mention_name")]
    [MinLength(1)]
    [RegularExpression("^[a-z0-9\\-\\_\\.]+$")]
    public required string MentionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Group.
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

    [JsonPropertyName("color_key")]
    public required JsonElement ColorKey { get; init; }

    /// <summary>
    /// The total number of stories assigned to the group.
    /// </summary>
    [JsonPropertyName("num_stories")]
    public required long NumStories { get; init; }

    /// <summary>
    /// The number of epics assigned to the group which are in the started workflow state.
    /// </summary>
    [JsonPropertyName("num_epics_started")]
    public required long NumEpicsStarted { get; init; }

    /// <summary>
    /// The last instant when this group was updated.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The number of stories assigned to the group which are in a backlog workflow state.
    /// </summary>
    [JsonPropertyName("num_stories_backlog")]
    public required long NumStoriesBacklog { get; init; }

    /// <summary>
    /// The id of the Group.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("display_icon")]
    public required DisplayIcon DisplayIcon
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the default workflow for stories created in this group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("default_workflow_id")]
    public long? DefaultWorkflowId { get; init; }

    /// <summary>
    /// The Member IDs contain within the Group.
    /// </summary>
    [JsonPropertyName("member_ids")]
    public required IReadOnlyList<Guid> MemberIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Workflow IDs contained within the Group.
    /// </summary>
    [JsonPropertyName("workflow_ids")]
    public required IReadOnlyList<long> WorkflowIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The instant when this group was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Group? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppUrl.ValueEquals(other.AppUrl)
            && Description.ValueEquals(other.Description)
            && Archived.ValueEquals(other.Archived)
            && EntityType.ValueEquals(other.EntityType)
            && CardAgingMode.ValueEquals(other.CardAgingMode)
            && Color.ValueEquals(other.Color)
            && CardAgingThresholdDays.ValueEquals(other.CardAgingThresholdDays)
            && NumStoriesStarted.ValueEquals(other.NumStoriesStarted)
            && MentionName.ValueEquals(other.MentionName)
            && Name.ValueEquals(other.Name)
            && GlobalId.ValueEquals(other.GlobalId)
            && ColorKey.ValueEquals(other.ColorKey)
            && NumStories.ValueEquals(other.NumStories)
            && NumEpicsStarted.ValueEquals(other.NumEpicsStarted)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && NumStoriesBacklog.ValueEquals(other.NumStoriesBacklog)
            && Id.ValueEquals(other.Id)
            && DisplayIcon.ValueEquals(other.DisplayIcon)
            && DefaultWorkflowId.ValueEquals(other.DefaultWorkflowId)
            && MemberIds.ValueEquals(other.MemberIds)
            && WorkflowIds.ValueEquals(other.WorkflowIds)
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
        hash.AddValue(EntityType);
        hash.AddValue(CardAgingMode);
        hash.AddValue(Color);
        hash.AddValue(CardAgingThresholdDays);
        hash.AddValue(NumStoriesStarted);
        hash.AddValue(MentionName);
        hash.AddValue(Name);
        hash.AddValue(GlobalId);
        hash.AddValue(ColorKey);
        hash.AddValue(NumStories);
        hash.AddValue(NumEpicsStarted);
        hash.AddValue(UpdatedAt);
        hash.AddValue(NumStoriesBacklog);
        hash.AddValue(Id);
        hash.AddValue(DisplayIcon);
        hash.AddValue(DefaultWorkflowId);
        hash.AddValue(MemberIds);
        hash.AddValue(WorkflowIds);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
