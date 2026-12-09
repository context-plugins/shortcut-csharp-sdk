using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ShortcutSoftware.Core.ErrorResponse;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models;

namespace ShortcutSoftware.Errors;

public sealed class SearchMilestonesError : ApiError
{
    private readonly Optional<ApiV3SearchMilestones400ErrorSearchMilestones> _apiV3SearchMilestones400ErrorSearchMilestonesValue;

    private readonly Optional<RawError> _noContentValue;

    private SearchMilestonesError(Optional<ApiV3SearchMilestones400ErrorSearchMilestones> apiV3SearchMilestones400ErrorSearchMilestonesValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiV3SearchMilestones400ErrorSearchMilestonesValue = apiV3SearchMilestones400ErrorSearchMilestonesValue;
        _noContentValue = noContentValue;
    }

    private static SearchMilestonesError AsApiV3SearchMilestones400ErrorSearchMilestones(ApiV3SearchMilestones400ErrorSearchMilestones value) =>
        new(Optional<ApiV3SearchMilestones400ErrorSearchMilestones>.Some(value), default, default);

    private static SearchMilestonesError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static SearchMilestonesError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiV3SearchMilestones400ErrorSearchMilestones([NotNullWhen(true)] out ApiV3SearchMilestones400ErrorSearchMilestones? value) =>
        _apiV3SearchMilestones400ErrorSearchMilestonesValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiV3SearchMilestones400ErrorSearchMilestones, TResult> onApiV3SearchMilestones400ErrorSearchMilestones,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV3SearchMilestones400ErrorSearchMilestones(
                out var apiV3SearchMilestones400ErrorSearchMilestonesValue) => onApiV3SearchMilestones400ErrorSearchMilestones(
                apiV3SearchMilestones400ErrorSearchMilestonesValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchMilestonesError)} holds no value.")
        };

    public void Match(Action<ApiV3SearchMilestones400ErrorSearchMilestones> onApiV3SearchMilestones400ErrorSearchMilestones,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetApiV3SearchMilestones400ErrorSearchMilestones(
            out var apiV3SearchMilestones400ErrorSearchMilestonesValue)) onApiV3SearchMilestones400ErrorSearchMilestones(
            apiV3SearchMilestones400ErrorSearchMilestonesValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchMilestonesError)} holds no value.");
    }

    private static Task<SearchMilestonesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiV3SearchMilestones400ErrorSearchMilestones>().As(
                AsApiV3SearchMilestones400ErrorSearchMilestones),
            404 or 422 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchMilestonesError> Response { get; } = new(Create);
}
