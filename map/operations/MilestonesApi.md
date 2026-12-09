<!-- Generated file — do not edit; regenerated with the SDK. -->

# MilestonesApi — operations

Accessor: `client.MilestonesApi` · Source: `src/ShortcutSoftware/Api/MilestonesApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMilestone

- **Auth**: `options.ApiToken`
- **Signature**: `CreateMilestone(CreateMilestoneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3MilestonesResponse`
- **Error**: `ApiException<CreateMilestoneError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetUnusableEntitlementError([NotNullWhen(true)] out UnusableEntitlementError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMilestoneRequest` | `src/ShortcutSoftware/Requests/MilestonesApi/CreateMilestoneRequest.cs` |
| `CreateMilestone` | `src/ShortcutSoftware/Models/CreateMilestone.cs` |
| `ApiV3MilestonesResponse` | `src/ShortcutSoftware/Models/ApiV3MilestonesResponse.cs` |
| `CreateMilestoneError` | `src/ShortcutSoftware/Errors/CreateMilestoneError.cs` |
| `UnusableEntitlementError` | `src/ShortcutSoftware/Models/UnusableEntitlementError.cs` |

### DeleteMilestone

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteMilestone(DeleteMilestoneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MilestonePublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteMilestoneError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMilestoneRequest` | `src/ShortcutSoftware/Requests/MilestonesApi/DeleteMilestoneRequest.cs` |
| `DeleteMilestoneError` | `src/ShortcutSoftware/Errors/DeleteMilestoneError.cs` |

### GetMilestone

- **Auth**: `options.ApiToken`
- **Signature**: `GetMilestone(GetMilestoneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MilestonePublicId`
- **Returns**: `ApiV3MilestonesResponse`
- **Error**: `ApiException<GetMilestoneError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMilestoneRequest` | `src/ShortcutSoftware/Requests/MilestonesApi/GetMilestoneRequest.cs` |
| `ApiV3MilestonesResponse` | `src/ShortcutSoftware/Models/ApiV3MilestonesResponse.cs` |
| `GetMilestoneError` | `src/ShortcutSoftware/Errors/GetMilestoneError.cs` |

### ListMilestoneEpics

- **Auth**: `options.ApiToken`
- **Signature**: `ListMilestoneEpics(ListMilestoneEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MilestonePublicId`
- **Returns**: `IReadOnlyList<EpicSlim>`
- **Error**: `ApiException<ListMilestoneEpicsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMilestoneEpicsRequest` | `src/ShortcutSoftware/Requests/MilestonesApi/ListMilestoneEpicsRequest.cs` |
| `EpicSlim` | `src/ShortcutSoftware/Models/EpicSlim.cs` |
| `ListMilestoneEpicsError` | `src/ShortcutSoftware/Errors/ListMilestoneEpicsError.cs` |

### ListMilestones

- **Auth**: `options.ApiToken`
- **Signature**: `ListMilestones(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Milestone>`
- **Error**: `ApiException<ListMilestonesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Milestone` | `src/ShortcutSoftware/Models/Milestone.cs` |
| `ListMilestonesError` | `src/ShortcutSoftware/Errors/ListMilestonesError.cs` |

### UpdateMilestone

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateMilestone(UpdateMilestoneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MilestonePublicId`, `Body`
- **Returns**: `ApiV3MilestonesResponse`
- **Error**: `ApiException<UpdateMilestoneError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMilestoneRequest` | `src/ShortcutSoftware/Requests/MilestonesApi/UpdateMilestoneRequest.cs` |
| `UpdateMilestone` | `src/ShortcutSoftware/Models/UpdateMilestone.cs` |
| `ApiV3MilestonesResponse` | `src/ShortcutSoftware/Models/ApiV3MilestonesResponse.cs` |
| `UpdateMilestoneError` | `src/ShortcutSoftware/Errors/UpdateMilestoneError.cs` |

