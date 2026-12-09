using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ShortcutSoftware.Core.ErrorResponse;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models;

namespace ShortcutSoftware.Errors;

public sealed class SearchObjectivesError : ApiError
{
    private readonly Optional<ApiV3SearchObjectives400ErrorSearchObjectives> _apiV3SearchObjectives400ErrorSearchObjectivesValue;

    private readonly Optional<RawError> _noContentValue;

    private SearchObjectivesError(Optional<ApiV3SearchObjectives400ErrorSearchObjectives> apiV3SearchObjectives400ErrorSearchObjectivesValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiV3SearchObjectives400ErrorSearchObjectivesValue = apiV3SearchObjectives400ErrorSearchObjectivesValue;
        _noContentValue = noContentValue;
    }

    private static SearchObjectivesError AsApiV3SearchObjectives400ErrorSearchObjectives(ApiV3SearchObjectives400ErrorSearchObjectives value) =>
        new(Optional<ApiV3SearchObjectives400ErrorSearchObjectives>.Some(value), default, default);

    private static SearchObjectivesError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static SearchObjectivesError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiV3SearchObjectives400ErrorSearchObjectives([NotNullWhen(true)] out ApiV3SearchObjectives400ErrorSearchObjectives? value) =>
        _apiV3SearchObjectives400ErrorSearchObjectivesValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiV3SearchObjectives400ErrorSearchObjectives, TResult> onApiV3SearchObjectives400ErrorSearchObjectives,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV3SearchObjectives400ErrorSearchObjectives(
                out var apiV3SearchObjectives400ErrorSearchObjectivesValue) => onApiV3SearchObjectives400ErrorSearchObjectives(
                apiV3SearchObjectives400ErrorSearchObjectivesValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchObjectivesError)} holds no value.")
        };

    public void Match(Action<ApiV3SearchObjectives400ErrorSearchObjectives> onApiV3SearchObjectives400ErrorSearchObjectives,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetApiV3SearchObjectives400ErrorSearchObjectives(
            out var apiV3SearchObjectives400ErrorSearchObjectivesValue)) onApiV3SearchObjectives400ErrorSearchObjectives(
            apiV3SearchObjectives400ErrorSearchObjectivesValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchObjectivesError)} holds no value.");
    }

    private static Task<SearchObjectivesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiV3SearchObjectives400ErrorSearchObjectives>().As(
                AsApiV3SearchObjectives400ErrorSearchObjectives),
            404 or 422 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchObjectivesError> Response { get; } = new(Create);
}
