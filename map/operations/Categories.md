<!-- Generated file — do not edit; regenerated with the SDK. -->

# Categories — operations

Accessor: `client.Categories` · Source: `src/ShortcutSoftware/Api/Categories.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCategory

- **Auth**: `options.ApiToken`
- **Signature**: `CreateCategory(CreateCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ApiV3CategoriesResponse`
- **Error**: `ApiException<CreateCategoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCategoryRequest` | `src/ShortcutSoftware/Requests/Categories/CreateCategoryRequest.cs` |
| `CreateCategory` | `src/ShortcutSoftware/Models/CreateCategory.cs` |
| `ApiV3CategoriesResponse` | `src/ShortcutSoftware/Models/ApiV3CategoriesResponse.cs` |
| `CreateCategoryError` | `src/ShortcutSoftware/Errors/CreateCategoryError.cs` |

### DeleteCategory

- **Auth**: `options.ApiToken`
- **Signature**: `DeleteCategory(DeleteCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CategoryPublicId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCategoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCategoryRequest` | `src/ShortcutSoftware/Requests/Categories/DeleteCategoryRequest.cs` |
| `DeleteCategoryError` | `src/ShortcutSoftware/Errors/DeleteCategoryError.cs` |

### GetCategory

- **Auth**: `options.ApiToken`
- **Signature**: `GetCategory(GetCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CategoryPublicId`
- **Returns**: `ApiV3CategoriesResponse`
- **Error**: `ApiException<GetCategoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCategoryRequest` | `src/ShortcutSoftware/Requests/Categories/GetCategoryRequest.cs` |
| `ApiV3CategoriesResponse` | `src/ShortcutSoftware/Models/ApiV3CategoriesResponse.cs` |
| `GetCategoryError` | `src/ShortcutSoftware/Errors/GetCategoryError.cs` |

### ListCategories

- **Auth**: `options.ApiToken`
- **Signature**: `ListCategories(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Category>`
- **Error**: `ApiException<ListCategoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Category` | `src/ShortcutSoftware/Models/Category.cs` |
| `ListCategoriesError` | `src/ShortcutSoftware/Errors/ListCategoriesError.cs` |

### ListCategoryMilestones

- **Auth**: `options.ApiToken`
- **Signature**: `ListCategoryMilestones(ListCategoryMilestonesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CategoryPublicId`
- **Returns**: `IReadOnlyList<Milestone>`
- **Error**: `ApiException<ListCategoryMilestonesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCategoryMilestonesRequest` | `src/ShortcutSoftware/Requests/Categories/ListCategoryMilestonesRequest.cs` |
| `Milestone` | `src/ShortcutSoftware/Models/Milestone.cs` |
| `ListCategoryMilestonesError` | `src/ShortcutSoftware/Errors/ListCategoryMilestonesError.cs` |

### ListCategoryObjectives

- **Auth**: `options.ApiToken`
- **Signature**: `ListCategoryObjectives(ListCategoryObjectivesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CategoryPublicId`
- **Returns**: `IReadOnlyList<Milestone>`
- **Error**: `ApiException<ListCategoryObjectivesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCategoryObjectivesRequest` | `src/ShortcutSoftware/Requests/Categories/ListCategoryObjectivesRequest.cs` |
| `Milestone` | `src/ShortcutSoftware/Models/Milestone.cs` |
| `ListCategoryObjectivesError` | `src/ShortcutSoftware/Errors/ListCategoryObjectivesError.cs` |

### UpdateCategory

- **Auth**: `options.ApiToken`
- **Signature**: `UpdateCategory(UpdateCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CategoryPublicId`, `Body`
- **Returns**: `ApiV3CategoriesResponse`
- **Error**: `ApiException<UpdateCategoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCategoryRequest` | `src/ShortcutSoftware/Requests/Categories/UpdateCategoryRequest.cs` |
| `UpdateCategory` | `src/ShortcutSoftware/Models/UpdateCategory.cs` |
| `ApiV3CategoriesResponse` | `src/ShortcutSoftware/Models/ApiV3CategoriesResponse.cs` |
| `UpdateCategoryError` | `src/ShortcutSoftware/Errors/UpdateCategoryError.cs` |

