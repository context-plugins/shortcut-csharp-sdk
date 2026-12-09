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
using ShortcutSoftware.Requests.CustomFields;

namespace ShortcutSoftware.Api;

public sealed class CustomFields
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CustomFields(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// deleteCustomField
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCustomFieldError"/> when the server returns an error response.</exception>
    public Task DeleteCustomField(DeleteCustomFieldRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/custom-fields/{custom-field-public-id}"),
            [new TemplateParam("custom-field-public-id", request.CustomFieldPublicId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteCustomFieldError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getCustomField
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomField"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCustomFieldError"/> when the server returns an error response.</exception>
    public Task<CustomField> GetCustomField(GetCustomFieldRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/custom-fields/{custom-field-public-id}"),
            [new TemplateParam("custom-field-public-id", request.CustomFieldPublicId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CustomField>(),
            GetCustomFieldError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listCustomFields
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="CustomField"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCustomFieldsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<CustomField>> ListCustomFields(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/custom-fields"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<CustomField>>(),
            ListCustomFieldsError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// updateCustomField
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomField"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCustomFieldError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update Custom Field can be used to update the definition of a Custom Field. The order of items in the 'values' collection is interpreted to be their ascending sort order.To delete an existing enum value, simply omit it from the 'values' collection. New enum values may be created inline by including an object in the 'values' collection having a 'value' entry with no 'id' (eg. {'value': 'myNewValue', 'color_key': 'green'}).
    /// </remarks>
    public Task<CustomField> UpdateCustomField(UpdateCustomFieldRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/custom-fields/{custom-field-public-id}"),
            [new TemplateParam("custom-field-public-id", request.CustomFieldPublicId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CustomField>(),
            UpdateCustomFieldError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
