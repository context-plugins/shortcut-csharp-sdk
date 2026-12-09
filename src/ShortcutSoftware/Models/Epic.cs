using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

/// <summary>
/// An Epic is a collection of stories that together might make up a release, a objective, or some other large initiative that you are working on.
/// </summary>
public record Epic
{
    /// <summary>
    /// The Shortcut application url for the Epic.
    /// </summary>
    [JsonPropertyName("app_url")]
    public required string AppUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Epic's description.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True/false boolean that indicates whether the Epic is archived or not.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }

    /// <summary>
    /// A true/false boolean indicating if the Epic has been started.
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
    /// An array of Labels attached to the Epic.
    /// </summary>
    [JsonPropertyName("labels")]
    public required IReadOnlyList<LabelSlim> Labels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>Deprecated:</c> use <c>member_mention_ids</c>.
    /// </summary>
    [JsonPropertyName("mention_ids")]
    public required IReadOnlyList<Guid> MentionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of Member IDs that have been mentioned in the Epic description.
    /// </summary>
    [JsonPropertyName("member_mention_ids")]
    public required IReadOnlyList<Guid> MemberMentionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array containing Group IDs and Group-owned story counts for the Epic's associated groups.
    /// </summary>
    [JsonPropertyName("associated_groups")]
    public required IReadOnlyList<EpicAssociatedGroup> AssociatedGroups
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IDs of Projects related to this Epic.
    /// </summary>
    [JsonPropertyName("project_ids")]
    public required IReadOnlyList<long> ProjectIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of stories in this epic which are not associated with a project.
    /// </summary>
    [JsonPropertyName("stories_without_projects")]
    public required long StoriesWithoutProjects { get; init; }

    /// <summary>
    /// A manual override for the time/date the Epic was completed.
    /// </summary>
    [JsonPropertyName("completed_at_override")]
    public required DateTimeOffset? CompletedAtOverride { get; init; }

    /// <summary>
    /// The ID of the associated productboard integration.
    /// </summary>
    [JsonPropertyName("productboard_plugin_id")]
    public required Guid? ProductboardPluginId { get; init; }

    /// <summary>
    /// The time/date the Epic was started.
    /// </summary>
    [JsonPropertyName("started_at")]
    public required DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The time/date the Epic was completed.
    /// </summary>
    [JsonPropertyName("completed_at")]
    public required DateTimeOffset? CompletedAt { get; init; }

    /// <summary>
    /// An array of IDs for Objectives to which this epic is related.
    /// </summary>
    [JsonPropertyName("objective_ids")]
    public required IReadOnlyList<long> ObjectiveIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Epic.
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
    /// A true/false boolean indicating if the Epic has been completed.
    /// </summary>
    [JsonPropertyName("completed")]
    public required bool Completed { get; init; }

    /// <summary>
    /// A nested array of threaded comments.
    /// </summary>
    [JsonPropertyName("comments")]
    public required IReadOnlyList<ThreadedComment> Comments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL of the associated productboard feature.
    /// </summary>
    [JsonPropertyName("productboard_url")]
    public required string? ProductboardUrl { get; init; }

    /// <summary>
    /// The Epic's planned start date.
    /// </summary>
    [JsonPropertyName("planned_start_date")]
    public required DateTimeOffset? PlannedStartDate { get; init; }

    /// <summary>
    /// <c>Deprecated</c> The workflow state that the Epic is in.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>Deprecated</c> The ID of the Objective this Epic is related to. Use <c>objective_ids</c>.
    /// </summary>
    [JsonPropertyName("milestone_id")]
    public required long? MilestoneId { get; init; }

    /// <summary>
    /// The ID of the Member that requested the epic.
    /// </summary>
    [JsonPropertyName("requested_by_id")]
    public required Guid RequestedById { get; init; }

    /// <summary>
    /// The ID of the Epic State.
    /// </summary>
    [JsonPropertyName("epic_state_id")]
    public required long EpicStateId { get; init; }

    /// <summary>
    /// An array of Label ids attached to the Epic.
    /// </summary>
    [JsonPropertyName("label_ids")]
    public required IReadOnlyList<long> LabelIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A manual override for the time/date the Epic was started.
    /// </summary>
    [JsonPropertyName("started_at_override")]
    public required DateTimeOffset? StartedAtOverride { get; init; }

    /// <summary>
    /// <c>Deprecated</c> The ID of the group to associate with the epic. Use <c>group_ids</c>.
    /// </summary>
    [JsonPropertyName("group_id")]
    public required Guid? GroupId { get; init; }

    /// <summary>
    /// The time/date the Epic was updated.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// An array of Group IDs that have been mentioned in the Epic description.
    /// </summary>
    [JsonPropertyName("group_mention_ids")]
    public required IReadOnlyList<Guid> GroupMentionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the associated productboard feature.
    /// </summary>
    [JsonPropertyName("productboard_id")]
    public required Guid? ProductboardId { get; init; }

