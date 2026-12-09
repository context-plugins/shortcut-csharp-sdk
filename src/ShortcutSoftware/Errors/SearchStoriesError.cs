using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ShortcutSoftware.Core.ErrorResponse;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models;

namespace ShortcutSoftware.Errors;

public sealed class SearchStoriesError : ApiError
{
    private readonly Optional<ApiV3SearchStories400ErrorSearchStories> _apiV3SearchStories400ErrorSearchStoriesValue;

    private readonly Optional<RawError> _noContentValue;

    private SearchStoriesError(Optional<ApiV3SearchStories400ErrorSearchStories> apiV3SearchStories400ErrorSearchStoriesValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiV3SearchStories400ErrorSearchStoriesValue = apiV3SearchStories400ErrorSearchStoriesValue;
        _noContentValue = noContentValue;
    }

    private static SearchStoriesError AsApiV3SearchStories400ErrorSearchStories(ApiV3SearchStories400ErrorSearchStories value) =>
        new(Optional<ApiV3SearchStories400ErrorSearchStories>.Some(value), default, default);

    private static SearchStoriesError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static SearchStoriesError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiV3SearchStories400ErrorSearchStories([NotNullWhen(true)] out ApiV3SearchStories400ErrorSearchStories? value) =>
        _apiV3SearchStories400ErrorSearchStoriesValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiV3SearchStories400ErrorSearchStories, TResult> onApiV3SearchStories400ErrorSearchStories,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV3SearchStories400ErrorSearchStories(
                out var apiV3SearchStories400ErrorSearchStoriesValue) => onApiV3SearchStories400ErrorSearchStories(
                apiV3SearchStories400ErrorSearchStoriesValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchStoriesError)} holds no value.")
        };

    public void Match(Action<ApiV3SearchStories400ErrorSearchStories> onApiV3SearchStories400ErrorSearchStories,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetApiV3SearchStories400ErrorSearchStories(
            out var apiV3SearchStories400ErrorSearchStoriesValue)) onApiV3SearchStories400ErrorSearchStories(
            apiV3SearchStories400ErrorSearchStoriesValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchStoriesError)} holds no value.");
    }

    private static Task<SearchStoriesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiV3SearchStories400ErrorSearchStories>().As(
                AsApiV3SearchStories400ErrorSearchStories),
            404 or 422 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchStoriesError> Response { get; } = new(Create);
}
