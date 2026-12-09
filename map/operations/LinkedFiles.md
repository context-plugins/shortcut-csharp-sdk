<!-- Generated file — do not edit; regenerated with the SDK. -->

# LinkedFiles — operations

Accessor: `client.LinkedFiles` · Source: `src/ShortcutSoftware/Api/LinkedFiles.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLinkedFile

- **Auth**: `options.ApiToken`
- **Signature**: `CreateLinkedFile(CreateLinkedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3LinkedFilesResponse`
- **Error**: `ApiException<CreateLinkedFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLinkedFileRequest` | `src/ShortcutSoftware/Requests/LinkedFiles/CreateLinkedFileRequest.cs` |
| `CreateLinkedFile` | `src/ShortcutSoftware/Models/CreateLinkedFile.cs` |
| `ApiV3LinkedFilesResponse` | `src/ShortcutSoftware/Models/ApiV3LinkedFilesResponse.cs` |
| `CreateLinkedFileError` | `src/ShortcutSoftware/Errors/CreateLinkedFileError.cs` |

### DeleteLinkedFile

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteLinkedFile(DeleteLinkedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LinkedFilePublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteLinkedFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLinkedFileRequest` | `src/ShortcutSoftware/Requests/LinkedFiles/DeleteLinkedFileRequest.cs` |
| `DeleteLinkedFileError` | `src/ShortcutSoftware/Errors/DeleteLinkedFileError.cs` |

### GetLinkedFile

- **Auth**: `options.ApiToken`
- **Signature**: `GetLinkedFile(GetLinkedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LinkedFilePublicId`
- **Returns**: `ApiV3LinkedFilesResponse`
- **Error**: `ApiException<GetLinkedFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLinkedFileRequest` | `src/ShortcutSoftware/Requests/LinkedFiles/GetLinkedFileRequest.cs` |
| `ApiV3LinkedFilesResponse` | `src/ShortcutSoftware/Models/ApiV3LinkedFilesResponse.cs` |
| `GetLinkedFileError` | `src/ShortcutSoftware/Errors/GetLinkedFileError.cs` |

### ListLinkedFiles

- **Auth**: `options.ApiToken`
- **Signature**: `ListLinkedFiles(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<LinkedFile>`
- **Error**: `ApiException<ListLinkedFilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LinkedFile` | `src/ShortcutSoftware/Models/LinkedFile.cs` |
| `ListLinkedFilesError` | `src/ShortcutSoftware/Errors/ListLinkedFilesError.cs` |

### UpdateLinkedFile

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateLinkedFile(UpdateLinkedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LinkedFilePublicId`, `Body`
- **Returns**: `ApiV3LinkedFilesResponse`
- **Error**: `ApiException<UpdateLinkedFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLinkedFileRequest` | `src/ShortcutSoftware/Requests/LinkedFiles/UpdateLinkedFileRequest.cs` |
| `UpdateLinkedFile` | `src/ShortcutSoftware/Models/UpdateLinkedFile.cs` |
| `ApiV3LinkedFilesResponse` | `src/ShortcutSoftware/Models/ApiV3LinkedFilesResponse.cs` |
| `UpdateLinkedFileError` | `src/ShortcutSoftware/Errors/UpdateLinkedFileError.cs` |

