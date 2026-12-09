<!-- Generated file — do not edit; regenerated with the SDK. -->

# StoriesApi — operations

Accessor: `client.StoriesApi` · Source: `src/ShortcutSoftware/Api/StoriesApi.cs` · 23 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMultipleStories

- **Auth**: `options.ApiToken`
- **Signature**: `CreateMultipleStories(CreateMultipleStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyList<StorySlim>`
- **Error**: `ApiException<CreateMultipleStoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMultipleStoriesRequest` | `src/ShortcutSoftware/Requests/StoriesApi/CreateMultipleStoriesRequest.cs` |
| `CreateStories` | `src/ShortcutSoftware/Models/CreateStories.cs` |
| `StorySlim` | `src/ShortcutSoftware/Models/StorySlim.cs` |
| `CreateMultipleStoriesError` | `src/ShortcutSoftware/Errors/CreateMultipleStoriesError.cs` |

### CreateStory

- **Auth**: `options.ApiToken`
- **Signature**: `CreateStory(CreateStoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3StoriesResponse`
- **Error**: `ApiException<CreateStoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStoryRequest` | `src/ShortcutSoftware/Requests/StoriesApi/CreateStoryRequest.cs` |
| `ApiV3StoriesRequest` | `src/ShortcutSoftware/Models/ApiV3StoriesRequest.cs` |
| `ApiV3StoriesResponse` | `src/ShortcutSoftware/Models/ApiV3StoriesResponse.cs` |
| `CreateStoryError` | `src/ShortcutSoftware/Errors/CreateStoryError.cs` |

### CreateStoryComment

