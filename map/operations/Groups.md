<!-- Generated file — do not edit; regenerated with the SDK. -->

# Groups — operations

Accessor: `client.Groups` · Source: `src/ShortcutSoftware/Api/Groups.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGroup

- **Auth**: `options.ApiToken`
- **Signature**: `CreateGroup(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3GroupsResponse`
- **Error**: `ApiException<CreateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetUnusableEntitlementError([NotNullWhen(true)] out UnusableEntitlementError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGroupRequest` | `src/ShortcutSoftware/Requests/Groups/CreateGroupRequest.cs` |
| `CreateGroup` | `src/ShortcutSoftware/Models/CreateGroup.cs` |
| `ApiV3GroupsResponse` | `src/ShortcutSoftware/Models/ApiV3GroupsResponse.cs` |
| `CreateGroupError` | `src/ShortcutSoftware/Errors/CreateGroupError.cs` |
| `UnusableEntitlementError` | `src/ShortcutSoftware/Models/UnusableEntitlementError.cs` |

### GetGroup

- **Auth**: `options.ApiToken`
- **Signature**: `GetGroup(GetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupPublicId`
- **Returns**: `ApiV3GroupsResponse`
- **Error**: `ApiException<GetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupRequest` | `src/ShortcutSoftware/Requests/Groups/GetGroupRequest.cs` |
| `ApiV3GroupsResponse` | `src/ShortcutSoftware/Models/ApiV3GroupsResponse.cs` |
| `GetGroupError` | `src/ShortcutSoftware/Errors/GetGroupError.cs` |

### ListGroupStories

- **Auth**: `options.ApiToken`
- **Signature**: `ListGroupStories(ListGroupStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupPublicId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<StorySlim>`
- **Error**: `ApiException<ListGroupStoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupStoriesRequest` | `src/ShortcutSoftware/Requests/Groups/ListGroupStoriesRequest.cs` |
| `StorySlim` | `src/ShortcutSoftware/Models/StorySlim.cs` |
| `ListGroupStoriesError` | `src/ShortcutSoftware/Errors/ListGroupStoriesError.cs` |

### ListGroups

- **Auth**: `options.ApiToken`
- **Signature**: `ListGroups(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `archived` ← `Archived`
- **Returns**: `IReadOnlyList<Group>`
- **Error**: `ApiException<ListGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupsRequest` | `src/ShortcutSoftware/Requests/Groups/ListGroupsRequest.cs` |
| `Group` | `src/ShortcutSoftware/Models/Group.cs` |
| `ListGroupsError` | `src/ShortcutSoftware/Errors/ListGroupsError.cs` |

### UpdateGroup

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateGroup(UpdateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupPublicId`, `Body`
- **Returns**: `ApiV3GroupsResponse`
- **Error**: `ApiException<UpdateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetUnusableEntitlementError([NotNullWhen(true)] out UnusableEntitlementError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGroupRequest` | `src/ShortcutSoftware/Requests/Groups/UpdateGroupRequest.cs` |
| `UpdateGroup` | `src/ShortcutSoftware/Models/UpdateGroup.cs` |
| `ApiV3GroupsResponse` | `src/ShortcutSoftware/Models/ApiV3GroupsResponse.cs` |
| `UpdateGroupError` | `src/ShortcutSoftware/Errors/UpdateGroupError.cs` |
| `UnusableEntitlementError` | `src/ShortcutSoftware/Models/UnusableEntitlementError.cs` |

