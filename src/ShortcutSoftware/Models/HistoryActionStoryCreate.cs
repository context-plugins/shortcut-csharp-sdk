using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models.Enums;

namespace ShortcutSoftware.Models;

/// <summary>
/// An action representing a Story being created.
/// </summary>
public record HistoryActionStoryCreate
{
    /// <summary>
    /// The application URL of the Story.
    /// </summary>
    [JsonPropertyName("app_url")]
    [MaxLength(2048)]
    [RegularExpression("^https?://.+$")]
    public required string AppUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Whether or not the Story has been started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("started")]
    public bool? Started { get; init; }

    /// <summary>
    /// The type of entity referenced.
    /// </summary>
    [JsonPropertyName("entity_type")]
    public required string EntityType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of Task IDs on this Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("task_ids")]
    public IReadOnlyList<long>? TaskIds { get; init; }

    [JsonPropertyName("story_type")]
    public required StoryType1 StoryType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Story.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether or not the Story is completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completed")]
    public bool? Completed { get; init; }

    /// <summary>
    /// Whether or not the Story is blocking another Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blocker")]
    public bool? Blocker { get; init; }

    /// <summary>
    /// The Epic ID for this Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("epic_id")]
    public long? EpicId { get; init; }

    /// <summary>
    /// The ID of the Member that requested the Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requested_by_id")]
    public Guid? RequestedById { get; init; }

    /// <summary>
    /// The Iteration ID the Story is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iteration_id")]
    public long? IterationId { get; init; }

    /// <summary>
    /// An array of Labels IDs attached to the Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label_ids")]
    public IReadOnlyList<long>? LabelIds { get; init; }

    /// <summary>
    /// The Team IDs for the followers of the Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group_id")]
    public Guid? GroupId { get; init; }

    /// <summary>
    /// An array of Workflow State IDs attached to the Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflow_state_id")]
    public long? WorkflowStateId { get; init; }

    /// <summary>
    /// An array of Story IDs that are the object of a Story Link relationship.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("object_story_link_ids")]
    public IReadOnlyList<long>? ObjectStoryLinkIds { get; init; }

    /// <summary>
    /// An array of Member IDs for the followers of the Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("follower_ids")]
    public IReadOnlyList<Guid>? FollowerIds { get; init; }

    /// <summary>
    /// An array of Member IDs that are the owners of the Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owner_ids")]
    public IReadOnlyList<Guid>? OwnerIds { get; init; }

    /// <summary>
    /// An array of Custom Field Enum Value ids on this Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("custom_field_value_ids")]
    public IReadOnlyList<Guid>? CustomFieldValueIds { get; init; }

    /// <summary>
    /// The ID of the entity referenced.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; init; }

    /// <summary>
    /// The Story's Parent ID (only applicable if Story is a Sub-task)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parent_story_id")]
    public long? ParentStoryId { get; init; }

    /// <summary>
    /// The estimate (or point value) for the Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimate")]
    public long? Estimate { get; init; }

    /// <summary>
    /// An array of Story IDs that are the subject of a Story Link relationship.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject_story_link_ids")]
    public IReadOnlyList<long>? SubjectStoryLinkIds { get; init; }

    /// <summary>
    /// The action of the entity referenced.
    /// </summary>
    [JsonPropertyName("action")]
    public string Action { get; } = "create";

    /// <summary>
    /// Whether or not the Story is blocked by another Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blocked")]
    public bool? Blocked { get; init; }

    /// <summary>
    /// The Project ID of the Story is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("project_id")]
    public long? ProjectId { get; init; }

    /// <summary>
    /// The timestamp representing the Story's deadline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deadline")]
    public string? Deadline { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HistoryActionStoryCreate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppUrl.ValueEquals(other.AppUrl)
            && Description.ValueEquals(other.Description)
            && Started.ValueEquals(other.Started)
            && EntityType.ValueEquals(other.EntityType)
            && TaskIds.ValueEquals(other.TaskIds)
            && StoryType.ValueEquals(other.StoryType)
            && Name.ValueEquals(other.Name)
            && Completed.ValueEquals(other.Completed)
            && Blocker.ValueEquals(other.Blocker)
            && EpicId.ValueEquals(other.EpicId)
            && RequestedById.ValueEquals(other.RequestedById)
            && IterationId.ValueEquals(other.IterationId)
            && LabelIds.ValueEquals(other.LabelIds)
            && GroupId.ValueEquals(other.GroupId)
            && WorkflowStateId.ValueEquals(other.WorkflowStateId)
            && ObjectStoryLinkIds.ValueEquals(other.ObjectStoryLinkIds)
            && FollowerIds.ValueEquals(other.FollowerIds)
            && OwnerIds.ValueEquals(other.OwnerIds)
            && CustomFieldValueIds.ValueEquals(other.CustomFieldValueIds)
            && Id.ValueEquals(other.Id)
            && ParentStoryId.ValueEquals(other.ParentStoryId)
            && Estimate.ValueEquals(other.Estimate)
            && SubjectStoryLinkIds.ValueEquals(other.SubjectStoryLinkIds)
            && Action.ValueEquals(other.Action)
            && Blocked.ValueEquals(other.Blocked)
            && ProjectId.ValueEquals(other.ProjectId)
            && Deadline.ValueEquals(other.Deadline)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AppUrl);
        hash.AddValue(Description);
        hash.AddValue(Started);
        hash.AddValue(EntityType);
        hash.AddValue(TaskIds);
        hash.AddValue(StoryType);
        hash.AddValue(Name);
        hash.AddValue(Completed);
        hash.AddValue(Blocker);
        hash.AddValue(EpicId);
        hash.AddValue(RequestedById);
        hash.AddValue(IterationId);
        hash.AddValue(LabelIds);
        hash.AddValue(GroupId);
        hash.AddValue(WorkflowStateId);
        hash.AddValue(ObjectStoryLinkIds);
        hash.AddValue(FollowerIds);
        hash.AddValue(OwnerIds);
        hash.AddValue(CustomFieldValueIds);
        hash.AddValue(Id);
        hash.AddValue(ParentStoryId);
        hash.AddValue(Estimate);
        hash.AddValue(SubjectStoryLinkIds);
        hash.AddValue(Action);
        hash.AddValue(Blocked);
        hash.AddValue(ProjectId);
        hash.AddValue(Deadline);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
