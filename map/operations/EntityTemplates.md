<!-- Generated file — do not edit; regenerated with the SDK. -->

# EntityTemplates — operations

Accessor: `client.EntityTemplates` · Source: `src/ShortcutSoftware/Api/EntityTemplates.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEntityTemplate

- **Auth**: `options.ApiToken`
- **Signature**: `CreateEntityTemplate(CreateEntityTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3EntityTemplatesResponse`
- **Error**: `ApiException<CreateEntityTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEntityTemplateRequest` | `src/ShortcutSoftware/Requests/EntityTemplates/CreateEntityTemplateRequest.cs` |
| `ApiV3EntityTemplatesRequest` | `src/ShortcutSoftware/Models/ApiV3EntityTemplatesRequest.cs` |
| `ApiV3EntityTemplatesResponse` | `src/ShortcutSoftware/Models/ApiV3EntityTemplatesResponse.cs` |
| `CreateEntityTemplateError` | `src/ShortcutSoftware/Errors/CreateEntityTemplateError.cs` |

### DeleteEntityTemplate

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteEntityTemplate(DeleteEntityTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityTemplatePublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEntityTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEntityTemplateRequest` | `src/ShortcutSoftware/Requests/EntityTemplates/DeleteEntityTemplateRequest.cs` |
| `DeleteEntityTemplateError` | `src/ShortcutSoftware/Errors/DeleteEntityTemplateError.cs` |

### DisableStoryTemplates

- **Auth**: `options.ApiToken`
- **Signature**: `DisableStoryTemplates(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableStoryTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableStoryTemplatesError` | `src/ShortcutSoftware/Errors/DisableStoryTemplatesError.cs` |

### EnableStoryTemplates

- **Auth**: `options.ApiToken`
- **Signature**: `EnableStoryTemplates(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableStoryTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableStoryTemplatesError` | `src/ShortcutSoftware/Errors/EnableStoryTemplatesError.cs` |

### GetEntityTemplate

- **Auth**: `options.ApiToken`
- **Signature**: `GetEntityTemplate(GetEntityTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityTemplatePublicId`
- **Returns**: `ApiV3EntityTemplatesResponse`
- **Error**: `ApiException<GetEntityTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEntityTemplateRequest` | `src/ShortcutSoftware/Requests/EntityTemplates/GetEntityTemplateRequest.cs` |
| `ApiV3EntityTemplatesResponse` | `src/ShortcutSoftware/Models/ApiV3EntityTemplatesResponse.cs` |
| `GetEntityTemplateError` | `src/ShortcutSoftware/Errors/GetEntityTemplateError.cs` |

### ListEntityTemplates

- **Auth**: `options.ApiToken`
- **Signature**: `ListEntityTemplates(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<EntityTemplate>`
- **Error**: `ApiException<ListEntityTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EntityTemplate` | `src/ShortcutSoftware/Models/EntityTemplate.cs` |
| `ListEntityTemplatesError` | `src/ShortcutSoftware/Errors/ListEntityTemplatesError.cs` |

### UpdateEntityTemplate

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateEntityTemplate(UpdateEntityTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityTemplatePublicId`, `Body`
- **Returns**: `ApiV3EntityTemplatesResponse`
- **Error**: `ApiException<UpdateEntityTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEntityTemplateRequest` | `src/ShortcutSoftware/Requests/EntityTemplates/UpdateEntityTemplateRequest.cs` |
| `ApiV3EntityTemplatesRequestUpdateEntityTemplate` | `src/ShortcutSoftware/Models/ApiV3EntityTemplatesRequestUpdateEntityTemplate.cs` |
| `ApiV3EntityTemplatesResponse` | `src/ShortcutSoftware/Models/ApiV3EntityTemplatesResponse.cs` |
| `UpdateEntityTemplateError` | `src/ShortcutSoftware/Errors/UpdateEntityTemplateError.cs` |

