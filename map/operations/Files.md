<!-- Generated file — do not edit; regenerated with the SDK. -->

# Files — operations

Accessor: `client.Files` · Source: `src/ShortcutSoftware/Api/Files.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteFile

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteFile(DeleteFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FilePublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFileRequest` | `src/ShortcutSoftware/Requests/Files/DeleteFileRequest.cs` |
| `DeleteFileError` | `src/ShortcutSoftware/Errors/DeleteFileError.cs` |

### GetFile

- **Auth**: `options.ApiToken`
- **Signature**: `GetFile(GetFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FilePublicId`
- **Returns**: `ApiV3FilesResponse`
- **Error**: `ApiException<GetFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFileRequest` | `src/ShortcutSoftware/Requests/Files/GetFileRequest.cs` |
| `ApiV3FilesResponse` | `src/ShortcutSoftware/Models/ApiV3FilesResponse.cs` |
| `GetFileError` | `src/ShortcutSoftware/Errors/GetFileError.cs` |

### ListFiles

- **Auth**: `options.ApiToken`
- **Signature**: `ListFiles(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<UploadedFile>`
- **Error**: `ApiException<ListFilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadedFile` | `src/ShortcutSoftware/Models/UploadedFile.cs` |
| `ListFilesError` | `src/ShortcutSoftware/Errors/ListFilesError.cs` |

### UpdateFile

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateFile(UpdateFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FilePublicId`, `Body`
- **Returns**: `ApiV3FilesResponse`
- **Error**: `ApiException<UpdateFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFileRequest` | `src/ShortcutSoftware/Requests/Files/UpdateFileRequest.cs` |
| `UpdateFile` | `src/ShortcutSoftware/Models/UpdateFile.cs` |
| `ApiV3FilesResponse` | `src/ShortcutSoftware/Models/ApiV3FilesResponse.cs` |
| `UpdateFileError` | `src/ShortcutSoftware/Errors/UpdateFileError.cs` |

### UploadFiles

- **Auth**: `options.ApiToken`
- **Signature**: `UploadFiles(UploadFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `File0`
- **Returns**: `IReadOnlyList<UploadedFile>`
- **Error**: `ApiException<UploadFilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadFilesRequest` | `src/ShortcutSoftware/Requests/Files/UploadFilesRequest.cs` |
| `UploadedFile` | `src/ShortcutSoftware/Models/UploadedFile.cs` |
| `UploadFilesError` | `src/ShortcutSoftware/Errors/UploadFilesError.cs` |

