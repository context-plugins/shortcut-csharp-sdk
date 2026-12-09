using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Core.Validation.Attributes;
using ShortcutSoftware.Models.Enums;

namespace ShortcutSoftware.Models;

public record UpdateGroup
{
    /// <summary>
    /// The description of this Group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(4096)]
    public string? Description { get; init; }

    /// <summary>
    /// Whether or not this Group is archived.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("archived")]
    public bool? Archived { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("card_aging_mode")]
    public JsonElement? CardAgingMode { get; init; }

    /// <summary>
    /// The color you wish to use for the Group in the system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color")]
    [MinLength(1)]
    [RegularExpression("^#[a-fA-F0-9]{6}$")]
    public string? Color { get; init; }

    /// <summary>
    /// The number of days an in-progress Story can go without activity before it is considered stale. Required when card_aging_mode is "immediate"; not allowed otherwise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("card_aging_threshold_days")]
    public long? CardAgingThresholdDays { get; init; }

    /// <summary>
    /// The Icon id for the avatar of this Group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("display_icon_id")]
    public Guid? DisplayIconId { get; init; }

    /// <summary>
    /// The mention name of this Group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mention_name")]
    [StringLength(63, MinimumLength = 1)]
    public string? MentionName { get; init; }

    /// <summary>
    /// The name of this Group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [StringLength(63, MinimumLength = 1)]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color_key")]
    public ColorKey? ColorKey { get; init; }

    /// <summary>
    /// The ID of the default workflow for stories created in this group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("default_workflow_id")]
    public long? DefaultWorkflowId { get; init; }

    /// <summary>
    /// The Member ids to add to this Group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("member_ids")]
    [UniqueItems]
    public IReadOnlyList<Guid>? MemberIds { get; init; }

    /// <summary>
    /// The Workflow ids to add to the Group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workflow_ids")]
    public IReadOnlyList<long>? WorkflowIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && Archived.ValueEquals(other.Archived)
            && CardAgingMode.ValueEquals(other.CardAgingMode)
            && Color.ValueEquals(other.Color)
            && CardAgingThresholdDays.ValueEquals(other.CardAgingThresholdDays)
            && DisplayIconId.ValueEquals(other.DisplayIconId)
            && MentionName.ValueEquals(other.MentionName)
            && Name.ValueEquals(other.Name)
            && ColorKey.ValueEquals(other.ColorKey)
            && DefaultWorkflowId.ValueEquals(other.DefaultWorkflowId)
            && MemberIds.ValueEquals(other.MemberIds)
            && WorkflowIds.ValueEquals(other.WorkflowIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(Archived);
        hash.AddValue(CardAgingMode);
        hash.AddValue(Color);
        hash.AddValue(CardAgingThresholdDays);
        hash.AddValue(DisplayIconId);
        hash.AddValue(MentionName);
        hash.AddValue(Name);
        hash.AddValue(ColorKey);
        hash.AddValue(DefaultWorkflowId);
        hash.AddValue(MemberIds);
        hash.AddValue(WorkflowIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
