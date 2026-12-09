<!-- Generated file — do not edit; regenerated with the SDK. -->

# IterationsApi — operations

Accessor: `client.IterationsApi` · Source: `src/ShortcutSoftware/Api/IterationsApi.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIteration

- **Auth**: `options.ApiToken`
- **Signature**: `CreateIteration(CreateIterationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3IterationsResponse`
- **Error**: `ApiException<CreateIterationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIterationRequest` | `src/ShortcutSoftware/Requests/IterationsApi/CreateIterationRequest.cs` |
| `CreateIteration` | `src/ShortcutSoftware/Models/CreateIteration.cs` |
| `ApiV3IterationsResponse` | `src/ShortcutSoftware/Models/ApiV3IterationsResponse.cs` |
| `CreateIterationError` | `src/ShortcutSoftware/Errors/CreateIterationError.cs` |

### DeleteIteration

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteIteration(DeleteIterationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IterationPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteIterationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIterationRequest` | `src/ShortcutSoftware/Requests/IterationsApi/DeleteIterationRequest.cs` |
| `DeleteIterationError` | `src/ShortcutSoftware/Errors/DeleteIterationError.cs` |

### DisableIterations

- **Auth**: `options.ApiToken`
- **Signature**: `DisableIterations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableIterationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableIterationsError` | `src/ShortcutSoftware/Errors/DisableIterationsError.cs` |

### EnableIterations

- **Auth**: `options.ApiToken`
- **Signature**: `EnableIterations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableIterationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableIterationsError` | `src/ShortcutSoftware/Errors/EnableIterationsError.cs` |

### GetIteration

- **Auth**: `options.ApiToken`
- **Signature**: `GetIteration(GetIterationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IterationPublicId`
- **Returns**: `ApiV3IterationsResponse`
- **Error**: `ApiException<GetIterationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIterationRequest` | `src/ShortcutSoftware/Requests/IterationsApi/GetIterationRequest.cs` |
| `ApiV3IterationsResponse` | `src/ShortcutSoftware/Models/ApiV3IterationsResponse.cs` |
| `GetIterationError` | `src/ShortcutSoftware/Errors/GetIterationError.cs` |

### ListIterationStories

- **Auth**: `options.ApiToken`
- **Signature**: `ListIterationStories(ListIterationStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IterationPublicId`
- **Query params (wire ← C#)**: `includes_description` ← `IncludesDescription`
- **Returns**: `IReadOnlyList<StorySlim>`
- **Error**: `ApiException<ListIterationStoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIterationStoriesRequest` | `src/ShortcutSoftware/Requests/IterationsApi/ListIterationStoriesRequest.cs` |
| `StorySlim` | `src/ShortcutSoftware/Models/StorySlim.cs` |
| `ListIterationStoriesError` | `src/ShortcutSoftware/Errors/ListIterationStoriesError.cs` |

### ListIterations

- **Auth**: `options.ApiToken`
- **Signature**: `ListIterations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<IterationSlim>`
- **Error**: `ApiException<ListIterationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IterationSlim` | `src/ShortcutSoftware/Models/IterationSlim.cs` |
| `ListIterationsError` | `src/ShortcutSoftware/Errors/ListIterationsError.cs` |

### UpdateIteration

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateIteration(UpdateIterationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IterationPublicId`, `Body`
- **Returns**: `ApiV3IterationsResponse`
- **Error**: `ApiException<UpdateIterationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIterationRequest` | `src/ShortcutSoftware/Requests/IterationsApi/UpdateIterationRequest.cs` |
| `UpdateIteration` | `src/ShortcutSoftware/Models/UpdateIteration.cs` |
| `ApiV3IterationsResponse` | `src/ShortcutSoftware/Models/ApiV3IterationsResponse.cs` |
| `UpdateIterationError` | `src/ShortcutSoftware/Errors/UpdateIterationError.cs` |

