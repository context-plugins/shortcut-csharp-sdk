using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

public record BasicWorkspaceInfo
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("default_workflow_id")]
    public required long DefaultWorkflowId { get; init; }

    [JsonPropertyName("estimate_scale")]
    public required IReadOnlyList<long> EstimateScale
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("url_slug")]
    public required string UrlSlug
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("utc_offset")]
    public required string UtcOffset
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("korey_enabled")]
    public bool? KoreyEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BasicWorkspaceInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && DefaultWorkflowId.ValueEquals(other.DefaultWorkflowId)
            && EstimateScale.ValueEquals(other.EstimateScale)
            && Name.ValueEquals(other.Name)
            && UrlSlug.ValueEquals(other.UrlSlug)
            && UtcOffset.ValueEquals(other.UtcOffset)
            && KoreyEnabled.ValueEquals(other.KoreyEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(CreatedAt);
        hash.AddValue(DefaultWorkflowId);
        hash.AddValue(EstimateScale);
        hash.AddValue(Name);
        hash.AddValue(UrlSlug);
        hash.AddValue(UtcOffset);
        hash.AddValue(KoreyEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
