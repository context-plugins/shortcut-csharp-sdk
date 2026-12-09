<!-- Generated file — do not edit; regenerated with the SDK. -->

# Projects — operations

Accessor: `client.Projects` · Source: `src/ShortcutSoftware/Api/Projects.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProject

- **Auth**: `options.ApiToken`
- **Signature**: `CreateProject(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3ProjectsResponse`
- **Error**: `ApiException<CreateProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProjectRequest` | `src/ShortcutSoftware/Requests/Projects/CreateProjectRequest.cs` |
| `CreateProject` | `src/ShortcutSoftware/Models/CreateProject.cs` |
| `ApiV3ProjectsResponse` | `src/ShortcutSoftware/Models/ApiV3ProjectsResponse.cs` |
| `CreateProjectError` | `src/ShortcutSoftware/Errors/CreateProjectError.cs` |

### DeleteProject

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteProject(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProjectRequest` | `src/ShortcutSoftware/Requests/Projects/DeleteProjectRequest.cs` |
| `DeleteProjectError` | `src/ShortcutSoftware/Errors/DeleteProjectError.cs` |

### GetProject

- **Auth**: `options.ApiToken`
- **Signature**: `GetProject(GetProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectPublicId`
- **Returns**: `ApiV3ProjectsResponse`
- **Error**: `ApiException<GetProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProjectRequest` | `src/ShortcutSoftware/Requests/Projects/GetProjectRequest.cs` |
| `ApiV3ProjectsResponse` | `src/ShortcutSoftware/Models/ApiV3ProjectsResponse.cs` |
| `GetProjectError` | `src/ShortcutSoftware/Errors/GetProjectError.cs` |

### ListProjects

- **Auth**: `options.ApiToken`
- **Signature**: `ListProjects(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Project>`
- **Error**: `ApiException<ListProjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Project` | `src/ShortcutSoftware/Models/Project.cs` |
| `ListProjectsError` | `src/ShortcutSoftware/Errors/ListProjectsError.cs` |

### ListStories

- **Auth**: `options.ApiToken`
- **Signature**: `ListStories(ListStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectPublicId`
- **Query params (wire ← C#)**: `includes_description` ← `IncludesDescription`
- **Returns**: `IReadOnlyList<StorySlim>`
- **Error**: `ApiException<ListStoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStoriesRequest` | `src/ShortcutSoftware/Requests/Projects/ListStoriesRequest.cs` |
| `StorySlim` | `src/ShortcutSoftware/Models/StorySlim.cs` |
| `ListStoriesError` | `src/ShortcutSoftware/Errors/ListStoriesError.cs` |

### UpdateProject

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateProject(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectPublicId`, `Body`
- **Returns**: `ApiV3ProjectsResponse`
- **Error**: `ApiException<UpdateProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProjectRequest` | `src/ShortcutSoftware/Requests/Projects/UpdateProjectRequest.cs` |
| `UpdateProject` | `src/ShortcutSoftware/Models/UpdateProject.cs` |
| `ApiV3ProjectsResponse` | `src/ShortcutSoftware/Models/ApiV3ProjectsResponse.cs` |
| `UpdateProjectError` | `src/ShortcutSoftware/Errors/UpdateProjectError.cs` |

