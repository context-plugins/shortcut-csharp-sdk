using ShortcutSoftware.Models;

namespace ShortcutSoftware.Requests.MilestonesApi;

/// <summary>
/// The inputs of the CreateMilestone operation.
/// </summary>
public sealed record CreateMilestoneRequest
{
    public required CreateMilestone Body { get; init; }
}
