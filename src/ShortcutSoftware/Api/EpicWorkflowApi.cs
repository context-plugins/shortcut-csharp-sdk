using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ShortcutSoftware.Core;
using ShortcutSoftware.Core.Exceptions;
using ShortcutSoftware.Core.Request;
using ShortcutSoftware.Core.Response;
using ShortcutSoftware.Errors;
using ShortcutSoftware.Models;

namespace ShortcutSoftware.Api;

public sealed class EpicWorkflowApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EpicWorkflowApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// getEpicWorkflow
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV3EpicWorkflowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEpicWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the Epic Workflow for the Workspace.
    /// </remarks>
    public Task<ApiV3EpicWorkflowResponse> GetEpicWorkflow(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/epic-workflow"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV3EpicWorkflowResponse>(),
            GetEpicWorkflowError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
