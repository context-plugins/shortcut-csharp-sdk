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
using ShortcutSoftware.Requests.Categories;

namespace ShortcutSoftware.Api;

public sealed class Categories
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Categories(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// createCategory
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV3CategoriesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCategoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create Category allows you to create a new Category in Shortcut.
    /// </remarks>
    public Task<ApiV3CategoriesResponse> CreateCategory(CreateCategoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/categories"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV3CategoriesResponse>(),
            CreateCategoryError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// deleteCategory
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCategoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete Category can be used to delete any Category.
    /// </remarks>
    public Task DeleteCategory(DeleteCategoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/categories/{category-public-id}"),
            [new TemplateParam("category-public-id", request.CategoryPublicId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteCategoryError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getCategory
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV3CategoriesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCategoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Category returns information about the selected Category.
    /// </remarks>
    public Task<ApiV3CategoriesResponse> GetCategory(GetCategoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/categories/{category-public-id}"),
            [new TemplateParam("category-public-id", request.CategoryPublicId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV3CategoriesResponse>(),
            GetCategoryError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listCategories
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Category"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCategoriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List Categories returns a list of all Categories and their attributes.
    /// </remarks>
    public Task<IReadOnlyList<Category>> ListCategories(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/categories"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Category>>(),
            ListCategoriesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listCategoryMilestones
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Milestone"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCategoryMilestonesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List Category Milestones returns a list of all Milestones with the Category.
    /// </remarks>
    public Task<IReadOnlyList<Milestone>> ListCategoryMilestones(ListCategoryMilestonesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/categories/{category-public-id}/milestones"),
            [new TemplateParam("category-public-id", request.CategoryPublicId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Milestone>>(),
            ListCategoryMilestonesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// listCategoryObjectives
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Milestone"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCategoryObjectivesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all Objectives with the Category.
    /// </remarks>
    public Task<IReadOnlyList<Milestone>> ListCategoryObjectives(ListCategoryObjectivesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/categories/{category-public-id}/objectives"),
            [new TemplateParam("category-public-id", request.CategoryPublicId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Milestone>>(),
            ListCategoryObjectivesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// updateCategory
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV3CategoriesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCategoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update Category allows you to replace a Category name with another name. If you try to name a Category something that already exists, you will receive a 422 response.
    /// </remarks>
    public Task<ApiV3CategoriesResponse> UpdateCategory(UpdateCategoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v3/categories/{category-public-id}"),
            [new TemplateParam("category-public-id", request.CategoryPublicId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV3CategoriesResponse>(),
            UpdateCategoryError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
