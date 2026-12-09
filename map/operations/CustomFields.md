<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomFields — operations

Accessor: `client.CustomFields` · Source: `src/ShortcutSoftware/Api/CustomFields.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCustomField

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteCustomField(DeleteCustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomFieldPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCustomFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomFieldRequest` | `src/ShortcutSoftware/Requests/CustomFields/DeleteCustomFieldRequest.cs` |
| `DeleteCustomFieldError` | `src/ShortcutSoftware/Errors/DeleteCustomFieldError.cs` |

### GetCustomField

- **Auth**: `options.ApiToken`
- **Signature**: `GetCustomField(GetCustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomFieldPublicId`
- **Returns**: `CustomField`
- **Error**: `ApiException<GetCustomFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCustomFieldRequest` | `src/ShortcutSoftware/Requests/CustomFields/GetCustomFieldRequest.cs` |
| `CustomField` | `src/ShortcutSoftware/Models/CustomField.cs` |
| `GetCustomFieldError` | `src/ShortcutSoftware/Errors/GetCustomFieldError.cs` |

### ListCustomFields

- **Auth**: `options.ApiToken`
- **Signature**: `ListCustomFields(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<CustomField>`
- **Error**: `ApiException<ListCustomFieldsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CustomField` | `src/ShortcutSoftware/Models/CustomField.cs` |
| `ListCustomFieldsError` | `src/ShortcutSoftware/Errors/ListCustomFieldsError.cs` |

### UpdateCustomField

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateCustomField(UpdateCustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomFieldPublicId`, `Body`
- **Returns**: `CustomField`
- **Error**: `ApiException<UpdateCustomFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetApiV3CustomFields409ErrorUpdateCustomField([NotNullWhen(true)] out ApiV3CustomFields409ErrorUpdateCustomField? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCustomFieldRequest` | `src/ShortcutSoftware/Requests/CustomFields/UpdateCustomFieldRequest.cs` |
| `UpdateCustomField` | `src/ShortcutSoftware/Models/UpdateCustomField.cs` |
| `CustomField` | `src/ShortcutSoftware/Models/CustomField.cs` |
| `UpdateCustomFieldError` | `src/ShortcutSoftware/Errors/UpdateCustomFieldError.cs` |
| `ApiV3CustomFields409ErrorUpdateCustomField` | `src/ShortcutSoftware/Models/ApiV3CustomFields409ErrorUpdateCustomField.cs` |

