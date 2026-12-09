using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Extensions;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

public record UpdateCustomField
{
    /// <summary>
    /// Indicates whether the Field is enabled for the Workspace. Only enabled fields can be applied to Stories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// A collection of objects representing reporting periods for years.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    [StringLength(63, MinimumLength = 1)]
    public string? Name { get; init; }

    /// <summary>
    /// A collection of EnumValue objects representing the values in the domain of some Custom Field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("values")]
    public IReadOnlyList<UpdateCustomFieldEnumValue>? Values { get; init; }

    /// <summary>
    /// A frontend-controlled string that represents the icon for this custom field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon_set_identifier")]
    [StringLength(63, MinimumLength = 1)]
    public string? IconSetIdentifier { get; init; }

    /// <summary>
    /// A description of the purpose of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the CustomField we want to move this CustomField before.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("before_id")]
    public Guid? BeforeId { get; init; }

    /// <summary>
    /// The ID of the CustomField we want to move this CustomField after.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("after_id")]
    public Guid? AfterId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateCustomField? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Enabled.ValueEquals(other.Enabled)
            && Name.ValueEquals(other.Name)
            && Values.ValueEquals(other.Values)
            && IconSetIdentifier.ValueEquals(other.IconSetIdentifier)
            && Description.ValueEquals(other.Description)
            && BeforeId.ValueEquals(other.BeforeId)
            && AfterId.ValueEquals(other.AfterId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Enabled);
        hash.AddValue(Name);
        hash.AddValue(Values);
        hash.AddValue(IconSetIdentifier);
        hash.AddValue(Description);
        hash.AddValue(BeforeId);
        hash.AddValue(AfterId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
