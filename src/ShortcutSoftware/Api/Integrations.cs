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
using ShortcutSoftware.Requests.Integrations;

namespace ShortcutSoftware.Api;

public sealed class Integrations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Integrations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// createGenericIntegration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateGenericIntegrationError"/> when the server returns an error response.</exception>
    public Task CreateGenericIntegration(CreateGenericIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/integrations/webhook"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            CreateGenericIntegrationError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// deleteGenericIntegration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteGenericIntegrationError"/> when the server returns an error response.</exception>
    public Task DeleteGenericIntegration(DeleteGenericIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/integrations/webhook/{integration-public-id}"),
            [new TemplateParam("integration-public-id", request.IntegrationPublicId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteGenericIntegrationError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getGenericIntegration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetGenericIntegrationError"/> when the server returns an error response.</exception>
    public Task GetGenericIntegration(GetGenericIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/integrations/webhook/{integration-public-id}"),
            [new TemplateParam("integration-public-id", request.IntegrationPublicId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            GetGenericIntegrationError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
