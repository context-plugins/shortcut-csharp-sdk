using System;
using System.Collections.Generic;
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
using ShortcutSoftware.Requests.LinkedFiles;

namespace ShortcutSoftware.Api;

public sealed class LinkedFiles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LinkedFiles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// createLinkedFile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV3LinkedFilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateLinkedFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create Linked File allows you to create a new Linked File in Shortcut.
    /// </remarks>
    public Task<ApiV3LinkedFilesResponse> CreateLinkedFile(CreateLinkedFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/linked-files"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV3LinkedFilesResponse>(),
            CreateLinkedFileError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// deleteLinkedFile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteLinkedFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete Linked File can be used to delete any previously attached Linked-File.
    /// </remarks>
    public Task DeleteLinkedFile(DeleteLinkedFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/linked-files/{linked-file-public-id}"),
            [new TemplateParam("linked-file-public-id", request.LinkedFilePublicId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteLinkedFileError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getLinkedFile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV3LinkedFilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLinkedFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get File returns information about the selected Linked File.
    /// </remarks>
    public Task<ApiV3LinkedFilesResponse> GetLinkedFile(GetLinkedFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/linked-files/{linked-file-public-id}"),
            [new TemplateParam("linked-file-public-id", request.LinkedFilePublicId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV3LinkedFilesResponse>(),
            GetLinkedFileError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listLinkedFiles
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="LinkedFile"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLinkedFilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List Linked Files returns a list of all Linked-Files and their attributes.
    /// </remarks>
    public Task<IReadOnlyList<LinkedFile>> ListLinkedFiles(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/linked-files"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<LinkedFile>>(),
            ListLinkedFilesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// updateLinkedFile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV3LinkedFilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateLinkedFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updated Linked File allows you to update properties of a previously attached Linked-File.
    /// </remarks>
    public Task<ApiV3LinkedFilesResponse> UpdateLinkedFile(UpdateLinkedFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/linked-files/{linked-file-public-id}"),
            [new TemplateParam("linked-file-public-id", request.LinkedFilePublicId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV3LinkedFilesResponse>(),
            UpdateLinkedFileError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
