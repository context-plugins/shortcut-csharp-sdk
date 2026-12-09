<!-- Generated file — do not edit; regenerated with the SDK. -->

# StoryLinks — operations

Accessor: `client.StoryLinks` · Source: `src/ShortcutSoftware/Api/StoryLinks.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStoryLink

- **Auth**: `options.ApiToken`
- **Signature**: `CreateStoryLink(CreateStoryLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3StoryLinksResponse`
- **Error**: `ApiException<CreateStoryLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStoryLinkRequest` | `src/ShortcutSoftware/Requests/StoryLinks/CreateStoryLinkRequest.cs` |
| `CreateStoryLink` | `src/ShortcutSoftware/Models/CreateStoryLink.cs` |
| `ApiV3StoryLinksResponse` | `src/ShortcutSoftware/Models/ApiV3StoryLinksResponse.cs` |
| `CreateStoryLinkError` | `src/ShortcutSoftware/Errors/CreateStoryLinkError.cs` |

### DeleteStoryLink

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteStoryLink(DeleteStoryLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryLinkPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteStoryLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStoryLinkRequest` | `src/ShortcutSoftware/Requests/StoryLinks/DeleteStoryLinkRequest.cs` |
| `DeleteStoryLinkError` | `src/ShortcutSoftware/Errors/DeleteStoryLinkError.cs` |

### GetStoryLink

- **Auth**: `options.ApiToken`
- **Signature**: `GetStoryLink(GetStoryLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryLinkPublicId`
- **Returns**: `ApiV3StoryLinksResponse`
- **Error**: `ApiException<GetStoryLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStoryLinkRequest` | `src/ShortcutSoftware/Requests/StoryLinks/GetStoryLinkRequest.cs` |
| `ApiV3StoryLinksResponse` | `src/ShortcutSoftware/Models/ApiV3StoryLinksResponse.cs` |
| `GetStoryLinkError` | `src/ShortcutSoftware/Errors/GetStoryLinkError.cs` |

### UpdateStoryLink

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateStoryLink(UpdateStoryLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StoryLinkPublicId`, `Body`
- **Returns**: `ApiV3StoryLinksResponse`
- **Error**: `ApiException<UpdateStoryLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStoryLinkRequest` | `src/ShortcutSoftware/Requests/StoryLinks/UpdateStoryLinkRequest.cs` |
| `UpdateStoryLink` | `src/ShortcutSoftware/Models/UpdateStoryLink.cs` |
| `ApiV3StoryLinksResponse` | `src/ShortcutSoftware/Models/ApiV3StoryLinksResponse.cs` |
| `UpdateStoryLinkError` | `src/ShortcutSoftware/Errors/UpdateStoryLinkError.cs` |

