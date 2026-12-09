<!-- Generated file — do not edit; regenerated with the SDK. -->

# Labels — operations

Accessor: `client.Labels` · Source: `src/ShortcutSoftware/Api/Labels.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLabel

- **Auth**: `options.ApiToken`
- **Signature**: `CreateLabel(CreateLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3LabelsResponse`
- **Error**: `ApiException<CreateLabelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLabelRequest` | `src/ShortcutSoftware/Requests/Labels/CreateLabelRequest.cs` |
| `ApiV3LabelsRequest` | `src/ShortcutSoftware/Models/ApiV3LabelsRequest.cs` |
| `ApiV3LabelsResponse` | `src/ShortcutSoftware/Models/ApiV3LabelsResponse.cs` |
| `CreateLabelError` | `src/ShortcutSoftware/Errors/CreateLabelError.cs` |

### DeleteLabel

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteLabel(DeleteLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LabelPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteLabelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLabelRequest` | `src/ShortcutSoftware/Requests/Labels/DeleteLabelRequest.cs` |
| `DeleteLabelError` | `src/ShortcutSoftware/Errors/DeleteLabelError.cs` |

### GetLabel

- **Auth**: `options.ApiToken`
- **Signature**: `GetLabel(GetLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LabelPublicId`
- **Returns**: `ApiV3LabelsResponse`
- **Error**: `ApiException<GetLabelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLabelRequest` | `src/ShortcutSoftware/Requests/Labels/GetLabelRequest.cs` |
| `ApiV3LabelsResponse` | `src/ShortcutSoftware/Models/ApiV3LabelsResponse.cs` |
| `GetLabelError` | `src/ShortcutSoftware/Errors/GetLabelError.cs` |

### ListLabelEpics

- **Auth**: `options.ApiToken`
- **Signature**: `ListLabelEpics(ListLabelEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LabelPublicId`
- **Returns**: `IReadOnlyList<EpicSlim>`
- **Error**: `ApiException<ListLabelEpicsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLabelEpicsRequest` | `src/ShortcutSoftware/Requests/Labels/ListLabelEpicsRequest.cs` |
| `EpicSlim` | `src/ShortcutSoftware/Models/EpicSlim.cs` |
| `ListLabelEpicsError` | `src/ShortcutSoftware/Errors/ListLabelEpicsError.cs` |

### ListLabelStories

- **Auth**: `options.ApiToken`
- **Signature**: `ListLabelStories(ListLabelStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LabelPublicId`
- **Query params (wire ← C#)**: `includes_description` ← `IncludesDescription`
- **Returns**: `IReadOnlyList<StorySlim>`
- **Error**: `ApiException<ListLabelStoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLabelStoriesRequest` | `src/ShortcutSoftware/Requests/Labels/ListLabelStoriesRequest.cs` |
| `StorySlim` | `src/ShortcutSoftware/Models/StorySlim.cs` |
| `ListLabelStoriesError` | `src/ShortcutSoftware/Errors/ListLabelStoriesError.cs` |

### ListLabels

- **Auth**: `options.ApiToken`
- **Signature**: `ListLabels(ListLabelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `slim` ← `Slim`
- **Returns**: `IReadOnlyList<Label>`
- **Error**: `ApiException<ListLabelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLabelsRequest` | `src/ShortcutSoftware/Requests/Labels/ListLabelsRequest.cs` |
| `Label` | `src/ShortcutSoftware/Models/Label.cs` |
| `ListLabelsError` | `src/ShortcutSoftware/Errors/ListLabelsError.cs` |

### UpdateLabel

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateLabel(UpdateLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LabelPublicId`, `Body`
- **Returns**: `ApiV3LabelsResponse`
- **Error**: `ApiException<UpdateLabelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLabelRequest` | `src/ShortcutSoftware/Requests/Labels/UpdateLabelRequest.cs` |
| `UpdateLabel` | `src/ShortcutSoftware/Models/UpdateLabel.cs` |
| `ApiV3LabelsResponse` | `src/ShortcutSoftware/Models/ApiV3LabelsResponse.cs` |
| `UpdateLabelError` | `src/ShortcutSoftware/Errors/UpdateLabelError.cs` |

