using ShortcutSoftware.Models;

namespace ShortcutSoftware.Requests.IterationsApi;

/// <summary>
/// The inputs of the CreateIteration operation.
/// </summary>
public sealed record CreateIterationRequest
{
    public required CreateIteration Body { get; init; }
}
