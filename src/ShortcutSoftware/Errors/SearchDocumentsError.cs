using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ShortcutSoftware.Core.ErrorResponse;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models;

namespace ShortcutSoftware.Errors;

public sealed class SearchDocumentsError : ApiError
{
    private readonly Optional<ApiV3SearchDocuments400ErrorSearchDocuments> _apiV3SearchDocuments400ErrorSearchDocumentsValue;

    private readonly Optional<DisabledFeatureError> _disabledFeatureErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private SearchDocumentsError(Optional<ApiV3SearchDocuments400ErrorSearchDocuments> apiV3SearchDocuments400ErrorSearchDocumentsValue,
        Optional<DisabledFeatureError> disabledFeatureErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiV3SearchDocuments400ErrorSearchDocumentsValue = apiV3SearchDocuments400ErrorSearchDocumentsValue;
        _disabledFeatureErrorValue = disabledFeatureErrorValue;
        _noContentValue = noContentValue;
    }

    private static SearchDocumentsError AsApiV3SearchDocuments400ErrorSearchDocuments(ApiV3SearchDocuments400ErrorSearchDocuments value) =>
        new(Optional<ApiV3SearchDocuments400ErrorSearchDocuments>.Some(value), default, default, default);

    private static SearchDocumentsError AsDisabledFeatureError(DisabledFeatureError value) =>
        new(default, Optional<DisabledFeatureError>.Some(value), default, default);

    private static SearchDocumentsError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static SearchDocumentsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetApiV3SearchDocuments400ErrorSearchDocuments([NotNullWhen(true)] out ApiV3SearchDocuments400ErrorSearchDocuments? value) =>
        _apiV3SearchDocuments400ErrorSearchDocumentsValue.TryGetValue(out value);

    public bool TryGetDisabledFeatureError([NotNullWhen(true)] out DisabledFeatureError? value) =>
        _disabledFeatureErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiV3SearchDocuments400ErrorSearchDocuments, TResult> onApiV3SearchDocuments400ErrorSearchDocuments,
        Func<DisabledFeatureError, TResult> onDisabledFeatureError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV3SearchDocuments400ErrorSearchDocuments(
                out var apiV3SearchDocuments400ErrorSearchDocumentsValue) => onApiV3SearchDocuments400ErrorSearchDocuments(
                apiV3SearchDocuments400ErrorSearchDocumentsValue),
            _ when TryGetDisabledFeatureError(out var disabledFeatureErrorValue) => onDisabledFeatureError(
                disabledFeatureErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchDocumentsError)} holds no value.")
        };

    public void Match(Action<ApiV3SearchDocuments400ErrorSearchDocuments> onApiV3SearchDocuments400ErrorSearchDocuments,
        Action<DisabledFeatureError> onDisabledFeatureError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetApiV3SearchDocuments400ErrorSearchDocuments(
            out var apiV3SearchDocuments400ErrorSearchDocumentsValue)) onApiV3SearchDocuments400ErrorSearchDocuments(
            apiV3SearchDocuments400ErrorSearchDocumentsValue);
        else if (TryGetDisabledFeatureError(out var disabledFeatureErrorValue)) onDisabledFeatureError(
            disabledFeatureErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchDocumentsError)} holds no value.");
    }

    private static Task<SearchDocumentsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ApiV3SearchDocuments400ErrorSearchDocuments>().As(
                AsApiV3SearchDocuments400ErrorSearchDocuments),
            403 => response.Json<DisabledFeatureError>().As(AsDisabledFeatureError),
            404 or 422 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchDocumentsError> Response { get; } = new(Create);
}
