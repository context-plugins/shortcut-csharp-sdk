using System.Net.Http;

namespace ShortcutSoftware.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
