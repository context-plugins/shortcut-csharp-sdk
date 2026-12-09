using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ShortcutSoftware.Core.ErrorResponse;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models;

namespace ShortcutSoftware.Errors;

public sealed class SearchIterationsError : ApiError
{
    private readonly Optional<ApiV3SearchIterations400ErrorSearchIterations> _apiV3SearchIterations400ErrorSearchIterationsValue;

    private readonly Optional<RawError> _noContentValue;

    private SearchIterationsError(Optional<ApiV3SearchIterations400ErrorSearchIterations> apiV3SearchIterations400ErrorSearchIterationsValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiV3SearchIterations400ErrorSearchIterationsValue = apiV3SearchIterations400ErrorSearchIterationsValue;
        _noContentValue = noContentValue;
    }

    private static SearchIterationsError AsApiV3SearchIterations400ErrorSearchIterations(ApiV3SearchIterations400ErrorSearchIterations value) =>
        new(Optional<ApiV3SearchIterations400ErrorSearchIterations>.Some(value), default, default);

    private static SearchIterationsError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static SearchIterationsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiV3SearchIterations400ErrorSearchIterations([NotNullWhen(true)] out ApiV3SearchIterations400ErrorSearchIterations? value) =>
        _apiV3SearchIterations400ErrorSearchIterationsValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiV3SearchIterations400ErrorSearchIterations, TResult> onApiV3SearchIterations400ErrorSearchIterations,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV3SearchIterations400ErrorSearchIterations(
                out var apiV3SearchIterations400ErrorSearchIterationsValue) => onApiV3SearchIterations400ErrorSearchIterations(
                apiV3SearchIterations400ErrorSearchIterationsValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchIterationsError)} holds no value.")
        };

    public void Match(Action<ApiV3SearchIterations400ErrorSearchIterations> onApiV3SearchIterations400ErrorSearchIterations,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetApiV3SearchIterations400ErrorSearchIterations(
            out var apiV3SearchIterations400ErrorSearchIterationsValue)) onApiV3SearchIterations400ErrorSearchIterations(
            apiV3SearchIterations400ErrorSearchIterationsValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchIterationsError)} holds no value.");
    }

    private static Task<SearchIterationsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiV3SearchIterations400ErrorSearchIterations>().As(
                AsApiV3SearchIterations400ErrorSearchIterations),
            404 or 422 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchIterationsError> Response { get; } = new(Create);
}
