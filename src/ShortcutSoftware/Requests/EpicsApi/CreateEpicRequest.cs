using ShortcutSoftware.Models;

namespace ShortcutSoftware.Requests.EpicsApi;

/// <summary>
/// The inputs of the CreateEpic operation.
/// </summary>
public sealed record CreateEpicRequest
{
    public required CreateEpic Body { get; init; }
}
