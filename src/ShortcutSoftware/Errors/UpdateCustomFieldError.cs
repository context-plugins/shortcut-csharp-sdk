using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using ShortcutSoftware.Core.ErrorResponse;
using ShortcutSoftware.Core.Models;
using ShortcutSoftware.Models;

namespace ShortcutSoftware.Errors;

public sealed class UpdateCustomFieldError : ApiError
{
    private readonly Optional<ApiV3CustomFields409ErrorUpdateCustomField> _apiV3CustomFields409ErrorUpdateCustomFieldValue;

    private readonly Optional<RawError> _noContentValue;

    private UpdateCustomFieldError(Optional<ApiV3CustomFields409ErrorUpdateCustomField> apiV3CustomFields409ErrorUpdateCustomFieldValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _apiV3CustomFields409ErrorUpdateCustomFieldValue = apiV3CustomFields409ErrorUpdateCustomFieldValue;
        _noContentValue = noContentValue;
    }

    private static UpdateCustomFieldError AsApiV3CustomFields409ErrorUpdateCustomField(ApiV3CustomFields409ErrorUpdateCustomField value) =>
        new(Optional<ApiV3CustomFields409ErrorUpdateCustomField>.Some(value), default, default);

    private static UpdateCustomFieldError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static UpdateCustomFieldError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApiV3CustomFields409ErrorUpdateCustomField([NotNullWhen(true)] out ApiV3CustomFields409ErrorUpdateCustomField? value) =>
        _apiV3CustomFields409ErrorUpdateCustomFieldValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApiV3CustomFields409ErrorUpdateCustomField, TResult> onApiV3CustomFields409ErrorUpdateCustomField,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApiV3CustomFields409ErrorUpdateCustomField(
                out var apiV3CustomFields409ErrorUpdateCustomFieldValue) => onApiV3CustomFields409ErrorUpdateCustomField(
                apiV3CustomFields409ErrorUpdateCustomFieldValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateCustomFieldError)} holds no value.")
        };

    public void Match(Action<ApiV3CustomFields409ErrorUpdateCustomField> onApiV3CustomFields409ErrorUpdateCustomField,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetApiV3CustomFields409ErrorUpdateCustomField(
            out var apiV3CustomFields409ErrorUpdateCustomFieldValue)) onApiV3CustomFields409ErrorUpdateCustomField(
            apiV3CustomFields409ErrorUpdateCustomFieldValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateCustomFieldError)} holds no value.");
    }

    private static Task<UpdateCustomFieldError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 404 or 422 => response.RawBody().As(AsNoContent),
            409 => response.Json<ApiV3CustomFields409ErrorUpdateCustomField>().As(
                AsApiV3CustomFields409ErrorUpdateCustomField),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateCustomFieldError> Response { get; } = new(Create);
}
