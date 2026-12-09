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
using ShortcutSoftware.Requests.MilestonesApi;

namespace ShortcutSoftware.Api;

public sealed class MilestonesApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MilestonesApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// createMilestone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV3MilestonesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMilestoneError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// (Deprecated: Use 'Create Objective') Create Milestone allows you to create a new Milestone in Shortcut.
    /// </remarks>
    public Task<ApiV3MilestonesResponse> CreateMilestone(CreateMilestoneRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/milestones"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV3MilestonesResponse>(),
            CreateMilestoneError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// deleteMilestone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMilestoneError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// (Deprecated: Use 'Delete Objective') Delete Milestone can be used to delete any Milestone.
    /// </remarks>
    public Task DeleteMilestone(DeleteMilestoneRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/milestones/{milestone-public-id}"),
            [new TemplateParam("milestone-public-id", request.MilestonePublicId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteMilestoneError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getMilestone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV3MilestonesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMilestoneError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// (Deprecated: Use 'Get Objective') Get Milestone returns information about a chosen Milestone.
    /// </remarks>
    public Task<ApiV3MilestonesResponse> GetMilestone(GetMilestoneRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/milestones/{milestone-public-id}"),
            [new TemplateParam("milestone-public-id", request.MilestonePublicId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV3MilestonesResponse>(),
            GetMilestoneError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listMilestoneEpics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="EpicSlim"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMilestoneEpicsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// (Deprecated: Use 'List Objective Epics') List all of the Epics within the Milestone.
    /// </remarks>
    public Task<IReadOnlyList<EpicSlim>> ListMilestoneEpics(ListMilestoneEpicsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/milestones/{milestone-public-id}/epics"),
            [new TemplateParam("milestone-public-id", request.MilestonePublicId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<EpicSlim>>(),
            ListMilestoneEpicsError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listMilestones
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Milestone"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMilestonesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// (Deprecated: Use 'List Objectives') List Milestones returns a list of all Milestones and their attributes.
    /// </remarks>
    public Task<IReadOnlyList<Milestone>> ListMilestones(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/milestones"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Milestone>>(),
            ListMilestonesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// updateMilestone
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV3MilestonesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMilestoneError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// (Deprecated: Use 'Update Objective') Update Milestone can be used to update Milestone properties.
    /// </remarks>
    public Task<ApiV3MilestonesResponse> UpdateMilestone(UpdateMilestoneRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/milestones/{milestone-public-id}"),
            [new TemplateParam("milestone-public-id", request.MilestonePublicId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV3MilestonesResponse>(),
            UpdateMilestoneError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
