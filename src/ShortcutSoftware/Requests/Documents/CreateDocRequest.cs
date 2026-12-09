using ShortcutSoftware.Models;

namespace ShortcutSoftware.Requests.Documents;

/// <summary>
/// The inputs of the CreateDoc operation.
/// </summary>
public sealed record CreateDocRequest
{
    public required CreateDoc Body { get; init; }
}
