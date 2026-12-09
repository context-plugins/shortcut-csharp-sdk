<!-- Generated file — do not edit; regenerated with the SDK. -->

# Documents — operations

Accessor: `client.Documents` · Source: `src/ShortcutSoftware/Api/Documents.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDoc

- **Auth**: `options.ApiToken`
- **Signature**: `CreateDoc(CreateDocRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DocSlim`
- **Error**: `ApiException<CreateDocError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetDisabledFeatureError([NotNullWhen(true)] out DisabledFeatureError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDocRequest` | `src/ShortcutSoftware/Requests/Documents/CreateDocRequest.cs` |
| `CreateDoc` | `src/ShortcutSoftware/Models/CreateDoc.cs` |
| `DocSlim` | `src/ShortcutSoftware/Models/DocSlim.cs` |
| `CreateDocError` | `src/ShortcutSoftware/Errors/CreateDocError.cs` |
| `DisabledFeatureError` | `src/ShortcutSoftware/Models/DisabledFeatureError.cs` |

### DeleteDoc

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteDoc(DeleteDocRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DocPublicId`, `ContentType`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteDocError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetDisabledFeatureError([NotNullWhen(true)] out DisabledFeatureError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDocRequest` | `src/ShortcutSoftware/Requests/Documents/DeleteDocRequest.cs` |
| `ContentType` | `src/ShortcutSoftware/Models/Enums/ContentType.cs` |
| `DeleteDocError` | `src/ShortcutSoftware/Errors/DeleteDocError.cs` |
| `DisabledFeatureError` | `src/ShortcutSoftware/Models/DisabledFeatureError.cs` |

### GetDoc

- **Auth**: `options.ApiToken`
- **Signature**: `GetDoc(GetDocRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DocPublicId`
- **Query params (wire ← C#)**: `content_format` ← `ContentFormat`
- **Returns**: `Doc`
- **Error**: `ApiException<GetDocError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetDisabledFeatureError([NotNullWhen(true)] out DisabledFeatureError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDocRequest` | `src/ShortcutSoftware/Requests/Documents/GetDocRequest.cs` |
| `ContentFormat` | `src/ShortcutSoftware/Models/Enums/ContentFormat.cs` |
| `Doc` | `src/ShortcutSoftware/Models/Doc.cs` |
| `GetDocError` | `src/ShortcutSoftware/Errors/GetDocError.cs` |
| `DisabledFeatureError` | `src/ShortcutSoftware/Models/DisabledFeatureError.cs` |

### LinkDocumentToEpic

- **Auth**: `options.ApiToken`
- **Signature**: `LinkDocumentToEpic(LinkDocumentToEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DocPublicId`, `EpicPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<LinkDocumentToEpicError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetDisabledFeatureError([NotNullWhen(true)] out DisabledFeatureError? value)` [403] · `TryGetUnprocessableError([NotNullWhen(true)] out UnprocessableError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LinkDocumentToEpicRequest` | `src/ShortcutSoftware/Requests/Documents/LinkDocumentToEpicRequest.cs` |
| `LinkDocumentToEpicError` | `src/ShortcutSoftware/Errors/LinkDocumentToEpicError.cs` |
| `DisabledFeatureError` | `src/ShortcutSoftware/Models/DisabledFeatureError.cs` |
| `UnprocessableError` | `src/ShortcutSoftware/Models/UnprocessableError.cs` |

### ListDocs

- **Auth**: `options.ApiToken`
- **Signature**: `ListDocs(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<DocSlim>`
- **Error**: `ApiException<ListDocsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetDisabledFeatureError([NotNullWhen(true)] out DisabledFeatureError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocSlim` | `src/ShortcutSoftware/Models/DocSlim.cs` |
| `ListDocsError` | `src/ShortcutSoftware/Errors/ListDocsError.cs` |
| `DisabledFeatureError` | `src/ShortcutSoftware/Models/DisabledFeatureError.cs` |

### ListDocumentEpics

- **Auth**: `options.ApiToken`
- **Signature**: `ListDocumentEpics(ListDocumentEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DocPublicId`
- **Returns**: `IReadOnlyList<EpicSlim>`
- **Error**: `ApiException<ListDocumentEpicsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetDisabledFeatureError([NotNullWhen(true)] out DisabledFeatureError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDocumentEpicsRequest` | `src/ShortcutSoftware/Requests/Documents/ListDocumentEpicsRequest.cs` |
| `EpicSlim` | `src/ShortcutSoftware/Models/EpicSlim.cs` |
| `ListDocumentEpicsError` | `src/ShortcutSoftware/Errors/ListDocumentEpicsError.cs` |
| `DisabledFeatureError` | `src/ShortcutSoftware/Models/DisabledFeatureError.cs` |

### UnlinkDocumentFromEpic

- **Auth**: `options.ApiToken`
- **Signature**: `UnlinkDocumentFromEpic(UnlinkDocumentFromEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DocPublicId`, `EpicPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UnlinkDocumentFromEpicError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetDisabledFeatureError([NotNullWhen(true)] out DisabledFeatureError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnlinkDocumentFromEpicRequest` | `src/ShortcutSoftware/Requests/Documents/UnlinkDocumentFromEpicRequest.cs` |
| `UnlinkDocumentFromEpicError` | `src/ShortcutSoftware/Errors/UnlinkDocumentFromEpicError.cs` |
| `DisabledFeatureError` | `src/ShortcutSoftware/Models/DisabledFeatureError.cs` |

### UpdateDoc

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateDoc(UpdateDocRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DocPublicId`, `Body`
- **Returns**: `Doc`
- **Error**: `ApiException<UpdateDocError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetDisabledFeatureError([NotNullWhen(true)] out DisabledFeatureError? value)` [403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDocRequest` | `src/ShortcutSoftware/Requests/Documents/UpdateDocRequest.cs` |
| `UpdateDoc` | `src/ShortcutSoftware/Models/UpdateDoc.cs` |
| `Doc` | `src/ShortcutSoftware/Models/Doc.cs` |
| `UpdateDocError` | `src/ShortcutSoftware/Errors/UpdateDocError.cs` |
| `DisabledFeatureError` | `src/ShortcutSoftware/Models/DisabledFeatureError.cs` |

