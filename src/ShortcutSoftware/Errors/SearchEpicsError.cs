using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ShortcutSoftware.Core.ErrorResponse;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models;

namespace ShortcutSoftware.Errors;

public sealed class SearchEpicsError : ApiError
{
    private readonly Optional<ApiV3SearchEpics400ErrorSearchEpics> _apiV3SearchEpics400ErrorSearchEpicsValue;

    private readonly Optional<RawError> _noContentValue;

    private SearchEpicsError(Optional<ApiV3SearchEpics400ErrorSearchEpics> apiV3SearchEpics400ErrorSearchEpicsValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiV3SearchEpics400ErrorSearchEpicsValue = apiV3SearchEpics400ErrorSearchEpicsValue;
        _noContentValue = noContentValue;
    }

    private static SearchEpicsError AsApiV3SearchEpics400ErrorSearchEpics(ApiV3SearchEpics400ErrorSearchEpics value) =>
        new(Optional<ApiV3SearchEpics400ErrorSearchEpics>.Some(value), default, default);

    private static SearchEpicsError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static SearchEpicsError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiV3SearchEpics400ErrorSearchEpics([NotNullWhen(true)] out ApiV3SearchEpics400ErrorSearchEpics? value) =>
        _apiV3SearchEpics400ErrorSearchEpicsValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiV3SearchEpics400ErrorSearchEpics, TResult> onApiV3SearchEpics400ErrorSearchEpics,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV3SearchEpics400ErrorSearchEpics(
                out var apiV3SearchEpics400ErrorSearchEpicsValue) => onApiV3SearchEpics400ErrorSearchEpics(
                apiV3SearchEpics400ErrorSearchEpicsValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchEpicsError)} holds no value.")
        };

    public void Match(Action<ApiV3SearchEpics400ErrorSearchEpics> onApiV3SearchEpics400ErrorSearchEpics,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetApiV3SearchEpics400ErrorSearchEpics(
            out var apiV3SearchEpics400ErrorSearchEpicsValue)) onApiV3SearchEpics400ErrorSearchEpics(
            apiV3SearchEpics400ErrorSearchEpicsValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchEpicsError)} holds no value.");
    }

    private static Task<SearchEpicsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiV3SearchEpics400ErrorSearchEpics>().As(AsApiV3SearchEpics400ErrorSearchEpics),
            404 or 422 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchEpicsError> Response { get; } = new(Create);
}
