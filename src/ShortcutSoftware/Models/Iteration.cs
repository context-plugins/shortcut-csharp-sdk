using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

/// <summary>
/// An Iteration is a defined, time-boxed period of development for a collection of Stories. See https://help.shortcut.com/hc/en-us/articles/360028953452-Iterations-Overview for more information.
/// </summary>
public record Iteration
{
    /// <summary>
    /// The Shortcut application url for the Iteration.
    /// </summary>
    [JsonPropertyName("app_url")]
    public required string AppUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the iteration.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A string description of this resource
    /// </summary>
    [JsonPropertyName("entity_type")]
    public required string EntityType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of labels attached to the iteration.
    /// </summary>
    [JsonPropertyName("labels")]
    public required IReadOnlyList<Label> Labels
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
    /// An array of Member IDs that have been mentioned in the Story description.
    /// </summary>
    [JsonPropertyName("member_mention_ids")]
    public required IReadOnlyList<Guid> MemberMentionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array containing Group IDs and Group-owned story counts for the Iteration's associated groups.
    /// </summary>
    [JsonPropertyName("associated_groups")]
    public required IReadOnlyList<EpicAssociatedGroup> AssociatedGroups
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the iteration.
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
    /// An array of label ids attached to the iteration.
    /// </summary>
    [JsonPropertyName("label_ids")]
    public required IReadOnlyList<long> LabelIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The instant when this iteration was last updated.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// An array of Group IDs that have been mentioned in the Story description.
    /// </summary>
    [JsonPropertyName("group_mention_ids")]
    public required IReadOnlyList<Guid> GroupMentionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date this iteration ends.
    /// </summary>
    [JsonPropertyName("end_date")]
    public required DateTimeOffset EndDate { get; init; }

    /// <summary>
    /// An array of UUIDs for any Members listed as Followers.
    /// </summary>
    [JsonPropertyName("follower_ids")]
    public required IReadOnlyList<Guid> FollowerIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of UUIDs for any Groups you want to add as Followers. Currently, only one Group association is presented in our web UI.
    /// </summary>
    [JsonPropertyName("group_ids")]
    public required IReadOnlyList<Guid> GroupIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date this iteration begins.
    /// </summary>
    [JsonPropertyName("start_date")]
    public required DateTimeOffset StartDate { get; init; }

    /// <summary>
    /// The status of the iteration. Values are either "unstarted", "started", or "done".
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the iteration.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; init; }

    [JsonPropertyName("stats")]
    public required StatsWithNumPointsDoneWithAverageCycleTime Stats
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The instant when this iteration was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Iteration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppUrl.ValueEquals(other.AppUrl)
            && Description.ValueEquals(other.Description)
            && EntityType.ValueEquals(other.EntityType)
            && Labels.ValueEquals(other.Labels)
            && MentionIds.ValueEquals(other.MentionIds)
            && MemberMentionIds.ValueEquals(other.MemberMentionIds)
            && AssociatedGroups.ValueEquals(other.AssociatedGroups)
            && Name.ValueEquals(other.Name)
            && GlobalId.ValueEquals(other.GlobalId)
            && LabelIds.ValueEquals(other.LabelIds)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && GroupMentionIds.ValueEquals(other.GroupMentionIds)
            && EndDate.ValueEquals(other.EndDate)
            && FollowerIds.ValueEquals(other.FollowerIds)
            && GroupIds.ValueEquals(other.GroupIds)
            && StartDate.ValueEquals(other.StartDate)
            && Status.ValueEquals(other.Status)
            && Id.ValueEquals(other.Id)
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
        hash.AddValue(EntityType);
        hash.AddValue(Labels);
        hash.AddValue(MentionIds);
        hash.AddValue(MemberMentionIds);
        hash.AddValue(AssociatedGroups);
        hash.AddValue(Name);
        hash.AddValue(GlobalId);
        hash.AddValue(LabelIds);
        hash.AddValue(UpdatedAt);
        hash.AddValue(GroupMentionIds);
        hash.AddValue(EndDate);
        hash.AddValue(FollowerIds);
        hash.AddValue(GroupIds);
        hash.AddValue(StartDate);
        hash.AddValue(Status);
        hash.AddValue(Id);
        hash.AddValue(Stats);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