- **Auth**: `options.ApiToken`
- **Signature**: `CreateStoryComment(CreateStoryCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `Body`
- **Returns**: `ApiV3StoriesCommentsResponse`
- **Error**: `ApiException<CreateStoryCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStoryCommentRequest` | `src/ShortcutSoftware/Requests/StoriesApi/CreateStoryCommentRequest.cs` |
| `CreateStoryComment` | `src/ShortcutSoftware/Models/CreateStoryComment.cs` |
| `ApiV3StoriesCommentsResponse` | `src/ShortcutSoftware/Models/ApiV3StoriesCommentsResponse.cs` |
| `CreateStoryCommentError` | `src/ShortcutSoftware/Errors/CreateStoryCommentError.cs` |

### CreateStoryFromTemplate

- **Auth**: `options.ApiToken`
- **Signature**: `CreateStoryFromTemplate(CreateStoryFromTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3StoriesFromTemplateResponse`
- **Error**: `ApiException<CreateStoryFromTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStoryFromTemplateRequest` | `src/ShortcutSoftware/Requests/StoriesApi/CreateStoryFromTemplateRequest.cs` |
| `ApiV3StoriesFromTemplateRequest` | `src/ShortcutSoftware/Models/ApiV3StoriesFromTemplateRequest.cs` |
| `ApiV3StoriesFromTemplateResponse` | `src/ShortcutSoftware/Models/ApiV3StoriesFromTemplateResponse.cs` |
| `CreateStoryFromTemplateError` | `src/ShortcutSoftware/Errors/CreateStoryFromTemplateError.cs` |

### CreateStoryReaction

- **Auth**: `options.ApiToken`
- **Signature**: `CreateStoryReaction(CreateStoryReactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `CommentPublicId`, `Body`
- **Returns**: `IReadOnlyList<StoryReaction>`
- **Error**: `ApiException<CreateStoryReactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStoryReactionRequest` | `src/ShortcutSoftware/Requests/StoriesApi/CreateStoryReactionRequest.cs` |
| `CreateOrDeleteStoryReaction` | `src/ShortcutSoftware/Models/CreateOrDeleteStoryReaction.cs` |
| `StoryReaction` | `src/ShortcutSoftware/Models/StoryReaction.cs` |
| `CreateStoryReactionError` | `src/ShortcutSoftware/Errors/CreateStoryReactionError.cs` |

### CreateTask

- **Auth**: `options.ApiToken`
- **Signature**: `CreateTask(CreateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `Body`
- **Returns**: `ApiV3StoriesTasksResponse`
- **Error**: `ApiException<CreateTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTaskRequest` | `src/ShortcutSoftware/Requests/StoriesApi/CreateTaskRequest.cs` |
| `CreateTask` | `src/ShortcutSoftware/Models/CreateTask.cs` |
| `ApiV3StoriesTasksResponse` | `src/ShortcutSoftware/Models/ApiV3StoriesTasksResponse.cs` |
| `CreateTaskError` | `src/ShortcutSoftware/Errors/CreateTaskError.cs` |

### DeleteMultipleStories

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteMultipleStories(DeleteMultipleStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContentType`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteMultipleStoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMultipleStoriesRequest` | `src/ShortcutSoftware/Requests/StoriesApi/DeleteMultipleStoriesRequest.cs` |
| `ContentType` | `src/ShortcutSoftware/Models/Enums/ContentType.cs` |
| `DeleteMultipleStoriesError` | `src/ShortcutSoftware/Errors/DeleteMultipleStoriesError.cs` |

### DeleteStory

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteStory(DeleteStoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteStoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStoryRequest` | `src/ShortcutSoftware/Requests/StoriesApi/DeleteStoryRequest.cs` |
| `DeleteStoryError` | `src/ShortcutSoftware/Errors/DeleteStoryError.cs` |

### DeleteStoryComment

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteStoryComment(DeleteStoryCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `CommentPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteStoryCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStoryCommentRequest` | `src/ShortcutSoftware/Requests/StoriesApi/DeleteStoryCommentRequest.cs` |
| `DeleteStoryCommentError` | `src/ShortcutSoftware/Errors/DeleteStoryCommentError.cs` |

### DeleteStoryReaction

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteStoryReaction(DeleteStoryReactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `CommentPublicId`, `ContentType`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteStoryReactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStoryReactionRequest` | `src/ShortcutSoftware/Requests/StoriesApi/DeleteStoryReactionRequest.cs` |
| `ContentType` | `src/ShortcutSoftware/Models/Enums/ContentType.cs` |
| `DeleteStoryReactionError` | `src/ShortcutSoftware/Errors/DeleteStoryReactionError.cs` |

### DeleteTask

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteTask(DeleteTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `TaskPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTaskRequest` | `src/ShortcutSoftware/Requests/StoriesApi/DeleteTaskRequest.cs` |
| `DeleteTaskError` | `src/ShortcutSoftware/Errors/DeleteTaskError.cs` |

### GetStory

- **Auth**: `options.ApiToken`
- **Signature**: `GetStory(GetStoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`
- **Returns**: `ApiV3StoriesResponse`
- **Error**: `ApiException<GetStoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStoryRequest` | `src/ShortcutSoftware/Requests/StoriesApi/GetStoryRequest.cs` |
| `ApiV3StoriesResponse` | `src/ShortcutSoftware/Models/ApiV3StoriesResponse.cs` |
| `GetStoryError` | `src/ShortcutSoftware/Errors/GetStoryError.cs` |

### GetStoryComment

- **Auth**: `options.ApiToken`
- **Signature**: `GetStoryComment(GetStoryCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `CommentPublicId`
- **Returns**: `ApiV3StoriesCommentsResponse`
- **Error**: `ApiException<GetStoryCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStoryCommentRequest` | `src/ShortcutSoftware/Requests/StoriesApi/GetStoryCommentRequest.cs` |
| `ApiV3StoriesCommentsResponse` | `src/ShortcutSoftware/Models/ApiV3StoriesCommentsResponse.cs` |
| `GetStoryCommentError` | `src/ShortcutSoftware/Errors/GetStoryCommentError.cs` |

### GetTask

- **Auth**: `options.ApiToken`
- **Signature**: `GetTask(GetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `TaskPublicId`
- **Returns**: `ApiV3StoriesTasksResponse`
- **Error**: `ApiException<GetTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTaskRequest` | `src/ShortcutSoftware/Requests/StoriesApi/GetTaskRequest.cs` |
| `ApiV3StoriesTasksResponse` | `src/ShortcutSoftware/Models/ApiV3StoriesTasksResponse.cs` |
| `GetTaskError` | `src/ShortcutSoftware/Errors/GetTaskError.cs` |

### ListStoryComment

- **Auth**: `options.ApiToken`
- **Signature**: `ListStoryComment(ListStoryCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`
- **Returns**: `IReadOnlyList<StoryComment>`
- **Error**: `ApiException<ListStoryCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStoryCommentRequest` | `src/ShortcutSoftware/Requests/StoriesApi/ListStoryCommentRequest.cs` |
| `StoryComment` | `src/ShortcutSoftware/Models/StoryComment.cs` |
| `ListStoryCommentError` | `src/ShortcutSoftware/Errors/ListStoryCommentError.cs` |

### ListStorySubTasks

- **Auth**: `options.ApiToken`
- **Signature**: `ListStorySubTasks(ListStorySubTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`
- **Returns**: `IReadOnlyList<StorySlim>`
- **Error**: `ApiException<ListStorySubTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStorySubTasksRequest` | `src/ShortcutSoftware/Requests/StoriesApi/ListStorySubTasksRequest.cs` |
| `StorySlim` | `src/ShortcutSoftware/Models/StorySlim.cs` |
| `ListStorySubTasksError` | `src/ShortcutSoftware/Errors/ListStorySubTasksError.cs` |

### QueryStories

- **Auth**: `options.ApiToken`
- **Signature**: `QueryStories(QueryStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyList<StorySlim>`
- **Error**: `ApiException<QueryStoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `QueryStoriesRequest` | `src/ShortcutSoftware/Requests/StoriesApi/QueryStoriesRequest.cs` |
| `SearchStories` | `src/ShortcutSoftware/Models/SearchStories.cs` |
| `StorySlim` | `src/ShortcutSoftware/Models/StorySlim.cs` |
| `QueryStoriesError` | `src/ShortcutSoftware/Errors/QueryStoriesError.cs` |

### StoryHistory

- **Auth**: `options.ApiToken`
- **Signature**: `StoryHistory(StoryHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`
- **Returns**: `IReadOnlyList<History>`
- **Error**: `ApiException<StoryHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StoryHistoryRequest` | `src/ShortcutSoftware/Requests/StoriesApi/StoryHistoryRequest.cs` |
| `History` | `src/ShortcutSoftware/Models/History.cs` |
| `StoryHistoryError` | `src/ShortcutSoftware/Errors/StoryHistoryError.cs` |

### UnlinkCommentThreadFromSlack

- **Auth**: `options.ApiToken`
- **Signature**: `UnlinkCommentThreadFromSlack(UnlinkCommentThreadFromSlackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `CommentPublicId`
- **Returns**: `ApiV3StoriesCommentsUnlinkFromSlackResponse`
- **Error**: `ApiException<UnlinkCommentThreadFromSlackError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnlinkCommentThreadFromSlackRequest` | `src/ShortcutSoftware/Requests/StoriesApi/UnlinkCommentThreadFromSlackRequest.cs` |
| `ApiV3StoriesCommentsUnlinkFromSlackResponse` | `src/ShortcutSoftware/Models/ApiV3StoriesCommentsUnlinkFromSlackResponse.cs` |
| `UnlinkCommentThreadFromSlackError` | `src/ShortcutSoftware/Errors/UnlinkCommentThreadFromSlackError.cs` |

### UpdateMultipleStories

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateMultipleStories(UpdateMultipleStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyList<StorySlim>`
- **Error**: `ApiException<UpdateMultipleStoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMultipleStoriesRequest` | `src/ShortcutSoftware/Requests/StoriesApi/UpdateMultipleStoriesRequest.cs` |
| `UpdateStories` | `src/ShortcutSoftware/Models/UpdateStories.cs` |
| `StorySlim` | `src/ShortcutSoftware/Models/StorySlim.cs` |
| `UpdateMultipleStoriesError` | `src/ShortcutSoftware/Errors/UpdateMultipleStoriesError.cs` |

### UpdateStory

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateStory(UpdateStoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `Body`
- **Returns**: `ApiV3StoriesResponse`
- **Error**: `ApiException<UpdateStoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStoryRequest` | `src/ShortcutSoftware/Requests/StoriesApi/UpdateStoryRequest.cs` |
| `UpdateStory` | `src/ShortcutSoftware/Models/UpdateStory.cs` |
| `ApiV3StoriesResponse` | `src/ShortcutSoftware/Models/ApiV3StoriesResponse.cs` |
| `UpdateStoryError` | `src/ShortcutSoftware/Errors/UpdateStoryError.cs` |

### UpdateStoryComment

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateStoryComment(UpdateStoryCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `CommentPublicId`, `Body`
- **Returns**: `ApiV3StoriesCommentsResponse`
- **Error**: `ApiException<UpdateStoryCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStoryCommentRequest` | `src/ShortcutSoftware/Requests/StoriesApi/UpdateStoryCommentRequest.cs` |
| `UpdateStoryComment` | `src/ShortcutSoftware/Models/UpdateStoryComment.cs` |
| `ApiV3StoriesCommentsResponse` | `src/ShortcutSoftware/Models/ApiV3StoriesCommentsResponse.cs` |
| `UpdateStoryCommentError` | `src/ShortcutSoftware/Errors/UpdateStoryCommentError.cs` |

### UpdateTask

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateTask(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryPublicId`, `TaskPublicId`, `Body`
- **Returns**: `ApiV3StoriesTasksResponse`
- **Error**: `ApiException<UpdateTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTaskRequest` | `src/ShortcutSoftware/Requests/StoriesApi/UpdateTaskRequest.cs` |
| `UpdateTask` | `src/ShortcutSoftware/Models/UpdateTask.cs` |
| `ApiV3StoriesTasksResponse` | `src/ShortcutSoftware/Models/ApiV3StoriesTasksResponse.cs` |
| `UpdateTaskError` | `src/ShortcutSoftware/Errors/UpdateTaskError.cs` |

