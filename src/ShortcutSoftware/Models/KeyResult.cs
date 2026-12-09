using System;
using System.Text.Json.Serialization;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models.Enums;

namespace ShortcutSoftware.Models;

public record KeyResult
{
    /// <summary>
    /// The ID of the Key Result.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// The name of the Key Result.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Objective to which this Key Result belongs.
    /// </summary>
    [JsonPropertyName("objective_id")]
    public required long ObjectiveId { get; init; }

    [JsonPropertyName("type")]
    public required TypeEnum Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("initial_observed_value")]
    public required InitialObservedValue InitialObservedValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("current_observed_value")]
    public required CurrentObservedValue CurrentObservedValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("current_target_value")]
    public required CurrentTargetValue CurrentTargetValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The integer percentage of progress toward completion of the Key Result.
    /// </summary>
    [JsonPropertyName("progress")]
    public required long Progress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
