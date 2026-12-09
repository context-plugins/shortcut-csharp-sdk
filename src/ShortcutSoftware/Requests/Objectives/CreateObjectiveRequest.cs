using ShortcutSoftware.Models;

namespace ShortcutSoftware.Requests.Objectives;

/// <summary>
/// The inputs of the CreateObjective operation.
/// </summary>
public sealed record CreateObjectiveRequest
{
    public required CreateMilestone Body { get; init; }
}
