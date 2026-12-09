using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ShortcutSoftware.Core.ErrorResponse;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models;

namespace ShortcutSoftware.Errors;

public sealed class SearchError : ApiError
{
    private readonly Optional<ApiV3Search400ErrorSearch> _apiV3Search400ErrorSearchValue;

    private readonly Optional<RawError> _noContentValue;

    private SearchError(Optional<ApiV3Search400ErrorSearch> apiV3Search400ErrorSearchValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiV3Search400ErrorSearchValue = apiV3Search400ErrorSearchValue;
        _noContentValue = noContentValue;
    }

    private static SearchError AsApiV3Search400ErrorSearch(ApiV3Search400ErrorSearch value) =>
        new(Optional<ApiV3Search400ErrorSearch>.Some(value), default, default);

    private static SearchError AsNoContent(RawError value) => new(default, Optional<RawError>.Some(value), default);

    private static SearchError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiV3Search400ErrorSearch([NotNullWhen(true)] out ApiV3Search400ErrorSearch? value) =>
        _apiV3Search400ErrorSearchValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiV3Search400ErrorSearch, TResult> onApiV3Search400ErrorSearch,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV3Search400ErrorSearch(
                out var apiV3Search400ErrorSearchValue) => onApiV3Search400ErrorSearch(apiV3Search400ErrorSearchValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchError)} holds no value.")
        };

    public void Match(Action<ApiV3Search400ErrorSearch> onApiV3Search400ErrorSearch,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetApiV3Search400ErrorSearch(out var apiV3Search400ErrorSearchValue)) onApiV3Search400ErrorSearch(
            apiV3Search400ErrorSearchValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchError)} holds no value.");
    }

    private static Task<SearchError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiV3Search400ErrorSearch>().As(AsApiV3Search400ErrorSearch),
            404 or 422 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchError> Response { get; } = new(Create);
}
