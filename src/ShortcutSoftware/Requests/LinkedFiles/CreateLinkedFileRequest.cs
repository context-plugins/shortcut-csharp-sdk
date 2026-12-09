using ShortcutSoftware.Models;

namespace ShortcutSoftware.Requests.LinkedFiles;

/// <summary>
/// The inputs of the CreateLinkedFile operation.
/// </summary>
public sealed record CreateLinkedFileRequest
{
    public required CreateLinkedFile Body { get; init; }
}
