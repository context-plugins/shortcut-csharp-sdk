<!-- Generated file — do not edit; regenerated with the SDK. -->

# Objectives — operations

Accessor: `client.Objectives` · Source: `src/ShortcutSoftware/Api/Objectives.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateObjective

- **Auth**: `options.ApiToken`
- **Signature**: `CreateObjective(CreateObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3ObjectivesResponse`
- **Error**: `ApiException<CreateObjectiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetUnusableEntitlementError([NotNullWhen(true)] out UnusableEntitlementError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateObjectiveRequest` | `src/ShortcutSoftware/Requests/Objectives/CreateObjectiveRequest.cs` |
| `CreateMilestone` | `src/ShortcutSoftware/Models/CreateMilestone.cs` |
| `ApiV3ObjectivesResponse` | `src/ShortcutSoftware/Models/ApiV3ObjectivesResponse.cs` |
| `CreateObjectiveError` | `src/ShortcutSoftware/Errors/CreateObjectiveError.cs` |
| `UnusableEntitlementError` | `src/ShortcutSoftware/Models/UnusableEntitlementError.cs` |

### CreateObjectiveHealth

- **Auth**: `options.ApiToken`
- **Signature**: `CreateObjectiveHealth(CreateObjectiveHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ObjectivePublicId`, `Body`
- **Returns**: `ApiV3ObjectivesHealthResponse`
- **Error**: `ApiException<CreateObjectiveHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateObjectiveHealthRequest` | `src/ShortcutSoftware/Requests/Objectives/CreateObjectiveHealthRequest.cs` |
| `CreateEpicHealth` | `src/ShortcutSoftware/Models/CreateEpicHealth.cs` |
| `ApiV3ObjectivesHealthResponse` | `src/ShortcutSoftware/Models/ApiV3ObjectivesHealthResponse.cs` |
| `CreateObjectiveHealthError` | `src/ShortcutSoftware/Errors/CreateObjectiveHealthError.cs` |

### DeleteObjective

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteObjective(DeleteObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ObjectivePublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteObjectiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteObjectiveRequest` | `src/ShortcutSoftware/Requests/Objectives/DeleteObjectiveRequest.cs` |
| `DeleteObjectiveError` | `src/ShortcutSoftware/Errors/DeleteObjectiveError.cs` |

### GetObjective

- **Auth**: `options.ApiToken`
- **Signature**: `GetObjective(GetObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ObjectivePublicId`
- **Returns**: `ApiV3ObjectivesResponse`
- **Error**: `ApiException<GetObjectiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetObjectiveRequest` | `src/ShortcutSoftware/Requests/Objectives/GetObjectiveRequest.cs` |
| `ApiV3ObjectivesResponse` | `src/ShortcutSoftware/Models/ApiV3ObjectivesResponse.cs` |
| `GetObjectiveError` | `src/ShortcutSoftware/Errors/GetObjectiveError.cs` |

### GetObjectiveHealth

- **Auth**: `options.ApiToken`
- **Signature**: `GetObjectiveHealth(GetObjectiveHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ObjectivePublicId`
- **Returns**: `ApiV3ObjectivesHealthResponse`
- **Error**: `ApiException<GetObjectiveHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetObjectiveHealthRequest` | `src/ShortcutSoftware/Requests/Objectives/GetObjectiveHealthRequest.cs` |
| `ApiV3ObjectivesHealthResponse` | `src/ShortcutSoftware/Models/ApiV3ObjectivesHealthResponse.cs` |
| `GetObjectiveHealthError` | `src/ShortcutSoftware/Errors/GetObjectiveHealthError.cs` |

### ListObjectiveEpics

- **Auth**: `options.ApiToken`
- **Signature**: `ListObjectiveEpics(ListObjectiveEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ObjectivePublicId`
- **Returns**: `IReadOnlyList<EpicSlim>`
- **Error**: `ApiException<ListObjectiveEpicsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListObjectiveEpicsRequest` | `src/ShortcutSoftware/Requests/Objectives/ListObjectiveEpicsRequest.cs` |
| `EpicSlim` | `src/ShortcutSoftware/Models/EpicSlim.cs` |
| `ListObjectiveEpicsError` | `src/ShortcutSoftware/Errors/ListObjectiveEpicsError.cs` |

### ListObjectiveHealths

- **Auth**: `options.ApiToken`
- **Signature**: `ListObjectiveHealths(ListObjectiveHealthsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ObjectivePublicId`
- **Returns**: `IReadOnlyList<Health>`
- **Error**: `ApiException<ListObjectiveHealthsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListObjectiveHealthsRequest` | `src/ShortcutSoftware/Requests/Objectives/ListObjectiveHealthsRequest.cs` |
| `Health` | `src/ShortcutSoftware/Models/Health.cs` |
| `ListObjectiveHealthsError` | `src/ShortcutSoftware/Errors/ListObjectiveHealthsError.cs` |

### ListObjectives

- **Auth**: `options.ApiToken`
- **Signature**: `ListObjectives(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Objective>`
- **Error**: `ApiException<ListObjectivesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Objective` | `src/ShortcutSoftware/Models/Objective.cs` |
| `ListObjectivesError` | `src/ShortcutSoftware/Errors/ListObjectivesError.cs` |

### UpdateObjective

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateObjective(UpdateObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ObjectivePublicId`, `Body`
- **Returns**: `ApiV3ObjectivesResponse`
- **Error**: `ApiException<UpdateObjectiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateObjectiveRequest` | `src/ShortcutSoftware/Requests/Objectives/UpdateObjectiveRequest.cs` |
| `UpdateMilestone` | `src/ShortcutSoftware/Models/UpdateMilestone.cs` |
| `ApiV3ObjectivesResponse` | `src/ShortcutSoftware/Models/ApiV3ObjectivesResponse.cs` |
| `UpdateObjectiveError` | `src/ShortcutSoftware/Errors/UpdateObjectiveError.cs` |

