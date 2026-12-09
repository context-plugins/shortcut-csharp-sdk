using System.Threading;
using System.Threading.Tasks;
using ShortcutSoftware.Core.Models;

namespace ShortcutSoftware.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
