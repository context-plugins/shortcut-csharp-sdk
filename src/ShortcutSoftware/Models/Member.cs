using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models.Enums;

namespace ShortcutSoftware.Models;

/// <summary>
/// Details about an individual user within the Workspace.
/// </summary>
public record Member
{
    /// <summary>
    /// The Member's role in the Workspace.
    /// </summary>
    [JsonPropertyName("role")]
    public required string Role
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
    /// True/false boolean indicating whether the Member has been disabled within the Workspace.
    /// </summary>
    [JsonPropertyName("disabled")]
    public required bool Disabled { get; init; }

    [JsonPropertyName("global_id")]
    public required string GlobalId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("state")]
    public required State1 State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time/date the Member was last updated.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// Whether this member was created as a placeholder entity.
    /// </summary>
    [JsonPropertyName("created_without_invite")]
    public required bool CreatedWithoutInvite { get; init; }

    /// <summary>
    /// The Member's group ids
    /// </summary>
    [JsonPropertyName("group_ids")]
    public required IReadOnlyList<Guid> GroupIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Member's ID in Shortcut.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Only set for agents. The installation id associated with this agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("installation_id")]
    public Guid? InstallationId { get; init; }

    [JsonPropertyName("profile")]
    public required ProfileVariantDznijs Profile
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time/date the Member was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The id of the member that replaces this one when merged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replaced_by")]
    public Guid? ReplacedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Member? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Role.ValueEquals(other.Role)
            && EntityType.ValueEquals(other.EntityType)
            && Disabled.ValueEquals(other.Disabled)
            && GlobalId.ValueEquals(other.GlobalId)
            && State.ValueEquals(other.State)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && CreatedWithoutInvite.ValueEquals(other.CreatedWithoutInvite)
            && GroupIds.ValueEquals(other.GroupIds)
            && Id.ValueEquals(other.Id)
            && InstallationId.ValueEquals(other.InstallationId)
            && Profile.ValueEquals(other.Profile)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ReplacedBy.ValueEquals(other.ReplacedBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Role);
        hash.AddValue(EntityType);
        hash.AddValue(Disabled);
        hash.AddValue(GlobalId);
        hash.AddValue(State);
        hash.AddValue(UpdatedAt);
        hash.AddValue(CreatedWithoutInvite);
        hash.AddValue(GroupIds);
        hash.AddValue(Id);
        hash.AddValue(InstallationId);
        hash.AddValue(Profile);
        hash.AddValue(CreatedAt);
        hash.AddValue(ReplacedBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
