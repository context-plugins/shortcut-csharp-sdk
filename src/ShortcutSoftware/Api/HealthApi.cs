using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ShortcutSoftware.Core;
using ShortcutSoftware.Core.Exceptions;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Core.Request;
using ShortcutSoftware.Core.Response;
using ShortcutSoftware.Errors;
using ShortcutSoftware.Models;
using ShortcutSoftware.Requests.HealthApi;

namespace ShortcutSoftware.Api;

public sealed class HealthApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal HealthApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// updateHealth
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV3HealthResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateHealthError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing health status by its ID.
    /// </remarks>
    public Task<ApiV3HealthResponse> UpdateHealth(UpdateHealthRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/health/{health-public-id}"),
            [new TemplateParam("health-public-id", request.HealthPublicId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV3HealthResponse>(),
            UpdateHealthError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
