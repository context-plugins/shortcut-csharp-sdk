using System;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

public record RemoveCustomFieldParams
{
    /// <summary>
    /// The unique public ID for the CustomField.
    /// </summary>
    [JsonPropertyName("field_id")]
    public required Guid FieldId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
