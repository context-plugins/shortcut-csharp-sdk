<!-- Generated file — do not edit; regenerated with the SDK. -->

# Search — operations

Accessor: `client.Search` · Source: `src/ShortcutSoftware/Api/Search.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SearchDocuments

- **Auth**: `options.ApiToken`
- **Signature**: `SearchDocuments(SearchDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Title`
- **Query params (wire ← C#)**: `title` ← `Title`, `archived` ← `Archived`, `created_by_me` ← `CreatedByMe`, `followed_by_me` ← `FollowedByMe`, `page_size` ← `PageSize`, `next` ← `Next`
- **Returns**: `ApiV3SearchDocumentsResponse`
- **Error**: `ApiException<SearchDocumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiV3SearchDocuments400ErrorSearchDocuments([NotNullWhen(true)] out ApiV3SearchDocuments400ErrorSearchDocuments? value)` [400] · `TryGetDisabledFeatureError([NotNullWhen(true)] out DisabledFeatureError? value)` [403] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchDocumentsRequest` | `src/ShortcutSoftware/Requests/Search/SearchDocumentsRequest.cs` |
| `ApiV3SearchDocumentsResponse` | `src/ShortcutSoftware/Models/ApiV3SearchDocumentsResponse.cs` |
| `SearchDocumentsError` | `src/ShortcutSoftware/Errors/SearchDocumentsError.cs` |
| `ApiV3SearchDocuments400ErrorSearchDocuments` | `src/ShortcutSoftware/Models/ApiV3SearchDocuments400ErrorSearchDocuments.cs` |
| `DisabledFeatureError` | `src/ShortcutSoftware/Models/DisabledFeatureError.cs` |

### SearchEpics

- **Auth**: `options.ApiToken`
- **Signature**: `SearchEpics(SearchEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`, `page_size` ← `PageSize`, `detail` ← `Detail`, `next` ← `Next`, `entity_types` ← `EntityTypes`
- **Returns**: `ApiV3SearchEpicsResponse`
- **Error**: `ApiException<SearchEpicsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiV3SearchEpics400ErrorSearchEpics([NotNullWhen(true)] out ApiV3SearchEpics400ErrorSearchEpics? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchEpicsRequest` | `src/ShortcutSoftware/Requests/Search/SearchEpicsRequest.cs` |
| `DetailVariantZatlyh` | `src/ShortcutSoftware/Models/Enums/DetailVariantZatlyh.cs` |
| `EntityType` | `src/ShortcutSoftware/Models/Enums/EntityType.cs` |
| `ApiV3SearchEpicsResponse` | `src/ShortcutSoftware/Models/ApiV3SearchEpicsResponse.cs` |
| `SearchEpicsError` | `src/ShortcutSoftware/Errors/SearchEpicsError.cs` |
| `ApiV3SearchEpics400ErrorSearchEpics` | `src/ShortcutSoftware/Models/ApiV3SearchEpics400ErrorSearchEpics.cs` |

### SearchInvoke

- **Auth**: `options.ApiToken`
- **Signature**: `SearchInvoke(SearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`, `page_size` ← `PageSize`, `detail` ← `Detail`, `next` ← `Next`, `entity_types` ← `EntityTypes`
- **Returns**: `ApiV3SearchResponse`
- **Error**: `ApiException<SearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiV3Search400ErrorSearch([NotNullWhen(true)] out ApiV3Search400ErrorSearch? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchRequest` | `src/ShortcutSoftware/Requests/Search/SearchRequest.cs` |
| `DetailVariantZatlyh` | `src/ShortcutSoftware/Models/Enums/DetailVariantZatlyh.cs` |
| `EntityType` | `src/ShortcutSoftware/Models/Enums/EntityType.cs` |
| `ApiV3SearchResponse` | `src/ShortcutSoftware/Models/ApiV3SearchResponse.cs` |
| `SearchError` | `src/ShortcutSoftware/Errors/SearchError.cs` |
| `ApiV3Search400ErrorSearch` | `src/ShortcutSoftware/Models/ApiV3Search400ErrorSearch.cs` |

### SearchIterations

- **Auth**: `options.ApiToken`
- **Signature**: `SearchIterations(SearchIterationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`, `page_size` ← `PageSize`, `detail` ← `Detail`, `next` ← `Next`, `entity_types` ← `EntityTypes`
- **Returns**: `ApiV3SearchIterationsResponse`
- **Error**: `ApiException<SearchIterationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiV3SearchIterations400ErrorSearchIterations([NotNullWhen(true)] out ApiV3SearchIterations400ErrorSearchIterations? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchIterationsRequest` | `src/ShortcutSoftware/Requests/Search/SearchIterationsRequest.cs` |
| `DetailVariantZatlyh` | `src/ShortcutSoftware/Models/Enums/DetailVariantZatlyh.cs` |
| `EntityType` | `src/ShortcutSoftware/Models/Enums/EntityType.cs` |
| `ApiV3SearchIterationsResponse` | `src/ShortcutSoftware/Models/ApiV3SearchIterationsResponse.cs` |
| `SearchIterationsError` | `src/ShortcutSoftware/Errors/SearchIterationsError.cs` |
| `ApiV3SearchIterations400ErrorSearchIterations` | `src/ShortcutSoftware/Models/ApiV3SearchIterations400ErrorSearchIterations.cs` |

### SearchMilestones

- **Auth**: `options.ApiToken`
- **Signature**: `SearchMilestones(SearchMilestonesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`, `page_size` ← `PageSize`, `detail` ← `Detail`, `next` ← `Next`, `entity_types` ← `EntityTypes`
- **Returns**: `ApiV3SearchMilestonesResponse`
- **Error**: `ApiException<SearchMilestonesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiV3SearchMilestones400ErrorSearchMilestones([NotNullWhen(true)] out ApiV3SearchMilestones400ErrorSearchMilestones? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchMilestonesRequest` | `src/ShortcutSoftware/Requests/Search/SearchMilestonesRequest.cs` |
| `DetailVariantZatlyh` | `src/ShortcutSoftware/Models/Enums/DetailVariantZatlyh.cs` |
| `EntityType` | `src/ShortcutSoftware/Models/Enums/EntityType.cs` |
| `ApiV3SearchMilestonesResponse` | `src/ShortcutSoftware/Models/ApiV3SearchMilestonesResponse.cs` |
| `SearchMilestonesError` | `src/ShortcutSoftware/Errors/SearchMilestonesError.cs` |
| `ApiV3SearchMilestones400ErrorSearchMilestones` | `src/ShortcutSoftware/Models/ApiV3SearchMilestones400ErrorSearchMilestones.cs` |

### SearchObjectives

- **Auth**: `options.ApiToken`
- **Signature**: `SearchObjectives(SearchObjectivesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`, `page_size` ← `PageSize`, `detail` ← `Detail`, `next` ← `Next`, `entity_types` ← `EntityTypes`
- **Returns**: `ApiV3SearchObjectivesResponse`
- **Error**: `ApiException<SearchObjectivesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiV3SearchObjectives400ErrorSearchObjectives([NotNullWhen(true)] out ApiV3SearchObjectives400ErrorSearchObjectives? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchObjectivesRequest` | `src/ShortcutSoftware/Requests/Search/SearchObjectivesRequest.cs` |
| `DetailVariantZatlyh` | `src/ShortcutSoftware/Models/Enums/DetailVariantZatlyh.cs` |
| `EntityType` | `src/ShortcutSoftware/Models/Enums/EntityType.cs` |
| `ApiV3SearchObjectivesResponse` | `src/ShortcutSoftware/Models/ApiV3SearchObjectivesResponse.cs` |
| `SearchObjectivesError` | `src/ShortcutSoftware/Errors/SearchObjectivesError.cs` |
| `ApiV3SearchObjectives400ErrorSearchObjectives` | `src/ShortcutSoftware/Models/ApiV3SearchObjectives400ErrorSearchObjectives.cs` |

### SearchStories

- **Auth**: `options.ApiToken`
- **Signature**: `SearchStories(SearchStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`, `page_size` ← `PageSize`, `detail` ← `Detail`, `next` ← `Next`, `entity_types` ← `EntityTypes`
- **Returns**: `ApiV3SearchStoriesResponse`
- **Error**: `ApiException<SearchStoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetApiV3SearchStories400ErrorSearchStories([NotNullWhen(true)] out ApiV3SearchStories400ErrorSearchStories? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchStoriesRequest` | `src/ShortcutSoftware/Requests/Search/SearchStoriesRequest.cs` |
| `DetailVariantZatlyh` | `src/ShortcutSoftware/Models/Enums/DetailVariantZatlyh.cs` |
| `EntityType` | `src/ShortcutSoftware/Models/Enums/EntityType.cs` |
| `ApiV3SearchStoriesResponse` | `src/ShortcutSoftware/Models/ApiV3SearchStoriesResponse.cs` |
| `SearchStoriesError` | `src/ShortcutSoftware/Errors/SearchStoriesError.cs` |
| `ApiV3SearchStories400ErrorSearchStories` | `src/ShortcutSoftware/Models/ApiV3SearchStories400ErrorSearchStories.cs` |

