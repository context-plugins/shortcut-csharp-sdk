<!-- Generated file — do not edit; regenerated with the SDK. -->

# KeyResults — operations

Accessor: `client.KeyResults` · Source: `src/ShortcutSoftware/Api/KeyResults.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetKeyResult

- **Auth**: `options.ApiToken`
- **Signature**: `GetKeyResult(GetKeyResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KeyResultPublicId`
- **Returns**: `KeyResult`
- **Error**: `ApiException<GetKeyResultError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetKeyResultRequest` | `src/ShortcutSoftware/Requests/KeyResults/GetKeyResultRequest.cs` |
| `KeyResult` | `src/ShortcutSoftware/Models/KeyResult.cs` |
| `GetKeyResultError` | `src/ShortcutSoftware/Errors/GetKeyResultError.cs` |

### UpdateKeyResult

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateKeyResult(UpdateKeyResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `KeyResultPublicId`, `Body`
- **Returns**: `KeyResult`
- **Error**: `ApiException<UpdateKeyResultError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateKeyResultRequest` | `src/ShortcutSoftware/Requests/KeyResults/UpdateKeyResultRequest.cs` |
| `UpdateKeyResult` | `src/ShortcutSoftware/Models/UpdateKeyResult.cs` |
| `KeyResult` | `src/ShortcutSoftware/Models/KeyResult.cs` |
| `UpdateKeyResultError` | `src/ShortcutSoftware/Errors/UpdateKeyResultError.cs` |

