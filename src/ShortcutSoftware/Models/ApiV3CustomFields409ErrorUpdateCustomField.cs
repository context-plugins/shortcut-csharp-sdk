using System;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

public record ApiV3CustomFields409ErrorUpdateCustomField
{
    [JsonPropertyName("error")]
    public string Error { get; } = "data-conflict-error";

    /// <summary>
    /// An explanatory message: "The update failed due to a data conflict. Please refresh and try again."
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
