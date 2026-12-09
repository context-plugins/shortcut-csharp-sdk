using System;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Models;

public record UnprocessableError
{
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
