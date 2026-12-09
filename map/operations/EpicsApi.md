<!-- Generated file — do not edit; regenerated with the SDK. -->

# EpicsApi — operations

Accessor: `client.EpicsApi` · Source: `src/ShortcutSoftware/Api/EpicsApi.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEpic

- **Auth**: `options.ApiToken`
- **Signature**: `CreateEpic(CreateEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3EpicsResponse`
- **Error**: `ApiException<CreateEpicError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEpicRequest` | `src/ShortcutSoftware/Requests/EpicsApi/CreateEpicRequest.cs` |
| `CreateEpic` | `src/ShortcutSoftware/Models/CreateEpic.cs` |
| `ApiV3EpicsResponse` | `src/ShortcutSoftware/Models/ApiV3EpicsResponse.cs` |
| `CreateEpicError` | `src/ShortcutSoftware/Errors/CreateEpicError.cs` |

### CreateEpicComment

- **Auth**: `options.ApiToken`
- **Signature**: `CreateEpicComment(CreateEpicCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`, `Body`
- **Returns**: `ApiV3EpicsCommentsResponse`
- **Error**: `ApiException<CreateEpicCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEpicCommentRequest` | `src/ShortcutSoftware/Requests/EpicsApi/CreateEpicCommentRequest.cs` |
| `CreateEpicComment` | `src/ShortcutSoftware/Models/CreateEpicComment.cs` |
| `ApiV3EpicsCommentsResponse` | `src/ShortcutSoftware/Models/ApiV3EpicsCommentsResponse.cs` |
| `CreateEpicCommentError` | `src/ShortcutSoftware/Errors/CreateEpicCommentError.cs` |

### CreateEpicCommentComment

- **Auth**: `options.ApiToken`
- **Signature**: `CreateEpicCommentComment(CreateEpicCommentCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`, `CommentPublicId`, `Body`
- **Returns**: `ApiV3EpicsCommentsResponse`
- **Error**: `ApiException<CreateEpicCommentCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEpicCommentCommentRequest` | `src/ShortcutSoftware/Requests/EpicsApi/CreateEpicCommentCommentRequest.cs` |
| `CreateCommentComment` | `src/ShortcutSoftware/Models/CreateCommentComment.cs` |
| `ApiV3EpicsCommentsResponse` | `src/ShortcutSoftware/Models/ApiV3EpicsCommentsResponse.cs` |
| `CreateEpicCommentCommentError` | `src/ShortcutSoftware/Errors/CreateEpicCommentCommentError.cs` |

### CreateEpicHealth

- **Auth**: `options.ApiToken`
- **Signature**: `CreateEpicHealth(CreateEpicHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`, `Body`
- **Returns**: `ApiV3EpicsHealthResponse`
- **Error**: `ApiException<CreateEpicHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEpicHealthRequest` | `src/ShortcutSoftware/Requests/EpicsApi/CreateEpicHealthRequest.cs` |
| `CreateEpicHealth` | `src/ShortcutSoftware/Models/CreateEpicHealth.cs` |
| `ApiV3EpicsHealthResponse` | `src/ShortcutSoftware/Models/ApiV3EpicsHealthResponse.cs` |
| `CreateEpicHealthError` | `src/ShortcutSoftware/Errors/CreateEpicHealthError.cs` |

### DeleteEpic

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteEpic(DeleteEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEpicError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEpicRequest` | `src/ShortcutSoftware/Requests/EpicsApi/DeleteEpicRequest.cs` |
| `DeleteEpicError` | `src/ShortcutSoftware/Errors/DeleteEpicError.cs` |

### DeleteEpicComment

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteEpicComment(DeleteEpicCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`, `CommentPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEpicCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEpicCommentRequest` | `src/ShortcutSoftware/Requests/EpicsApi/DeleteEpicCommentRequest.cs` |
| `DeleteEpicCommentError` | `src/ShortcutSoftware/Errors/DeleteEpicCommentError.cs` |

### GetEpic

- **Auth**: `options.ApiToken`
- **Signature**: `GetEpic(GetEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`
- **Returns**: `ApiV3EpicsResponse`
- **Error**: `ApiException<GetEpicError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEpicRequest` | `src/ShortcutSoftware/Requests/EpicsApi/GetEpicRequest.cs` |
| `ApiV3EpicsResponse` | `src/ShortcutSoftware/Models/ApiV3EpicsResponse.cs` |
| `GetEpicError` | `src/ShortcutSoftware/Errors/GetEpicError.cs` |

### GetEpicComment

- **Auth**: `options.ApiToken`
- **Signature**: `GetEpicComment(GetEpicCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`, `CommentPublicId`
- **Returns**: `ApiV3EpicsCommentsResponse`
- **Error**: `ApiException<GetEpicCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEpicCommentRequest` | `src/ShortcutSoftware/Requests/EpicsApi/GetEpicCommentRequest.cs` |
| `ApiV3EpicsCommentsResponse` | `src/ShortcutSoftware/Models/ApiV3EpicsCommentsResponse.cs` |
| `GetEpicCommentError` | `src/ShortcutSoftware/Errors/GetEpicCommentError.cs` |

### GetEpicHealth

- **Auth**: `options.ApiToken`
- **Signature**: `GetEpicHealth(GetEpicHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`
- **Returns**: `ApiV3EpicsHealthResponse`
- **Error**: `ApiException<GetEpicHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEpicHealthRequest` | `src/ShortcutSoftware/Requests/EpicsApi/GetEpicHealthRequest.cs` |
| `ApiV3EpicsHealthResponse` | `src/ShortcutSoftware/Models/ApiV3EpicsHealthResponse.cs` |
| `GetEpicHealthError` | `src/ShortcutSoftware/Errors/GetEpicHealthError.cs` |

### ListEpicComments

- **Auth**: `options.ApiToken`
- **Signature**: `ListEpicComments(ListEpicCommentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`
- **Returns**: `IReadOnlyList<ThreadedComment>`
- **Error**: `ApiException<ListEpicCommentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEpicCommentsRequest` | `src/ShortcutSoftware/Requests/EpicsApi/ListEpicCommentsRequest.cs` |
| `ThreadedComment` | `src/ShortcutSoftware/Models/ThreadedComment.cs` |
| `ListEpicCommentsError` | `src/ShortcutSoftware/Errors/ListEpicCommentsError.cs` |

### ListEpicDocuments

- **Auth**: `options.ApiToken`
- **Signature**: `ListEpicDocuments(ListEpicDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`
- **Returns**: `IReadOnlyList<DocSlim>`
- **Error**: `ApiException<ListEpicDocumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEpicDocumentsRequest` | `src/ShortcutSoftware/Requests/EpicsApi/ListEpicDocumentsRequest.cs` |
| `DocSlim` | `src/ShortcutSoftware/Models/DocSlim.cs` |
| `ListEpicDocumentsError` | `src/ShortcutSoftware/Errors/ListEpicDocumentsError.cs` |

### ListEpicHealths

- **Auth**: `options.ApiToken`
- **Signature**: `ListEpicHealths(ListEpicHealthsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`
- **Returns**: `IReadOnlyList<Health>`
- **Error**: `ApiException<ListEpicHealthsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEpicHealthsRequest` | `src/ShortcutSoftware/Requests/EpicsApi/ListEpicHealthsRequest.cs` |
| `Health` | `src/ShortcutSoftware/Models/Health.cs` |
| `ListEpicHealthsError` | `src/ShortcutSoftware/Errors/ListEpicHealthsError.cs` |

### ListEpicStories

- **Auth**: `options.ApiToken`
- **Signature**: `ListEpicStories(ListEpicStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`
- **Query params (wire ← C#)**: `includes_description` ← `IncludesDescription`
- **Returns**: `IReadOnlyList<StorySlim>`
- **Error**: `ApiException<ListEpicStoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEpicStoriesRequest` | `src/ShortcutSoftware/Requests/EpicsApi/ListEpicStoriesRequest.cs` |
| `StorySlim` | `src/ShortcutSoftware/Models/StorySlim.cs` |
| `ListEpicStoriesError` | `src/ShortcutSoftware/Errors/ListEpicStoriesError.cs` |

### ListEpics

- **Auth**: `options.ApiToken`
- **Signature**: `ListEpics(ListEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `includes_description` ← `IncludesDescription`
- **Returns**: `IReadOnlyList<EpicSlim>`
- **Error**: `ApiException<ListEpicsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEpicsRequest` | `src/ShortcutSoftware/Requests/EpicsApi/ListEpicsRequest.cs` |
| `EpicSlim` | `src/ShortcutSoftware/Models/EpicSlim.cs` |
| `ListEpicsError` | `src/ShortcutSoftware/Errors/ListEpicsError.cs` |

### ListEpicsPaginated

- **Auth**: `options.ApiToken`
- **Signature**: `ListEpicsPaginated(ListEpicsPaginatedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `includes_description` ← `IncludesDescription`, `page` ← `Page`, `page_size` ← `PageSize`
- **Returns**: `ApiV3EpicsPaginatedResponse`
- **Error**: `ApiException<ListEpicsPaginatedError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEpicsPaginatedRequest` | `src/ShortcutSoftware/Requests/EpicsApi/ListEpicsPaginatedRequest.cs` |
| `ApiV3EpicsPaginatedResponse` | `src/ShortcutSoftware/Models/ApiV3EpicsPaginatedResponse.cs` |
| `ListEpicsPaginatedError` | `src/ShortcutSoftware/Errors/ListEpicsPaginatedError.cs` |

### UpdateEpic

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateEpic(UpdateEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`, `Body`
- **Returns**: `ApiV3EpicsResponse`
- **Error**: `ApiException<UpdateEpicError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEpicRequest` | `src/ShortcutSoftware/Requests/EpicsApi/UpdateEpicRequest.cs` |
| `UpdateEpic` | `src/ShortcutSoftware/Models/UpdateEpic.cs` |
| `ApiV3EpicsResponse` | `src/ShortcutSoftware/Models/ApiV3EpicsResponse.cs` |
| `UpdateEpicError` | `src/ShortcutSoftware/Errors/UpdateEpicError.cs` |

### UpdateEpicComment

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateEpicComment(UpdateEpicCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EpicPublicId`, `CommentPublicId`, `Body`
- **Returns**: `ApiV3EpicsCommentsResponse`
- **Error**: `ApiException<UpdateEpicCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEpicCommentRequest` | `src/ShortcutSoftware/Requests/EpicsApi/UpdateEpicCommentRequest.cs` |
| `UpdateComment` | `src/ShortcutSoftware/Models/UpdateComment.cs` |
| `ApiV3EpicsCommentsResponse` | `src/ShortcutSoftware/Models/ApiV3EpicsCommentsResponse.cs` |
| `UpdateEpicCommentError` | `src/ShortcutSoftware/Errors/UpdateEpicCommentError.cs` |

