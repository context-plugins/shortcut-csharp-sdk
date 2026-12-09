using ShortcutSoftware.Models;

namespace ShortcutSoftware.Requests.Objectives;

/// <summary>
/// The inputs of the CreateObjectiveHealth operation.
/// </summary>
public sealed record CreateObjectiveHealthRequest
{
    /// <summary>
    /// The unique ID of the Objective.
    /// </summary>
    public required long ObjectivePublicId { get; init; }

    public required CreateEpicHealth Body { get; init; }
}