    /// <summary>
    /// An array of UUIDs for any Members you want to add as Followers on this Epic.
    /// </summary>
    [JsonPropertyName("follower_ids")]
    public required IReadOnlyList<Guid> FollowerIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of UUIDS for Groups to which this Epic is related.
    /// </summary>
    [JsonPropertyName("group_ids")]
    public required IReadOnlyList<Guid> GroupIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of UUIDs for any members you want to add as Owners on this new Epic.
    /// </summary>
    [JsonPropertyName("owner_ids")]
    public required IReadOnlyList<Guid> OwnerIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This field can be set to another unique ID. In the case that the Epic has been imported from another tool, the ID in the other tool can be indicated here.
    /// </summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    /// <summary>
    /// The unique ID of the Epic.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("health")]
    public HealthVariantYpxjxw? Health { get; init; }

    /// <summary>
    /// The Epic's relative position in the Epic workflow state.
    /// </summary>
    [JsonPropertyName("position")]
    public required long Position { get; init; }

    /// <summary>
    /// The name of the associated productboard feature.
    /// </summary>
    [JsonPropertyName("productboard_name")]
    public required string? ProductboardName { get; init; }

    /// <summary>
    /// The Epic's deadline.
    /// </summary>
    [JsonPropertyName("deadline")]
    public required DateTimeOffset? Deadline { get; init; }

    [JsonPropertyName("stats")]
    public required StatsWithNumPointsDone Stats
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time/date the Epic was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset? CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Epic? other)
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
            && Labels.ValueEquals(other.Labels)
            && MentionIds.ValueEquals(other.MentionIds)
            && MemberMentionIds.ValueEquals(other.MemberMentionIds)
            && AssociatedGroups.ValueEquals(other.AssociatedGroups)
            && ProjectIds.ValueEquals(other.ProjectIds)
            && StoriesWithoutProjects.ValueEquals(other.StoriesWithoutProjects)
            && CompletedAtOverride.ValueEquals(other.CompletedAtOverride)
            && ProductboardPluginId.ValueEquals(other.ProductboardPluginId)
            && StartedAt.ValueEquals(other.StartedAt)
            && CompletedAt.ValueEquals(other.CompletedAt)
            && ObjectiveIds.ValueEquals(other.ObjectiveIds)
            && Name.ValueEquals(other.Name)
            && GlobalId.ValueEquals(other.GlobalId)
            && Completed.ValueEquals(other.Completed)
            && Comments.ValueEquals(other.Comments)
            && ProductboardUrl.ValueEquals(other.ProductboardUrl)
            && PlannedStartDate.ValueEquals(other.PlannedStartDate)
            && State.ValueEquals(other.State)
            && MilestoneId.ValueEquals(other.MilestoneId)
            && RequestedById.ValueEquals(other.RequestedById)
            && EpicStateId.ValueEquals(other.EpicStateId)
            && LabelIds.ValueEquals(other.LabelIds)
            && StartedAtOverride.ValueEquals(other.StartedAtOverride)
            && GroupId.ValueEquals(other.GroupId)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && GroupMentionIds.ValueEquals(other.GroupMentionIds)
            && ProductboardId.ValueEquals(other.ProductboardId)
            && FollowerIds.ValueEquals(other.FollowerIds)
            && GroupIds.ValueEquals(other.GroupIds)
            && OwnerIds.ValueEquals(other.OwnerIds)
            && ExternalId.ValueEquals(other.ExternalId)
            && Id.ValueEquals(other.Id)
            && Health.ValueEquals(other.Health)
            && Position.ValueEquals(other.Position)
            && ProductboardName.ValueEquals(other.ProductboardName)
            && Deadline.ValueEquals(other.Deadline)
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
        hash.AddValue(Labels);
        hash.AddValue(MentionIds);
        hash.AddValue(MemberMentionIds);
        hash.AddValue(AssociatedGroups);
        hash.AddValue(ProjectIds);
        hash.AddValue(StoriesWithoutProjects);
        hash.AddValue(CompletedAtOverride);
        hash.AddValue(ProductboardPluginId);
        hash.AddValue(StartedAt);
        hash.AddValue(CompletedAt);
        hash.AddValue(ObjectiveIds);
        hash.AddValue(Name);
        hash.AddValue(GlobalId);
        hash.AddValue(Completed);
        hash.AddValue(Comments);
        hash.AddValue(ProductboardUrl);
        hash.AddValue(PlannedStartDate);
        hash.AddValue(State);
        hash.AddValue(MilestoneId);
        hash.AddValue(RequestedById);
        hash.AddValue(EpicStateId);
        hash.AddValue(LabelIds);
        hash.AddValue(StartedAtOverride);
        hash.AddValue(GroupId);
        hash.AddValue(UpdatedAt);
        hash.AddValue(GroupMentionIds);
        hash.AddValue(ProductboardId);
        hash.AddValue(FollowerIds);
        hash.AddValue(GroupIds);
        hash.AddValue(OwnerIds);
        hash.AddValue(ExternalId);
        hash.AddValue(Id);
        hash.AddValue(Health);
        hash.AddValue(Position);
        hash.AddValue(ProductboardName);
        hash.AddValue(Deadline);
        hash.AddValue(Stats);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
