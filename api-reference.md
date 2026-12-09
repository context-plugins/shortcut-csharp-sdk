# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [ShortcutSoftwareClient](src/ShortcutSoftware/ShortcutSoftwareClient.cs)

## Categories

> Source: [Categories](src/ShortcutSoftware/Api/Categories.cs)

<details>
<summary><code>Task&lt;ApiV3CategoriesResponse&gt; CreateCategory(CreateCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Category allows you to create a new Category in Shortcut.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Categories.CreateCategory(new CreateCategoryRequest
    {
        Body = new CreateCategory { Name = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3CategoriesResponse
}
catch (ApiException<CreateCategoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCategoryRequest](src/ShortcutSoftware/Requests/Categories/CreateCategoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3CategoriesResponse](src/ShortcutSoftware/Models/ApiV3CategoriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateCategoryError](src/ShortcutSoftware/Errors/CreateCategoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCategory(DeleteCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete Category can be used to delete any Category.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Categories.DeleteCategory(new DeleteCategoryRequest { CategoryPublicId = 1L });
}
catch (ApiException<DeleteCategoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCategoryRequest](src/ShortcutSoftware/Requests/Categories/DeleteCategoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteCategoryError](src/ShortcutSoftware/Errors/DeleteCategoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3CategoriesResponse&gt; GetCategory(GetCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Category returns information about the selected Category.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Categories.GetCategory(new GetCategoryRequest { CategoryPublicId = 1L });
    // TODO: Handle 'response' of type ApiV3CategoriesResponse
}
catch (ApiException<GetCategoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCategoryRequest](src/ShortcutSoftware/Requests/Categories/GetCategoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3CategoriesResponse](src/ShortcutSoftware/Models/ApiV3CategoriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetCategoryError](src/ShortcutSoftware/Errors/GetCategoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Category&gt;&gt; ListCategories(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Categories returns a list of all Categories and their attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Categories.ListCategories();
    // TODO: Handle 'response' of type IReadOnlyList<Category>
}
catch (ApiException<ListCategoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Category](src/ShortcutSoftware/Models/Category.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListCategoriesError](src/ShortcutSoftware/Errors/ListCategoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Milestone&gt;&gt; ListCategoryMilestones(ListCategoryMilestonesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Category Milestones returns a list of all Milestones with the Category.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Categories.ListCategoryMilestones(new ListCategoryMilestonesRequest
    {
        CategoryPublicId = 1L,
    });
    // TODO: Handle 'response' of type IReadOnlyList<Milestone>
}
catch (ApiException<ListCategoryMilestonesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCategoryMilestonesRequest](src/ShortcutSoftware/Requests/Categories/ListCategoryMilestonesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Milestone](src/ShortcutSoftware/Models/Milestone.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListCategoryMilestonesError](src/ShortcutSoftware/Errors/ListCategoryMilestonesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Milestone&gt;&gt; ListCategoryObjectives(ListCategoryObjectivesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all Objectives with the Category.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Categories.ListCategoryObjectives(new ListCategoryObjectivesRequest
    {
        CategoryPublicId = 1L,
    });
    // TODO: Handle 'response' of type IReadOnlyList<Milestone>
}
catch (ApiException<ListCategoryObjectivesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCategoryObjectivesRequest](src/ShortcutSoftware/Requests/Categories/ListCategoryObjectivesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Milestone](src/ShortcutSoftware/Models/Milestone.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListCategoryObjectivesError](src/ShortcutSoftware/Errors/ListCategoryObjectivesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3CategoriesResponse&gt; UpdateCategory(UpdateCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Category allows you to replace a Category name with another name. If you try to name a Category something that already exists, you will receive a 422 response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Categories.UpdateCategory(new UpdateCategoryRequest
    {
        CategoryPublicId = 1L,
        Body = new UpdateCategory(),
    });
    // TODO: Handle 'response' of type ApiV3CategoriesResponse
}
catch (ApiException<UpdateCategoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCategoryRequest](src/ShortcutSoftware/Requests/Categories/UpdateCategoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3CategoriesResponse](src/ShortcutSoftware/Models/ApiV3CategoriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateCategoryError](src/ShortcutSoftware/Errors/UpdateCategoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomFields

> Source: [CustomFields](src/ShortcutSoftware/Api/CustomFields.cs)

<details>
<summary><code>Task DeleteCustomField(DeleteCustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CustomFields.DeleteCustomField(new DeleteCustomFieldRequest
    {
        CustomFieldPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteCustomFieldError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomFieldRequest](src/ShortcutSoftware/Requests/CustomFields/DeleteCustomFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomFieldError](src/ShortcutSoftware/Errors/DeleteCustomFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomField&gt; GetCustomField(GetCustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomFields.GetCustomField(new GetCustomFieldRequest
    {
        CustomFieldPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type CustomField
}
catch (ApiException<GetCustomFieldError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCustomFieldRequest](src/ShortcutSoftware/Requests/CustomFields/GetCustomFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomField](src/ShortcutSoftware/Models/CustomField.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetCustomFieldError](src/ShortcutSoftware/Errors/GetCustomFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;CustomField&gt;&gt; ListCustomFields(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomFields.ListCustomFields();
    // TODO: Handle 'response' of type IReadOnlyList<CustomField>
}
catch (ApiException<ListCustomFieldsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[CustomField](src/ShortcutSoftware/Models/CustomField.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListCustomFieldsError](src/ShortcutSoftware/Errors/ListCustomFieldsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomField&gt; UpdateCustomField(UpdateCustomFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Custom Field can be used to update the definition of a Custom Field. The order of items in the 'values' collection is interpreted to be their ascending sort order.To delete an existing enum value, simply omit it from the 'values' collection. New enum values may be created inline by including an object in the 'values' collection having a 'value' entry with no 'id' (eg. {'value': 'myNewValue', 'color_key': 'green'}).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomFields.UpdateCustomField(new UpdateCustomFieldRequest
    {
        CustomFieldPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateCustomField(),
    });
    // TODO: Handle 'response' of type CustomField
}
catch (ApiException<UpdateCustomFieldError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCustomFieldRequest](src/ShortcutSoftware/Requests/CustomFields/UpdateCustomFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomField](src/ShortcutSoftware/Models/CustomField.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateCustomFieldError](src/ShortcutSoftware/Errors/UpdateCustomFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Documents

> Source: [Documents](src/ShortcutSoftware/Api/Documents.cs)

<details>
<summary><code>Task&lt;DocSlim&gt; CreateDoc(CreateDocRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Doc. Supports markdown or HTML input via content_format parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.CreateDoc(new CreateDocRequest
    {
        Body = new CreateDoc { Title = "some example string", Content = "some example string" },
    });
    // TODO: Handle 'response' of type DocSlim
}
catch (ApiException<CreateDocError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDocRequest](src/ShortcutSoftware/Requests/Documents/CreateDocRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DocSlim](src/ShortcutSoftware/Models/DocSlim.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateDocError](src/ShortcutSoftware/Errors/CreateDocError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDoc(DeleteDocRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes a Doc and its associated data. Requires admin access to the doc. When a document is deleted, connected clients will be notified via SSE events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Documents.DeleteDoc(new DeleteDocRequest
    {
        DocPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ContentType = ContentType.ApplicationJson,
    });
}
catch (ApiException<DeleteDocError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDocRequest](src/ShortcutSoftware/Requests/Documents/DeleteDocRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteDocError](src/ShortcutSoftware/Errors/DeleteDocError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Doc&gt; GetDoc(GetDocRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Doc by its public ID with content. Use content_format=html query parameter to include HTML content.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.GetDoc(new GetDocRequest
    {
        DocPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type Doc
}
catch (ApiException<GetDocError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDocRequest](src/ShortcutSoftware/Requests/Documents/GetDocRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Doc](src/ShortcutSoftware/Models/Doc.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetDocError](src/ShortcutSoftware/Errors/GetDocError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task LinkDocumentToEpic(LinkDocumentToEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a relationship between a Document and an Epic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Documents.LinkDocumentToEpic(new LinkDocumentToEpicRequest
    {
        DocPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        EpicPublicId = 1L,
    });
}
catch (ApiException<LinkDocumentToEpicError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LinkDocumentToEpicRequest](src/ShortcutSoftware/Requests/Documents/LinkDocumentToEpicRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[LinkDocumentToEpicError](src/ShortcutSoftware/Errors/LinkDocumentToEpicError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;DocSlim&gt;&gt; ListDocs(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Docs returns a list of Doc that the current user can read.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.ListDocs();
    // TODO: Handle 'response' of type IReadOnlyList<DocSlim>
}
catch (ApiException<ListDocsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[DocSlim](src/ShortcutSoftware/Models/DocSlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListDocsError](src/ShortcutSoftware/Errors/ListDocsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;EpicSlim&gt;&gt; ListDocumentEpics(ListDocumentEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of all Epics related to this Document.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.ListDocumentEpics(new ListDocumentEpicsRequest
    {
        DocPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type IReadOnlyList<EpicSlim>
}
catch (ApiException<ListDocumentEpicsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDocumentEpicsRequest](src/ShortcutSoftware/Requests/Documents/ListDocumentEpicsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[EpicSlim](src/ShortcutSoftware/Models/EpicSlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListDocumentEpicsError](src/ShortcutSoftware/Errors/ListDocumentEpicsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnlinkDocumentFromEpic(UnlinkDocumentFromEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove a relationship between a Document and an Epic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Documents.UnlinkDocumentFromEpic(new UnlinkDocumentFromEpicRequest
    {
        DocPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        EpicPublicId = 1L,
    });
}
catch (ApiException<UnlinkDocumentFromEpicError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnlinkDocumentFromEpicRequest](src/ShortcutSoftware/Requests/Documents/UnlinkDocumentFromEpicRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UnlinkDocumentFromEpicError](src/ShortcutSoftware/Errors/UnlinkDocumentFromEpicError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Doc&gt; UpdateDoc(UpdateDocRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Doc's title and/or content. Supports markdown or HTML input via content_format parameter. When a document is updated: (1) For Tiptap-migrated docs, SSE events notify connected Tiptap clients to refresh. (2) For non-migrated docs, CKEditor cache is flushed and SSE events notify connected CKEditor users.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.UpdateDoc(new UpdateDocRequest
    {
        DocPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateDoc(),
    });
    // TODO: Handle 'response' of type Doc
}
catch (ApiException<UpdateDocError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDocRequest](src/ShortcutSoftware/Requests/Documents/UpdateDocRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Doc](src/ShortcutSoftware/Models/Doc.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateDocError](src/ShortcutSoftware/Errors/UpdateDocError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EntityTemplates

> Source: [EntityTemplates](src/ShortcutSoftware/Api/EntityTemplates.cs)

<details>
<summary><code>Task&lt;ApiV3EntityTemplatesResponse&gt; CreateEntityTemplate(CreateEntityTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new entity template for the Workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EntityTemplates.CreateEntityTemplate(new CreateEntityTemplateRequest
    {
        Body = new ApiV3EntityTemplatesRequest
        {
            Name = "some example string",
            StoryContents = new StoryContentsWithFileIdsWithNonNullableProjectId(),
        },
    });
    // TODO: Handle 'response' of type ApiV3EntityTemplatesResponse
}
catch (ApiException<CreateEntityTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEntityTemplateRequest](src/ShortcutSoftware/Requests/EntityTemplates/CreateEntityTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EntityTemplatesResponse](src/ShortcutSoftware/Models/ApiV3EntityTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateEntityTemplateError](src/ShortcutSoftware/Errors/CreateEntityTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEntityTemplate(DeleteEntityTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EntityTemplates.DeleteEntityTemplate(new DeleteEntityTemplateRequest
    {
        EntityTemplatePublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<DeleteEntityTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEntityTemplateRequest](src/ShortcutSoftware/Requests/EntityTemplates/DeleteEntityTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteEntityTemplateError](src/ShortcutSoftware/Errors/DeleteEntityTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableStoryTemplates(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the Story Template feature for the Workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EntityTemplates.DisableStoryTemplates();
}
catch (ApiException<DisableStoryTemplatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DisableStoryTemplatesError](src/ShortcutSoftware/Errors/DisableStoryTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableStoryTemplates(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the Story Template feature for the Workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EntityTemplates.EnableStoryTemplates();
}
catch (ApiException<EnableStoryTemplatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[EnableStoryTemplatesError](src/ShortcutSoftware/Errors/EnableStoryTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3EntityTemplatesResponse&gt; GetEntityTemplate(GetEntityTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Entity Template returns information about a given entity template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EntityTemplates.GetEntityTemplate(new GetEntityTemplateRequest
    {
        EntityTemplatePublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV3EntityTemplatesResponse
}
catch (ApiException<GetEntityTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEntityTemplateRequest](src/ShortcutSoftware/Requests/EntityTemplates/GetEntityTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EntityTemplatesResponse](src/ShortcutSoftware/Models/ApiV3EntityTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetEntityTemplateError](src/ShortcutSoftware/Errors/GetEntityTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;EntityTemplate&gt;&gt; ListEntityTemplates(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the entity templates for the Workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EntityTemplates.ListEntityTemplates();
    // TODO: Handle 'response' of type IReadOnlyList<EntityTemplate>
}
catch (ApiException<ListEntityTemplatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[EntityTemplate](src/ShortcutSoftware/Models/EntityTemplate.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListEntityTemplatesError](src/ShortcutSoftware/Errors/ListEntityTemplatesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3EntityTemplatesResponse&gt; UpdateEntityTemplate(UpdateEntityTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an entity template's name or its contents.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EntityTemplates.UpdateEntityTemplate(new UpdateEntityTemplateRequest
    {
        EntityTemplatePublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new ApiV3EntityTemplatesRequestUpdateEntityTemplate(),
    });
    // TODO: Handle 'response' of type ApiV3EntityTemplatesResponse
}
catch (ApiException<UpdateEntityTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEntityTemplateRequest](src/ShortcutSoftware/Requests/EntityTemplates/UpdateEntityTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EntityTemplatesResponse](src/ShortcutSoftware/Models/ApiV3EntityTemplatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateEntityTemplateError](src/ShortcutSoftware/Errors/UpdateEntityTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EpicWorkflowApi

> Source: [EpicWorkflowApi](src/ShortcutSoftware/Api/EpicWorkflowApi.cs)

<details>
<summary><code>Task&lt;ApiV3EpicWorkflowResponse&gt; GetEpicWorkflow(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the Epic Workflow for the Workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicWorkflowApi.GetEpicWorkflow();
    // TODO: Handle 'response' of type ApiV3EpicWorkflowResponse
}
catch (ApiException<GetEpicWorkflowError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EpicWorkflowResponse](src/ShortcutSoftware/Models/ApiV3EpicWorkflowResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetEpicWorkflowError](src/ShortcutSoftware/Errors/GetEpicWorkflowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EpicsApi

> Source: [EpicsApi](src/ShortcutSoftware/Api/EpicsApi.cs)

<details>
<summary><code>Task&lt;ApiV3EpicsResponse&gt; CreateEpic(CreateEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Epic allows you to create a new Epic in Shortcut.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.CreateEpic(new CreateEpicRequest
    {
        Body = new CreateEpic { Name = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3EpicsResponse
}
catch (ApiException<CreateEpicError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEpicRequest](src/ShortcutSoftware/Requests/EpicsApi/CreateEpicRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EpicsResponse](src/ShortcutSoftware/Models/ApiV3EpicsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateEpicError](src/ShortcutSoftware/Errors/CreateEpicError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3EpicsCommentsResponse&gt; CreateEpicComment(CreateEpicCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint allows you to create a threaded Comment on an Epic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.CreateEpicComment(new CreateEpicCommentRequest
    {
        EpicPublicId = 1L,
        Body = new CreateEpicComment { Text = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3EpicsCommentsResponse
}
catch (ApiException<CreateEpicCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEpicCommentRequest](src/ShortcutSoftware/Requests/EpicsApi/CreateEpicCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EpicsCommentsResponse](src/ShortcutSoftware/Models/ApiV3EpicsCommentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateEpicCommentError](src/ShortcutSoftware/Errors/CreateEpicCommentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3EpicsCommentsResponse&gt; CreateEpicCommentComment(CreateEpicCommentCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint allows you to create a nested Comment reply to an existing Epic Comment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.CreateEpicCommentComment(new CreateEpicCommentCommentRequest
    {
        EpicPublicId = 1L,
        CommentPublicId = 1L,
        Body = new CreateCommentComment { Text = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3EpicsCommentsResponse
}
catch (ApiException<CreateEpicCommentCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEpicCommentCommentRequest](src/ShortcutSoftware/Requests/EpicsApi/CreateEpicCommentCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EpicsCommentsResponse](src/ShortcutSoftware/Models/ApiV3EpicsCommentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateEpicCommentCommentError](src/ShortcutSoftware/Errors/CreateEpicCommentCommentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3EpicsHealthResponse&gt; CreateEpicHealth(CreateEpicHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new health status for the specified Epic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.CreateEpicHealth(new CreateEpicHealthRequest
    {
        EpicPublicId = 1L,
        Body = new CreateEpicHealth { Status = Status1.AtRisk },
    });
    // TODO: Handle 'response' of type ApiV3EpicsHealthResponse
}
catch (ApiException<CreateEpicHealthError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEpicHealthRequest](src/ShortcutSoftware/Requests/EpicsApi/CreateEpicHealthRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EpicsHealthResponse](src/ShortcutSoftware/Models/ApiV3EpicsHealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateEpicHealthError](src/ShortcutSoftware/Errors/CreateEpicHealthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEpic(DeleteEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete Epic can be used to delete the Epic. The only required parameter is Epic ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EpicsApi.DeleteEpic(new DeleteEpicRequest { EpicPublicId = 1L });
}
catch (ApiException<DeleteEpicError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEpicRequest](src/ShortcutSoftware/Requests/EpicsApi/DeleteEpicRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteEpicError](src/ShortcutSoftware/Errors/DeleteEpicError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEpicComment(DeleteEpicCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint allows you to delete a Comment from an Epic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EpicsApi.DeleteEpicComment(new DeleteEpicCommentRequest { EpicPublicId = 1L, CommentPublicId = 1L });
}
catch (ApiException<DeleteEpicCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEpicCommentRequest](src/ShortcutSoftware/Requests/EpicsApi/DeleteEpicCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteEpicCommentError](src/ShortcutSoftware/Errors/DeleteEpicCommentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3EpicsResponse&gt; GetEpic(GetEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Epic returns information about the selected Epic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.GetEpic(new GetEpicRequest { EpicPublicId = 1L });
    // TODO: Handle 'response' of type ApiV3EpicsResponse
}
catch (ApiException<GetEpicError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEpicRequest](src/ShortcutSoftware/Requests/EpicsApi/GetEpicRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EpicsResponse](src/ShortcutSoftware/Models/ApiV3EpicsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetEpicError](src/ShortcutSoftware/Errors/GetEpicError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3EpicsCommentsResponse&gt; GetEpicComment(GetEpicCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint returns information about the selected Epic Comment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.GetEpicComment(new GetEpicCommentRequest
    {
        EpicPublicId = 1L,
        CommentPublicId = 1L,
    });
    // TODO: Handle 'response' of type ApiV3EpicsCommentsResponse
}
catch (ApiException<GetEpicCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEpicCommentRequest](src/ShortcutSoftware/Requests/EpicsApi/GetEpicCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EpicsCommentsResponse](src/ShortcutSoftware/Models/ApiV3EpicsCommentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetEpicCommentError](src/ShortcutSoftware/Errors/GetEpicCommentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3EpicsHealthResponse&gt; GetEpicHealth(GetEpicHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current health for the specified Epic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.GetEpicHealth(new GetEpicHealthRequest { EpicPublicId = 1L });
    // TODO: Handle 'response' of type ApiV3EpicsHealthResponse
}
catch (ApiException<GetEpicHealthError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEpicHealthRequest](src/ShortcutSoftware/Requests/EpicsApi/GetEpicHealthRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EpicsHealthResponse](src/ShortcutSoftware/Models/ApiV3EpicsHealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetEpicHealthError](src/ShortcutSoftware/Errors/GetEpicHealthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ThreadedComment&gt;&gt; ListEpicComments(ListEpicCommentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of all Comments on an Epic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.ListEpicComments(new ListEpicCommentsRequest { EpicPublicId = 1L });
    // TODO: Handle 'response' of type IReadOnlyList<ThreadedComment>
}
catch (ApiException<ListEpicCommentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEpicCommentsRequest](src/ShortcutSoftware/Requests/EpicsApi/ListEpicCommentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ThreadedComment](src/ShortcutSoftware/Models/ThreadedComment.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListEpicCommentsError](src/ShortcutSoftware/Errors/ListEpicCommentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;DocSlim&gt;&gt; ListEpicDocuments(ListEpicDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of all Documents related to this Epic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.ListEpicDocuments(new ListEpicDocumentsRequest { EpicPublicId = 1L });
    // TODO: Handle 'response' of type IReadOnlyList<DocSlim>
}
catch (ApiException<ListEpicDocumentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEpicDocumentsRequest](src/ShortcutSoftware/Requests/EpicsApi/ListEpicDocumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[DocSlim](src/ShortcutSoftware/Models/DocSlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListEpicDocumentsError](src/ShortcutSoftware/Errors/ListEpicDocumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Health&gt;&gt; ListEpicHealths(ListEpicHealthsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the history of health statuses for the specified Epic, most recent first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.ListEpicHealths(new ListEpicHealthsRequest { EpicPublicId = 1L });
    // TODO: Handle 'response' of type IReadOnlyList<Health>
}
catch (ApiException<ListEpicHealthsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEpicHealthsRequest](src/ShortcutSoftware/Requests/EpicsApi/ListEpicHealthsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Health](src/ShortcutSoftware/Models/Health.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListEpicHealthsError](src/ShortcutSoftware/Errors/ListEpicHealthsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StorySlim&gt;&gt; ListEpicStories(ListEpicStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of all Stories in an Epic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.ListEpicStories(new ListEpicStoriesRequest { EpicPublicId = 1L });
    // TODO: Handle 'response' of type IReadOnlyList<StorySlim>
}
catch (ApiException<ListEpicStoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEpicStoriesRequest](src/ShortcutSoftware/Requests/EpicsApi/ListEpicStoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StorySlim](src/ShortcutSoftware/Models/StorySlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListEpicStoriesError](src/ShortcutSoftware/Errors/ListEpicStoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;EpicSlim&gt;&gt; ListEpics(ListEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Epics returns a list of all Epics and their attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.ListEpics(new ListEpicsRequest());
    // TODO: Handle 'response' of type IReadOnlyList<EpicSlim>
}
catch (ApiException<ListEpicsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEpicsRequest](src/ShortcutSoftware/Requests/EpicsApi/ListEpicsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[EpicSlim](src/ShortcutSoftware/Models/EpicSlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListEpicsError](src/ShortcutSoftware/Errors/ListEpicsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3EpicsPaginatedResponse&gt; ListEpicsPaginated(ListEpicsPaginatedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Epics with pagination returns a paginated list of Epics and their attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.ListEpicsPaginated(new ListEpicsPaginatedRequest());
    // TODO: Handle 'response' of type ApiV3EpicsPaginatedResponse
}
catch (ApiException<ListEpicsPaginatedError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEpicsPaginatedRequest](src/ShortcutSoftware/Requests/EpicsApi/ListEpicsPaginatedRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EpicsPaginatedResponse](src/ShortcutSoftware/Models/ApiV3EpicsPaginatedResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListEpicsPaginatedError](src/ShortcutSoftware/Errors/ListEpicsPaginatedError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3EpicsResponse&gt; UpdateEpic(UpdateEpicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Epic can be used to update numerous fields in the Epic. The only required parameter is Epic ID, which can be found in the Shortcut UI.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.UpdateEpic(new UpdateEpicRequest
    {
        EpicPublicId = 1L,
        Body = new UpdateEpic(),
    });
    // TODO: Handle 'response' of type ApiV3EpicsResponse
}
catch (ApiException<UpdateEpicError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEpicRequest](src/ShortcutSoftware/Requests/EpicsApi/UpdateEpicRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EpicsResponse](src/ShortcutSoftware/Models/ApiV3EpicsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateEpicError](src/ShortcutSoftware/Errors/UpdateEpicError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3EpicsCommentsResponse&gt; UpdateEpicComment(UpdateEpicCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint allows you to update a threaded Comment on an Epic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EpicsApi.UpdateEpicComment(new UpdateEpicCommentRequest
    {
        EpicPublicId = 1L,
        CommentPublicId = 1L,
        Body = new UpdateComment { Text = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3EpicsCommentsResponse
}
catch (ApiException<UpdateEpicCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEpicCommentRequest](src/ShortcutSoftware/Requests/EpicsApi/UpdateEpicCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3EpicsCommentsResponse](src/ShortcutSoftware/Models/ApiV3EpicsCommentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateEpicCommentError](src/ShortcutSoftware/Errors/UpdateEpicCommentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ExternalLink

> Source: [ExternalLink](src/ShortcutSoftware/Api/ExternalLink.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StorySlim&gt;&gt; GetExternalLinkStories(GetExternalLinkStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Stories which have a given External Link associated with them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ExternalLink.GetExternalLinkStories(new GetExternalLinkStoriesRequest
    {
        ExternalLink = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<StorySlim>
}
catch (ApiException<GetExternalLinkStoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetExternalLinkStoriesRequest](src/ShortcutSoftware/Requests/ExternalLink/GetExternalLinkStoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StorySlim](src/ShortcutSoftware/Models/StorySlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetExternalLinkStoriesError](src/ShortcutSoftware/Errors/GetExternalLinkStoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Files

> Source: [Files](src/ShortcutSoftware/Api/Files.cs)

<details>
<summary><code>Task DeleteFile(DeleteFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete File deletes a previously uploaded file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Files.DeleteFile(new DeleteFileRequest { FilePublicId = 1L });
}
catch (ApiException<DeleteFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFileRequest](src/ShortcutSoftware/Requests/Files/DeleteFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteFileError](src/ShortcutSoftware/Errors/DeleteFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3FilesResponse&gt; GetFile(GetFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get File returns information about the selected UploadedFile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.GetFile(new GetFileRequest { FilePublicId = 1L });
    // TODO: Handle 'response' of type ApiV3FilesResponse
}
catch (ApiException<GetFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFileRequest](src/ShortcutSoftware/Requests/Files/GetFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3FilesResponse](src/ShortcutSoftware/Models/ApiV3FilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetFileError](src/ShortcutSoftware/Errors/GetFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;UploadedFile&gt;&gt; ListFiles(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Files returns a list of all UploadedFiles in the workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.ListFiles();
    // TODO: Handle 'response' of type IReadOnlyList<UploadedFile>
}
catch (ApiException<ListFilesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[UploadedFile](src/ShortcutSoftware/Models/UploadedFile.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListFilesError](src/ShortcutSoftware/Errors/ListFilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3FilesResponse&gt; UpdateFile(UpdateFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update File updates the properties of an UploadedFile (but not its content).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.UpdateFile(new UpdateFileRequest { FilePublicId = 1L, Body = new UpdateFile() });
    // TODO: Handle 'response' of type ApiV3FilesResponse
}
catch (ApiException<UpdateFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFileRequest](src/ShortcutSoftware/Requests/Files/UpdateFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3FilesResponse](src/ShortcutSoftware/Models/ApiV3FilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateFileError](src/ShortcutSoftware/Errors/UpdateFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;UploadedFile&gt;&gt; UploadFiles(UploadFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Upload Files uploads one or many files and optionally associates them with a story.
Use the multipart/form-data content-type to upload.
Each `file` key should contain a separate file.
Each UploadedFile's name comes from the Content-Disposition header "filename" directive for that field.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.UploadFiles(new UploadFilesRequest { File0 = Array.Empty<byte>() });
    // TODO: Handle 'response' of type IReadOnlyList<UploadedFile>
}
catch (ApiException<UploadFilesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadFilesRequest](src/ShortcutSoftware/Requests/Files/UploadFilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[UploadedFile](src/ShortcutSoftware/Models/UploadedFile.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UploadFilesError](src/ShortcutSoftware/Errors/UploadFilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Groups

> Source: [Groups](src/ShortcutSoftware/Api/Groups.cs)

<details>
<summary><code>Task&lt;ApiV3GroupsResponse&gt; CreateGroup(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.CreateGroup(new CreateGroupRequest
    {
        Body = new CreateGroup { MentionName = "some example string", Name = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3GroupsResponse
}
catch (ApiException<CreateGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGroupRequest](src/ShortcutSoftware/Requests/Groups/CreateGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3GroupsResponse](src/ShortcutSoftware/Models/ApiV3GroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateGroupError](src/ShortcutSoftware/Errors/CreateGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3GroupsResponse&gt; GetGroup(GetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GetGroup(new GetGroupRequest
    {
        GroupPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV3GroupsResponse
}
catch (ApiException<GetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupRequest](src/ShortcutSoftware/Requests/Groups/GetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3GroupsResponse](src/ShortcutSoftware/Models/ApiV3GroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetGroupError](src/ShortcutSoftware/Errors/GetGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StorySlim&gt;&gt; ListGroupStories(ListGroupStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the Stories assigned to the Group. (By default, limited to 1,000).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.ListGroupStories(new ListGroupStoriesRequest
    {
        GroupPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type IReadOnlyList<StorySlim>
}
catch (ApiException<ListGroupStoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupStoriesRequest](src/ShortcutSoftware/Requests/Groups/ListGroupStoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StorySlim](src/ShortcutSoftware/Models/StorySlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListGroupStoriesError](src/ShortcutSoftware/Errors/ListGroupStoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Group&gt;&gt; ListGroups(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A group in our API maps to a "Team" within the Shortcut Product. A Team is a collection of Users that can be associated to Stories, Epics, and Iterations within Shortcut.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.ListGroups(new ListGroupsRequest());
    // TODO: Handle 'response' of type IReadOnlyList<Group>
}
catch (ApiException<ListGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupsRequest](src/ShortcutSoftware/Requests/Groups/ListGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Group](src/ShortcutSoftware/Models/Group.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListGroupsError](src/ShortcutSoftware/Errors/ListGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3GroupsResponse&gt; UpdateGroup(UpdateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.UpdateGroup(new UpdateGroupRequest
    {
        GroupPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateGroup(),
    });
    // TODO: Handle 'response' of type ApiV3GroupsResponse
}
catch (ApiException<UpdateGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGroupRequest](src/ShortcutSoftware/Requests/Groups/UpdateGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3GroupsResponse](src/ShortcutSoftware/Models/ApiV3GroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateGroupError](src/ShortcutSoftware/Errors/UpdateGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HealthApi

> Source: [HealthApi](src/ShortcutSoftware/Api/HealthApi.cs)

<details>
<summary><code>Task&lt;ApiV3HealthResponse&gt; UpdateHealth(UpdateHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing health status by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HealthApi.UpdateHealth(new UpdateHealthRequest
    {
        HealthPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateHealth(),
    });
    // TODO: Handle 'response' of type ApiV3HealthResponse
}
catch (ApiException<UpdateHealthError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateHealthRequest](src/ShortcutSoftware/Requests/HealthApi/UpdateHealthRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3HealthResponse](src/ShortcutSoftware/Models/ApiV3HealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateHealthError](src/ShortcutSoftware/Errors/UpdateHealthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Integrations

> Source: [Integrations](src/ShortcutSoftware/Api/Integrations.cs)

<details>
<summary><code>Task CreateGenericIntegration(CreateGenericIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Integrations.CreateGenericIntegration(new CreateGenericIntegrationRequest
    {
        Body = new CreateGenericIntegration { WebhookUrl = "some example string" },
    });
}
catch (ApiException<CreateGenericIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGenericIntegrationRequest](src/ShortcutSoftware/Requests/Integrations/CreateGenericIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateGenericIntegrationError](src/ShortcutSoftware/Errors/CreateGenericIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGenericIntegration(DeleteGenericIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Integrations.DeleteGenericIntegration(new DeleteGenericIntegrationRequest
    {
        IntegrationPublicId = 1L,
    });
}
catch (ApiException<DeleteGenericIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGenericIntegrationRequest](src/ShortcutSoftware/Requests/Integrations/DeleteGenericIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteGenericIntegrationError](src/ShortcutSoftware/Errors/DeleteGenericIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetGenericIntegration(GetGenericIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Integrations.GetGenericIntegration(new GetGenericIntegrationRequest { IntegrationPublicId = 1L });
}
catch (ApiException<GetGenericIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGenericIntegrationRequest](src/ShortcutSoftware/Requests/Integrations/GetGenericIntegrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetGenericIntegrationError](src/ShortcutSoftware/Errors/GetGenericIntegrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## IterationsApi

> Source: [IterationsApi](src/ShortcutSoftware/Api/IterationsApi.cs)

<details>
<summary><code>Task&lt;ApiV3IterationsResponse&gt; CreateIteration(CreateIterationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IterationsApi.CreateIteration(new CreateIterationRequest
    {
        Body = new CreateIteration
        {
            Name = "some example string",
            StartDate = "some example string",
            EndDate = "some example string",
        },
    });
    // TODO: Handle 'response' of type ApiV3IterationsResponse
}
catch (ApiException<CreateIterationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIterationRequest](src/ShortcutSoftware/Requests/IterationsApi/CreateIterationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3IterationsResponse](src/ShortcutSoftware/Models/ApiV3IterationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateIterationError](src/ShortcutSoftware/Errors/CreateIterationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteIteration(DeleteIterationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IterationsApi.DeleteIteration(new DeleteIterationRequest { IterationPublicId = 1L });
}
catch (ApiException<DeleteIterationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIterationRequest](src/ShortcutSoftware/Requests/IterationsApi/DeleteIterationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteIterationError](src/ShortcutSoftware/Errors/DeleteIterationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableIterations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables Iterations for the current workspace

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IterationsApi.DisableIterations();
}
catch (ApiException<DisableIterationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DisableIterationsError](src/ShortcutSoftware/Errors/DisableIterationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableIterations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables Iterations for the current workspace

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IterationsApi.EnableIterations();
}
catch (ApiException<EnableIterationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[EnableIterationsError](src/ShortcutSoftware/Errors/EnableIterationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3IterationsResponse&gt; GetIteration(GetIterationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IterationsApi.GetIteration(new GetIterationRequest { IterationPublicId = 1L });
    // TODO: Handle 'response' of type ApiV3IterationsResponse
}
catch (ApiException<GetIterationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIterationRequest](src/ShortcutSoftware/Requests/IterationsApi/GetIterationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3IterationsResponse](src/ShortcutSoftware/Models/ApiV3IterationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetIterationError](src/ShortcutSoftware/Errors/GetIterationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StorySlim&gt;&gt; ListIterationStories(ListIterationStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of all Stories in an Iteration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IterationsApi.ListIterationStories(new ListIterationStoriesRequest
    {
        IterationPublicId = 1L,
    });
    // TODO: Handle 'response' of type IReadOnlyList<StorySlim>
}
catch (ApiException<ListIterationStoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIterationStoriesRequest](src/ShortcutSoftware/Requests/IterationsApi/ListIterationStoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StorySlim](src/ShortcutSoftware/Models/StorySlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListIterationStoriesError](src/ShortcutSoftware/Errors/ListIterationStoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;IterationSlim&gt;&gt; ListIterations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IterationsApi.ListIterations();
    // TODO: Handle 'response' of type IReadOnlyList<IterationSlim>
}
catch (ApiException<ListIterationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[IterationSlim](src/ShortcutSoftware/Models/IterationSlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListIterationsError](src/ShortcutSoftware/Errors/ListIterationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3IterationsResponse&gt; UpdateIteration(UpdateIterationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IterationsApi.UpdateIteration(new UpdateIterationRequest
    {
        IterationPublicId = 1L,
        Body = new UpdateIteration(),
    });
    // TODO: Handle 'response' of type ApiV3IterationsResponse
}
catch (ApiException<UpdateIterationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIterationRequest](src/ShortcutSoftware/Requests/IterationsApi/UpdateIterationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3IterationsResponse](src/ShortcutSoftware/Models/ApiV3IterationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateIterationError](src/ShortcutSoftware/Errors/UpdateIterationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## KeyResults

> Source: [KeyResults](src/ShortcutSoftware/Api/KeyResults.cs)

<details>
<summary><code>Task&lt;KeyResult&gt; GetKeyResult(GetKeyResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Key Result returns information about a chosen Key Result.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KeyResults.GetKeyResult(new GetKeyResultRequest
    {
        KeyResultPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type KeyResult
}
catch (ApiException<GetKeyResultError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetKeyResultRequest](src/ShortcutSoftware/Requests/KeyResults/GetKeyResultRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[KeyResult](src/ShortcutSoftware/Models/KeyResult.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetKeyResultError](src/ShortcutSoftware/Errors/GetKeyResultError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;KeyResult&gt; UpdateKeyResult(UpdateKeyResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Key Result allows updating a Key Result's name or initial, observed, or target values.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KeyResults.UpdateKeyResult(new UpdateKeyResultRequest
    {
        KeyResultPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new UpdateKeyResult(),
    });
    // TODO: Handle 'response' of type KeyResult
}
catch (ApiException<UpdateKeyResultError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateKeyResultRequest](src/ShortcutSoftware/Requests/KeyResults/UpdateKeyResultRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[KeyResult](src/ShortcutSoftware/Models/KeyResult.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateKeyResultError](src/ShortcutSoftware/Errors/UpdateKeyResultError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Labels

> Source: [Labels](src/ShortcutSoftware/Api/Labels.cs)

<details>
<summary><code>Task&lt;ApiV3LabelsResponse&gt; CreateLabel(CreateLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Label allows you to create a new Label in Shortcut.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Labels.CreateLabel(new CreateLabelRequest
    {
        Body = new ApiV3LabelsRequest { Name = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3LabelsResponse
}
catch (ApiException<CreateLabelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLabelRequest](src/ShortcutSoftware/Requests/Labels/CreateLabelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3LabelsResponse](src/ShortcutSoftware/Models/ApiV3LabelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateLabelError](src/ShortcutSoftware/Errors/CreateLabelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLabel(DeleteLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete Label can be used to delete any Label.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Labels.DeleteLabel(new DeleteLabelRequest { LabelPublicId = 1L });
}
catch (ApiException<DeleteLabelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLabelRequest](src/ShortcutSoftware/Requests/Labels/DeleteLabelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteLabelError](src/ShortcutSoftware/Errors/DeleteLabelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3LabelsResponse&gt; GetLabel(GetLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Label returns information about the selected Label.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Labels.GetLabel(new GetLabelRequest { LabelPublicId = 1L });
    // TODO: Handle 'response' of type ApiV3LabelsResponse
}
catch (ApiException<GetLabelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLabelRequest](src/ShortcutSoftware/Requests/Labels/GetLabelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3LabelsResponse](src/ShortcutSoftware/Models/ApiV3LabelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetLabelError](src/ShortcutSoftware/Errors/GetLabelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;EpicSlim&gt;&gt; ListLabelEpics(ListLabelEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all of the Epics with the Label.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Labels.ListLabelEpics(new ListLabelEpicsRequest { LabelPublicId = 1L });
    // TODO: Handle 'response' of type IReadOnlyList<EpicSlim>
}
catch (ApiException<ListLabelEpicsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLabelEpicsRequest](src/ShortcutSoftware/Requests/Labels/ListLabelEpicsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[EpicSlim](src/ShortcutSoftware/Models/EpicSlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListLabelEpicsError](src/ShortcutSoftware/Errors/ListLabelEpicsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StorySlim&gt;&gt; ListLabelStories(ListLabelStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all of the Stories with the Label.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Labels.ListLabelStories(new ListLabelStoriesRequest { LabelPublicId = 1L });
    // TODO: Handle 'response' of type IReadOnlyList<StorySlim>
}
catch (ApiException<ListLabelStoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLabelStoriesRequest](src/ShortcutSoftware/Requests/Labels/ListLabelStoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StorySlim](src/ShortcutSoftware/Models/StorySlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListLabelStoriesError](src/ShortcutSoftware/Errors/ListLabelStoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Label&gt;&gt; ListLabels(ListLabelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Labels returns a list of all Labels and their attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Labels.ListLabels(new ListLabelsRequest());
    // TODO: Handle 'response' of type IReadOnlyList<Label>
}
catch (ApiException<ListLabelsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLabelsRequest](src/ShortcutSoftware/Requests/Labels/ListLabelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Label](src/ShortcutSoftware/Models/Label.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListLabelsError](src/ShortcutSoftware/Errors/ListLabelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3LabelsResponse&gt; UpdateLabel(UpdateLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Label allows you to replace a Label name with another name. If you try to name a Label something that already exists, you will receive a 422 response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Labels.UpdateLabel(new UpdateLabelRequest
    {
        LabelPublicId = 1L,
        Body = new UpdateLabel(),
    });
    // TODO: Handle 'response' of type ApiV3LabelsResponse
}
catch (ApiException<UpdateLabelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLabelRequest](src/ShortcutSoftware/Requests/Labels/UpdateLabelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3LabelsResponse](src/ShortcutSoftware/Models/ApiV3LabelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateLabelError](src/ShortcutSoftware/Errors/UpdateLabelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LinkedFiles

> Source: [LinkedFiles](src/ShortcutSoftware/Api/LinkedFiles.cs)

<details>
<summary><code>Task&lt;ApiV3LinkedFilesResponse&gt; CreateLinkedFile(CreateLinkedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Linked File allows you to create a new Linked File in Shortcut.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LinkedFiles.CreateLinkedFile(new CreateLinkedFileRequest
    {
        Body = new CreateLinkedFile { Name = "some example string", Type = Type1.Google, Url = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3LinkedFilesResponse
}
catch (ApiException<CreateLinkedFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLinkedFileRequest](src/ShortcutSoftware/Requests/LinkedFiles/CreateLinkedFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3LinkedFilesResponse](src/ShortcutSoftware/Models/ApiV3LinkedFilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateLinkedFileError](src/ShortcutSoftware/Errors/CreateLinkedFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLinkedFile(DeleteLinkedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete Linked File can be used to delete any previously attached Linked-File.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LinkedFiles.DeleteLinkedFile(new DeleteLinkedFileRequest { LinkedFilePublicId = 1L });
}
catch (ApiException<DeleteLinkedFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLinkedFileRequest](src/ShortcutSoftware/Requests/LinkedFiles/DeleteLinkedFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteLinkedFileError](src/ShortcutSoftware/Errors/DeleteLinkedFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3LinkedFilesResponse&gt; GetLinkedFile(GetLinkedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get File returns information about the selected Linked File.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LinkedFiles.GetLinkedFile(new GetLinkedFileRequest { LinkedFilePublicId = 1L });
    // TODO: Handle 'response' of type ApiV3LinkedFilesResponse
}
catch (ApiException<GetLinkedFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLinkedFileRequest](src/ShortcutSoftware/Requests/LinkedFiles/GetLinkedFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3LinkedFilesResponse](src/ShortcutSoftware/Models/ApiV3LinkedFilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetLinkedFileError](src/ShortcutSoftware/Errors/GetLinkedFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;LinkedFile&gt;&gt; ListLinkedFiles(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Linked Files returns a list of all Linked-Files and their attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LinkedFiles.ListLinkedFiles();
    // TODO: Handle 'response' of type IReadOnlyList<LinkedFile>
}
catch (ApiException<ListLinkedFilesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[LinkedFile](src/ShortcutSoftware/Models/LinkedFile.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListLinkedFilesError](src/ShortcutSoftware/Errors/ListLinkedFilesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3LinkedFilesResponse&gt; UpdateLinkedFile(UpdateLinkedFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updated Linked File allows you to update properties of a previously attached Linked-File.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LinkedFiles.UpdateLinkedFile(new UpdateLinkedFileRequest
    {
        LinkedFilePublicId = 1L,
        Body = new UpdateLinkedFile(),
    });
    // TODO: Handle 'response' of type ApiV3LinkedFilesResponse
}
catch (ApiException<UpdateLinkedFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLinkedFileRequest](src/ShortcutSoftware/Requests/LinkedFiles/UpdateLinkedFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3LinkedFilesResponse](src/ShortcutSoftware/Models/ApiV3LinkedFilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateLinkedFileError](src/ShortcutSoftware/Errors/UpdateLinkedFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MemberApi

> Source: [MemberApi](src/ShortcutSoftware/Api/MemberApi.cs)

<details>
<summary><code>Task&lt;MemberInfo&gt; GetCurrentMemberInfo(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the authenticated member.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MemberApi.GetCurrentMemberInfo();
    // TODO: Handle 'response' of type MemberInfo
}
catch (ApiException<GetCurrentMemberInfoError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MemberInfo](src/ShortcutSoftware/Models/MemberInfo.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetCurrentMemberInfoError](src/ShortcutSoftware/Errors/GetCurrentMemberInfoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Members

> Source: [Members](src/ShortcutSoftware/Api/Members.cs)

<details>
<summary><code>Task&lt;ApiV3MembersResponse&gt; GetMember(GetMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a Member.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.GetMember(new GetMemberRequest
    {
        MemberPublicId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ApiV3MembersResponse
}
catch (ApiException<GetMemberError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMemberRequest](src/ShortcutSoftware/Requests/Members/GetMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3MembersResponse](src/ShortcutSoftware/Models/ApiV3MembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetMemberError](src/ShortcutSoftware/Errors/GetMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Member&gt;&gt; ListMembers(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about members of the Workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.ListMembers(new ListMembersRequest());
    // TODO: Handle 'response' of type IReadOnlyList<Member>
}
catch (ApiException<ListMembersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMembersRequest](src/ShortcutSoftware/Requests/Members/ListMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Member](src/ShortcutSoftware/Models/Member.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListMembersError](src/ShortcutSoftware/Errors/ListMembersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MilestonesApi

> Source: [MilestonesApi](src/ShortcutSoftware/Api/MilestonesApi.cs)

<details>
<summary><code>Task&lt;ApiV3MilestonesResponse&gt; CreateMilestone(CreateMilestoneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

(Deprecated: Use 'Create Objective') Create Milestone allows you to create a new Milestone in Shortcut.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MilestonesApi.CreateMilestone(new CreateMilestoneRequest
    {
        Body = new CreateMilestone { Name = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3MilestonesResponse
}
catch (ApiException<CreateMilestoneError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMilestoneRequest](src/ShortcutSoftware/Requests/MilestonesApi/CreateMilestoneRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3MilestonesResponse](src/ShortcutSoftware/Models/ApiV3MilestonesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateMilestoneError](src/ShortcutSoftware/Errors/CreateMilestoneError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteMilestone(DeleteMilestoneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

(Deprecated: Use 'Delete Objective') Delete Milestone can be used to delete any Milestone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MilestonesApi.DeleteMilestone(new DeleteMilestoneRequest { MilestonePublicId = 1L });
}
catch (ApiException<DeleteMilestoneError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMilestoneRequest](src/ShortcutSoftware/Requests/MilestonesApi/DeleteMilestoneRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteMilestoneError](src/ShortcutSoftware/Errors/DeleteMilestoneError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3MilestonesResponse&gt; GetMilestone(GetMilestoneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

(Deprecated: Use 'Get Objective') Get Milestone returns information about a chosen Milestone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MilestonesApi.GetMilestone(new GetMilestoneRequest { MilestonePublicId = 1L });
    // TODO: Handle 'response' of type ApiV3MilestonesResponse
}
catch (ApiException<GetMilestoneError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMilestoneRequest](src/ShortcutSoftware/Requests/MilestonesApi/GetMilestoneRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3MilestonesResponse](src/ShortcutSoftware/Models/ApiV3MilestonesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetMilestoneError](src/ShortcutSoftware/Errors/GetMilestoneError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;EpicSlim&gt;&gt; ListMilestoneEpics(ListMilestoneEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

(Deprecated: Use 'List Objective Epics') List all of the Epics within the Milestone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MilestonesApi.ListMilestoneEpics(new ListMilestoneEpicsRequest
    {
        MilestonePublicId = 1L,
    });
    // TODO: Handle 'response' of type IReadOnlyList<EpicSlim>
}
catch (ApiException<ListMilestoneEpicsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMilestoneEpicsRequest](src/ShortcutSoftware/Requests/MilestonesApi/ListMilestoneEpicsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[EpicSlim](src/ShortcutSoftware/Models/EpicSlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListMilestoneEpicsError](src/ShortcutSoftware/Errors/ListMilestoneEpicsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Milestone&gt;&gt; ListMilestones(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

(Deprecated: Use 'List Objectives') List Milestones returns a list of all Milestones and their attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MilestonesApi.ListMilestones();
    // TODO: Handle 'response' of type IReadOnlyList<Milestone>
}
catch (ApiException<ListMilestonesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Milestone](src/ShortcutSoftware/Models/Milestone.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListMilestonesError](src/ShortcutSoftware/Errors/ListMilestonesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3MilestonesResponse&gt; UpdateMilestone(UpdateMilestoneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

(Deprecated: Use 'Update Objective') Update Milestone can be used to update Milestone properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MilestonesApi.UpdateMilestone(new UpdateMilestoneRequest
    {
        MilestonePublicId = 1L,
        Body = new UpdateMilestone(),
    });
    // TODO: Handle 'response' of type ApiV3MilestonesResponse
}
catch (ApiException<UpdateMilestoneError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMilestoneRequest](src/ShortcutSoftware/Requests/MilestonesApi/UpdateMilestoneRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3MilestonesResponse](src/ShortcutSoftware/Models/ApiV3MilestonesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateMilestoneError](src/ShortcutSoftware/Errors/UpdateMilestoneError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Objectives

> Source: [Objectives](src/ShortcutSoftware/Api/Objectives.cs)

<details>
<summary><code>Task&lt;ApiV3ObjectivesResponse&gt; CreateObjective(CreateObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Objective allows you to create a new Objective in Shortcut.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Objectives.CreateObjective(new CreateObjectiveRequest
    {
        Body = new CreateMilestone { Name = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3ObjectivesResponse
}
catch (ApiException<CreateObjectiveError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateObjectiveRequest](src/ShortcutSoftware/Requests/Objectives/CreateObjectiveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3ObjectivesResponse](src/ShortcutSoftware/Models/ApiV3ObjectivesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateObjectiveError](src/ShortcutSoftware/Errors/CreateObjectiveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3ObjectivesHealthResponse&gt; CreateObjectiveHealth(CreateObjectiveHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new health status for the specified Objective.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Objectives.CreateObjectiveHealth(new CreateObjectiveHealthRequest
    {
        ObjectivePublicId = 1L,
        Body = new CreateEpicHealth { Status = Status1.AtRisk },
    });
    // TODO: Handle 'response' of type ApiV3ObjectivesHealthResponse
}
catch (ApiException<CreateObjectiveHealthError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateObjectiveHealthRequest](src/ShortcutSoftware/Requests/Objectives/CreateObjectiveHealthRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3ObjectivesHealthResponse](src/ShortcutSoftware/Models/ApiV3ObjectivesHealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateObjectiveHealthError](src/ShortcutSoftware/Errors/CreateObjectiveHealthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteObjective(DeleteObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete Objective can be used to delete any Objective.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Objectives.DeleteObjective(new DeleteObjectiveRequest { ObjectivePublicId = 1L });
}
catch (ApiException<DeleteObjectiveError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteObjectiveRequest](src/ShortcutSoftware/Requests/Objectives/DeleteObjectiveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteObjectiveError](src/ShortcutSoftware/Errors/DeleteObjectiveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3ObjectivesResponse&gt; GetObjective(GetObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Objective returns information about a chosen Objective.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Objectives.GetObjective(new GetObjectiveRequest { ObjectivePublicId = 1L });
    // TODO: Handle 'response' of type ApiV3ObjectivesResponse
}
catch (ApiException<GetObjectiveError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetObjectiveRequest](src/ShortcutSoftware/Requests/Objectives/GetObjectiveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3ObjectivesResponse](src/ShortcutSoftware/Models/ApiV3ObjectivesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetObjectiveError](src/ShortcutSoftware/Errors/GetObjectiveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3ObjectivesHealthResponse&gt; GetObjectiveHealth(GetObjectiveHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current health for the specified Objective.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Objectives.GetObjectiveHealth(new GetObjectiveHealthRequest { ObjectivePublicId = 1L });
    // TODO: Handle 'response' of type ApiV3ObjectivesHealthResponse
}
catch (ApiException<GetObjectiveHealthError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetObjectiveHealthRequest](src/ShortcutSoftware/Requests/Objectives/GetObjectiveHealthRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3ObjectivesHealthResponse](src/ShortcutSoftware/Models/ApiV3ObjectivesHealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetObjectiveHealthError](src/ShortcutSoftware/Errors/GetObjectiveHealthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;EpicSlim&gt;&gt; ListObjectiveEpics(ListObjectiveEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all of the Epics within the Objective.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Objectives.ListObjectiveEpics(new ListObjectiveEpicsRequest { ObjectivePublicId = 1L });
    // TODO: Handle 'response' of type IReadOnlyList<EpicSlim>
}
catch (ApiException<ListObjectiveEpicsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListObjectiveEpicsRequest](src/ShortcutSoftware/Requests/Objectives/ListObjectiveEpicsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[EpicSlim](src/ShortcutSoftware/Models/EpicSlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListObjectiveEpicsError](src/ShortcutSoftware/Errors/ListObjectiveEpicsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Health&gt;&gt; ListObjectiveHealths(ListObjectiveHealthsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the history of health statuses for the specified Objective, most recent first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Objectives.ListObjectiveHealths(new ListObjectiveHealthsRequest
    {
        ObjectivePublicId = 1L,
    });
    // TODO: Handle 'response' of type IReadOnlyList<Health>
}
catch (ApiException<ListObjectiveHealthsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListObjectiveHealthsRequest](src/ShortcutSoftware/Requests/Objectives/ListObjectiveHealthsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Health](src/ShortcutSoftware/Models/Health.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListObjectiveHealthsError](src/ShortcutSoftware/Errors/ListObjectiveHealthsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Objective&gt;&gt; ListObjectives(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Objectives returns a list of all Objectives and their attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Objectives.ListObjectives();
    // TODO: Handle 'response' of type IReadOnlyList<Objective>
}
catch (ApiException<ListObjectivesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Objective](src/ShortcutSoftware/Models/Objective.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListObjectivesError](src/ShortcutSoftware/Errors/ListObjectivesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3ObjectivesResponse&gt; UpdateObjective(UpdateObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Objective can be used to update Objective properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Objectives.UpdateObjective(new UpdateObjectiveRequest
    {
        ObjectivePublicId = 1L,
        Body = new UpdateMilestone(),
    });
    // TODO: Handle 'response' of type ApiV3ObjectivesResponse
}
catch (ApiException<UpdateObjectiveError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateObjectiveRequest](src/ShortcutSoftware/Requests/Objectives/UpdateObjectiveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3ObjectivesResponse](src/ShortcutSoftware/Models/ApiV3ObjectivesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateObjectiveError](src/ShortcutSoftware/Errors/UpdateObjectiveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Projects

> Source: [Projects](src/ShortcutSoftware/Api/Projects.cs)

<details>
<summary><code>Task&lt;ApiV3ProjectsResponse&gt; CreateProject(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Project is used to create a new Shortcut Project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.CreateProject(new CreateProjectRequest
    {
        Body = new CreateProject { Name = "some example string", TeamId = 1L },
    });
    // TODO: Handle 'response' of type ApiV3ProjectsResponse
}
catch (ApiException<CreateProjectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProjectRequest](src/ShortcutSoftware/Requests/Projects/CreateProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3ProjectsResponse](src/ShortcutSoftware/Models/ApiV3ProjectsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateProjectError](src/ShortcutSoftware/Errors/CreateProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteProject(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete Project can be used to delete a Project. Projects can only be deleted if all associated Stories are moved or deleted. In the case that the Project cannot be deleted, you will receive a 422 response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Projects.DeleteProject(new DeleteProjectRequest { ProjectPublicId = 1L });
}
catch (ApiException<DeleteProjectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProjectRequest](src/ShortcutSoftware/Requests/Projects/DeleteProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteProjectError](src/ShortcutSoftware/Errors/DeleteProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3ProjectsResponse&gt; GetProject(GetProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Project returns information about the selected Project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.GetProject(new GetProjectRequest { ProjectPublicId = 1L });
    // TODO: Handle 'response' of type ApiV3ProjectsResponse
}
catch (ApiException<GetProjectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProjectRequest](src/ShortcutSoftware/Requests/Projects/GetProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3ProjectsResponse](src/ShortcutSoftware/Models/ApiV3ProjectsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetProjectError](src/ShortcutSoftware/Errors/GetProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Project&gt;&gt; ListProjects(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Projects returns a list of all Projects and their attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.ListProjects();
    // TODO: Handle 'response' of type IReadOnlyList<Project>
}
catch (ApiException<ListProjectsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Project](src/ShortcutSoftware/Models/Project.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListProjectsError](src/ShortcutSoftware/Errors/ListProjectsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StorySlim&gt;&gt; ListStories(ListStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Stories returns a list of all Stories in a selected Project and their attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.ListStories(new ListStoriesRequest { ProjectPublicId = 1L });
    // TODO: Handle 'response' of type IReadOnlyList<StorySlim>
}
catch (ApiException<ListStoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStoriesRequest](src/ShortcutSoftware/Requests/Projects/ListStoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StorySlim](src/ShortcutSoftware/Models/StorySlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListStoriesError](src/ShortcutSoftware/Errors/ListStoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3ProjectsResponse&gt; UpdateProject(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Project can be used to change properties of a Project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.UpdateProject(new UpdateProjectRequest
    {
        ProjectPublicId = 1L,
        Body = new UpdateProject(),
    });
    // TODO: Handle 'response' of type ApiV3ProjectsResponse
}
catch (ApiException<UpdateProjectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProjectRequest](src/ShortcutSoftware/Requests/Projects/UpdateProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3ProjectsResponse](src/ShortcutSoftware/Models/ApiV3ProjectsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateProjectError](src/ShortcutSoftware/Errors/UpdateProjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Repositories

> Source: [Repositories](src/ShortcutSoftware/Api/Repositories.cs)

<details>
<summary><code>Task&lt;ApiV3RepositoriesResponse&gt; GetRepository(GetRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Repository returns information about the selected Repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Repositories.GetRepository(new GetRepositoryRequest { RepoPublicId = 1L });
    // TODO: Handle 'response' of type ApiV3RepositoriesResponse
}
catch (ApiException<GetRepositoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRepositoryRequest](src/ShortcutSoftware/Requests/Repositories/GetRepositoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3RepositoriesResponse](src/ShortcutSoftware/Models/ApiV3RepositoriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetRepositoryError](src/ShortcutSoftware/Errors/GetRepositoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Repository&gt;&gt; ListRepositories(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Repositories returns a list of all Repositories and their attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Repositories.ListRepositories();
    // TODO: Handle 'response' of type IReadOnlyList<Repository>
}
catch (ApiException<ListRepositoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Repository](src/ShortcutSoftware/Models/Repository.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListRepositoriesError](src/ShortcutSoftware/Errors/ListRepositoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Search

> Source: [Search](src/ShortcutSoftware/Api/Search.cs)

<details>
<summary><code>Task&lt;ApiV3SearchResponse&gt; SearchInvoke(SearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search lets you search Epics and Stories based on desired parameters. Since ordering of the results can change over time (due to search ranking decay, new Epics and Stories being created), the `next` value from the previous response can be used as the path and query string for the next page to ensure stable ordering.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchInvoke(new SearchRequest { Query = "some example string" });
    // TODO: Handle 'response' of type ApiV3SearchResponse
}
catch (ApiException<SearchError> ex)
{
    if (ex.Error.TryGetApiV3Search400ErrorSearch(out var error))
    {
        // TODO: Handle 'error' of type ApiV3Search400ErrorSearch
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchRequest](src/ShortcutSoftware/Requests/Search/SearchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3SearchResponse](src/ShortcutSoftware/Models/ApiV3SearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[SearchError](src/ShortcutSoftware/Errors/SearchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3SearchDocumentsResponse&gt; SearchDocuments(SearchDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search Documents lets you search Documents based on desired parameters.
Supports structured filters: title, archived, created_by_me, followed_by_me.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchDocuments(new SearchDocumentsRequest { Title = "some example string" });
    // TODO: Handle 'response' of type ApiV3SearchDocumentsResponse
}
catch (ApiException<SearchDocumentsError> ex)
{
    if (ex.Error.TryGetApiV3SearchDocuments400ErrorSearchDocuments(out var error))
    {
        // TODO: Handle 'error' of type ApiV3SearchDocuments400ErrorSearchDocuments
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchDocumentsRequest](src/ShortcutSoftware/Requests/Search/SearchDocumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3SearchDocumentsResponse](src/ShortcutSoftware/Models/ApiV3SearchDocumentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[SearchDocumentsError](src/ShortcutSoftware/Errors/SearchDocumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3SearchEpicsResponse&gt; SearchEpics(SearchEpicsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search Epics lets you search Epics based on desired parameters. Since ordering of stories can change over time (due to search ranking decay, new Epics being created), the `next` value from the previous response can be used as the path and query string for the next page to ensure stable ordering.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchEpics(new SearchEpicsRequest { Query = "some example string" });
    // TODO: Handle 'response' of type ApiV3SearchEpicsResponse
}
catch (ApiException<SearchEpicsError> ex)
{
    if (ex.Error.TryGetApiV3SearchEpics400ErrorSearchEpics(out var error))
    {
        // TODO: Handle 'error' of type ApiV3SearchEpics400ErrorSearchEpics
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchEpicsRequest](src/ShortcutSoftware/Requests/Search/SearchEpicsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3SearchEpicsResponse](src/ShortcutSoftware/Models/ApiV3SearchEpicsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[SearchEpicsError](src/ShortcutSoftware/Errors/SearchEpicsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3SearchIterationsResponse&gt; SearchIterations(SearchIterationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search Iterations lets you search Iterations based on desired parameters. Since ordering of results can change over time (due to search ranking decay, new Iterations being created), the `next` value from the previous response can be used as the path and query string for the next page to ensure stable ordering.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchIterations(new SearchIterationsRequest { Query = "some example string" });
    // TODO: Handle 'response' of type ApiV3SearchIterationsResponse
}
catch (ApiException<SearchIterationsError> ex)
{
    if (ex.Error.TryGetApiV3SearchIterations400ErrorSearchIterations(out var error))
    {
        // TODO: Handle 'error' of type ApiV3SearchIterations400ErrorSearchIterations
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchIterationsRequest](src/ShortcutSoftware/Requests/Search/SearchIterationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3SearchIterationsResponse](src/ShortcutSoftware/Models/ApiV3SearchIterationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[SearchIterationsError](src/ShortcutSoftware/Errors/SearchIterationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3SearchMilestonesResponse&gt; SearchMilestones(SearchMilestonesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search Milestones lets you search Milestones based on desired parameters. Since ordering of results can change over time (due to search ranking decay, new Milestones being created), the `next` value from the previous response can be used as the path and query string for the next page to ensure stable ordering.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchMilestones(new SearchMilestonesRequest { Query = "some example string" });
    // TODO: Handle 'response' of type ApiV3SearchMilestonesResponse
}
catch (ApiException<SearchMilestonesError> ex)
{
    if (ex.Error.TryGetApiV3SearchMilestones400ErrorSearchMilestones(out var error))
    {
        // TODO: Handle 'error' of type ApiV3SearchMilestones400ErrorSearchMilestones
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchMilestonesRequest](src/ShortcutSoftware/Requests/Search/SearchMilestonesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3SearchMilestonesResponse](src/ShortcutSoftware/Models/ApiV3SearchMilestonesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[SearchMilestonesError](src/ShortcutSoftware/Errors/SearchMilestonesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3SearchObjectivesResponse&gt; SearchObjectives(SearchObjectivesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search Objectives lets you search Objectives based on desired parameters. Since ordering of results can change over time (due to search ranking decay, new Objectives being created), the `next` value from the previous response can be used as the path and query string for the next page to ensure stable ordering.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchObjectives(new SearchObjectivesRequest { Query = "some example string" });
    // TODO: Handle 'response' of type ApiV3SearchObjectivesResponse
}
catch (ApiException<SearchObjectivesError> ex)
{
    if (ex.Error.TryGetApiV3SearchObjectives400ErrorSearchObjectives(out var error))
    {
        // TODO: Handle 'error' of type ApiV3SearchObjectives400ErrorSearchObjectives
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchObjectivesRequest](src/ShortcutSoftware/Requests/Search/SearchObjectivesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3SearchObjectivesResponse](src/ShortcutSoftware/Models/ApiV3SearchObjectivesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[SearchObjectivesError](src/ShortcutSoftware/Errors/SearchObjectivesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3SearchStoriesResponse&gt; SearchStories(SearchStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search Stories lets you search Stories based on desired parameters. Since ordering of stories can change over time (due to search ranking decay, new stories being created), the `next` value from the previous response can be used as the path and query string for the next page to ensure stable ordering.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchStories(new SearchStoriesRequest { Query = "some example string" });
    // TODO: Handle 'response' of type ApiV3SearchStoriesResponse
}
catch (ApiException<SearchStoriesError> ex)
{
    if (ex.Error.TryGetApiV3SearchStories400ErrorSearchStories(out var error))
    {
        // TODO: Handle 'error' of type ApiV3SearchStories400ErrorSearchStories
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchStoriesRequest](src/ShortcutSoftware/Requests/Search/SearchStoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3SearchStoriesResponse](src/ShortcutSoftware/Models/ApiV3SearchStoriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[SearchStoriesError](src/ShortcutSoftware/Errors/SearchStoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StoriesApi

> Source: [StoriesApi](src/ShortcutSoftware/Api/StoriesApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StorySlim&gt;&gt; CreateMultipleStories(CreateMultipleStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Multiple Stories allows you to create multiple stories in a single request using the same syntax as Create Story.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.CreateMultipleStories(new CreateMultipleStoriesRequest
    {
        Body = new CreateStories { Stories = [new CreateStoryParams { Name = "some example string" }] },
    });
    // TODO: Handle 'response' of type IReadOnlyList<StorySlim>
}
catch (ApiException<CreateMultipleStoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMultipleStoriesRequest](src/ShortcutSoftware/Requests/StoriesApi/CreateMultipleStoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StorySlim](src/ShortcutSoftware/Models/StorySlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateMultipleStoriesError](src/ShortcutSoftware/Errors/CreateMultipleStoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoriesResponse&gt; CreateStory(CreateStoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Story is used to add a new story to your Shortcut Workspace.
This endpoint requires that either **workflow_state_id** or **project_id** be provided, but will reject the request if both or neither are specified. The workflow_state_id has been marked as required and is the recommended field to specify because we are in the process of sunsetting Projects in Shortcut.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.CreateStory(new CreateStoryRequest
    {
        Body = new ApiV3StoriesRequest { Name = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3StoriesResponse
}
catch (ApiException<CreateStoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStoryRequest](src/ShortcutSoftware/Requests/StoriesApi/CreateStoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoriesResponse](src/ShortcutSoftware/Models/ApiV3StoriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateStoryError](src/ShortcutSoftware/Errors/CreateStoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoriesCommentsResponse&gt; CreateStoryComment(CreateStoryCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Comment allows you to create a Comment on any Story.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.CreateStoryComment(new CreateStoryCommentRequest
    {
        StoryPublicId = 1L,
        Body = new CreateStoryComment { Text = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3StoriesCommentsResponse
}
catch (ApiException<CreateStoryCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStoryCommentRequest](src/ShortcutSoftware/Requests/StoriesApi/CreateStoryCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoriesCommentsResponse](src/ShortcutSoftware/Models/ApiV3StoriesCommentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateStoryCommentError](src/ShortcutSoftware/Errors/CreateStoryCommentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoriesFromTemplateResponse&gt; CreateStoryFromTemplate(CreateStoryFromTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Story From Template is used to add a new story derived from a template to your Shortcut Workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.CreateStoryFromTemplate(new CreateStoryFromTemplateRequest
    {
        Body = new ApiV3StoriesFromTemplateRequest
        {
            StoryTemplateId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        },
    });
    // TODO: Handle 'response' of type ApiV3StoriesFromTemplateResponse
}
catch (ApiException<CreateStoryFromTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStoryFromTemplateRequest](src/ShortcutSoftware/Requests/StoriesApi/CreateStoryFromTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoriesFromTemplateResponse](src/ShortcutSoftware/Models/ApiV3StoriesFromTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateStoryFromTemplateError](src/ShortcutSoftware/Errors/CreateStoryFromTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StoryReaction&gt;&gt; CreateStoryReaction(CreateStoryReactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a reaction to a story comment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.CreateStoryReaction(new CreateStoryReactionRequest
    {
        StoryPublicId = 1L,
        CommentPublicId = 1L,
        Body = new CreateOrDeleteStoryReaction { Emoji = "some example string" },
    });
    // TODO: Handle 'response' of type IReadOnlyList<StoryReaction>
}
catch (ApiException<CreateStoryReactionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStoryReactionRequest](src/ShortcutSoftware/Requests/StoriesApi/CreateStoryReactionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StoryReaction](src/ShortcutSoftware/Models/StoryReaction.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateStoryReactionError](src/ShortcutSoftware/Errors/CreateStoryReactionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoriesTasksResponse&gt; CreateTask(CreateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create Task is used to create a new task in a Story.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.CreateTask(new CreateTaskRequest
    {
        StoryPublicId = 1L,
        Body = new CreateTask { Description = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3StoriesTasksResponse
}
catch (ApiException<CreateTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTaskRequest](src/ShortcutSoftware/Requests/StoriesApi/CreateTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoriesTasksResponse](src/ShortcutSoftware/Models/ApiV3StoriesTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateTaskError](src/ShortcutSoftware/Errors/CreateTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteMultipleStories(DeleteMultipleStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete Multiple Stories allows you to delete multiple archived stories at once.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StoriesApi.DeleteMultipleStories(new DeleteMultipleStoriesRequest
    {
        ContentType = ContentType.ApplicationJson,
    });
}
catch (ApiException<DeleteMultipleStoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMultipleStoriesRequest](src/ShortcutSoftware/Requests/StoriesApi/DeleteMultipleStoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteMultipleStoriesError](src/ShortcutSoftware/Errors/DeleteMultipleStoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteStory(DeleteStoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete Story can be used to delete any Story.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StoriesApi.DeleteStory(new DeleteStoryRequest { StoryPublicId = 1L });
}
catch (ApiException<DeleteStoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStoryRequest](src/ShortcutSoftware/Requests/StoriesApi/DeleteStoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteStoryError](src/ShortcutSoftware/Errors/DeleteStoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteStoryComment(DeleteStoryCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a Comment from any story.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StoriesApi.DeleteStoryComment(new DeleteStoryCommentRequest
    {
        StoryPublicId = 1L,
        CommentPublicId = 1L,
    });
}
catch (ApiException<DeleteStoryCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStoryCommentRequest](src/ShortcutSoftware/Requests/StoriesApi/DeleteStoryCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteStoryCommentError](src/ShortcutSoftware/Errors/DeleteStoryCommentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteStoryReaction(DeleteStoryReactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a reaction from any story comment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StoriesApi.DeleteStoryReaction(new DeleteStoryReactionRequest
    {
        StoryPublicId = 1L,
        CommentPublicId = 1L,
        ContentType = ContentType.ApplicationJson,
    });
}
catch (ApiException<DeleteStoryReactionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStoryReactionRequest](src/ShortcutSoftware/Requests/StoriesApi/DeleteStoryReactionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteStoryReactionError](src/ShortcutSoftware/Errors/DeleteStoryReactionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteTask(DeleteTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete Task can be used to delete any previously created Task on a Story.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StoriesApi.DeleteTask(new DeleteTaskRequest { StoryPublicId = 1L, TaskPublicId = 1L });
}
catch (ApiException<DeleteTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTaskRequest](src/ShortcutSoftware/Requests/StoriesApi/DeleteTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteTaskError](src/ShortcutSoftware/Errors/DeleteTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoriesResponse&gt; GetStory(GetStoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Story returns information about a chosen Story.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.GetStory(new GetStoryRequest { StoryPublicId = 1L });
    // TODO: Handle 'response' of type ApiV3StoriesResponse
}
catch (ApiException<GetStoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStoryRequest](src/ShortcutSoftware/Requests/StoriesApi/GetStoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoriesResponse](src/ShortcutSoftware/Models/ApiV3StoriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetStoryError](src/ShortcutSoftware/Errors/GetStoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoriesCommentsResponse&gt; GetStoryComment(GetStoryCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Comment is used to get Comment information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.GetStoryComment(new GetStoryCommentRequest
    {
        StoryPublicId = 1L,
        CommentPublicId = 1L,
    });
    // TODO: Handle 'response' of type ApiV3StoriesCommentsResponse
}
catch (ApiException<GetStoryCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStoryCommentRequest](src/ShortcutSoftware/Requests/StoriesApi/GetStoryCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoriesCommentsResponse](src/ShortcutSoftware/Models/ApiV3StoriesCommentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetStoryCommentError](src/ShortcutSoftware/Errors/GetStoryCommentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoriesTasksResponse&gt; GetTask(GetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a chosen Task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.GetTask(new GetTaskRequest { StoryPublicId = 1L, TaskPublicId = 1L });
    // TODO: Handle 'response' of type ApiV3StoriesTasksResponse
}
catch (ApiException<GetTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTaskRequest](src/ShortcutSoftware/Requests/StoriesApi/GetTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoriesTasksResponse](src/ShortcutSoftware/Models/ApiV3StoriesTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetTaskError](src/ShortcutSoftware/Errors/GetTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StoryComment&gt;&gt; ListStoryComment(ListStoryCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists Comments associated with a Story

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.ListStoryComment(new ListStoryCommentRequest { StoryPublicId = 1L });
    // TODO: Handle 'response' of type IReadOnlyList<StoryComment>
}
catch (ApiException<ListStoryCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStoryCommentRequest](src/ShortcutSoftware/Requests/StoriesApi/ListStoryCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StoryComment](src/ShortcutSoftware/Models/StoryComment.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListStoryCommentError](src/ShortcutSoftware/Errors/ListStoryCommentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StorySlim&gt;&gt; ListStorySubTasks(ListStorySubTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Story Sub tasks returns a list of all Sub-task Stories for a given parent Story.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.ListStorySubTasks(new ListStorySubTasksRequest { StoryPublicId = 1L });
    // TODO: Handle 'response' of type IReadOnlyList<StorySlim>
}
catch (ApiException<ListStorySubTasksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStorySubTasksRequest](src/ShortcutSoftware/Requests/StoriesApi/ListStorySubTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StorySlim](src/ShortcutSoftware/Models/StorySlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListStorySubTasksError](src/ShortcutSoftware/Errors/ListStorySubTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StorySlim&gt;&gt; QueryStories(QueryStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search Stories lets you search Stories based on desired parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.QueryStories(new QueryStoriesRequest { Body = new SearchStories() });
    // TODO: Handle 'response' of type IReadOnlyList<StorySlim>
}
catch (ApiException<QueryStoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[QueryStoriesRequest](src/ShortcutSoftware/Requests/StoriesApi/QueryStoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StorySlim](src/ShortcutSoftware/Models/StorySlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[QueryStoriesError](src/ShortcutSoftware/Errors/QueryStoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;History&gt;&gt; StoryHistory(StoryHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.StoryHistory(new StoryHistoryRequest { StoryPublicId = 1L });
    // TODO: Handle 'response' of type IReadOnlyList<History>
}
catch (ApiException<StoryHistoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StoryHistoryRequest](src/ShortcutSoftware/Requests/StoriesApi/StoryHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[History](src/ShortcutSoftware/Models/History.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[StoryHistoryError](src/ShortcutSoftware/Errors/StoryHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoriesCommentsUnlinkFromSlackResponse&gt; UnlinkCommentThreadFromSlack(UnlinkCommentThreadFromSlackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unlinks a Comment from its linked Slack thread (Comment replies and Slack replies will no longer be synced)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.UnlinkCommentThreadFromSlack(new UnlinkCommentThreadFromSlackRequest
    {
        StoryPublicId = 1L,
        CommentPublicId = 1L,
    });
    // TODO: Handle 'response' of type ApiV3StoriesCommentsUnlinkFromSlackResponse
}
catch (ApiException<UnlinkCommentThreadFromSlackError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnlinkCommentThreadFromSlackRequest](src/ShortcutSoftware/Requests/StoriesApi/UnlinkCommentThreadFromSlackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoriesCommentsUnlinkFromSlackResponse](src/ShortcutSoftware/Models/ApiV3StoriesCommentsUnlinkFromSlackResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UnlinkCommentThreadFromSlackError](src/ShortcutSoftware/Errors/UnlinkCommentThreadFromSlackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;StorySlim&gt;&gt; UpdateMultipleStories(UpdateMultipleStoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Multiple Stories allows you to make changes to numerous stories at once.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.UpdateMultipleStories(new UpdateMultipleStoriesRequest
    {
        Body = new UpdateStories { StoryIds = [1L] },
    });
    // TODO: Handle 'response' of type IReadOnlyList<StorySlim>
}
catch (ApiException<UpdateMultipleStoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMultipleStoriesRequest](src/ShortcutSoftware/Requests/StoriesApi/UpdateMultipleStoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[StorySlim](src/ShortcutSoftware/Models/StorySlim.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateMultipleStoriesError](src/ShortcutSoftware/Errors/UpdateMultipleStoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoriesResponse&gt; UpdateStory(UpdateStoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Story can be used to update Story properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.UpdateStory(new UpdateStoryRequest
    {
        StoryPublicId = 1L,
        Body = new UpdateStory(),
    });
    // TODO: Handle 'response' of type ApiV3StoriesResponse
}
catch (ApiException<UpdateStoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStoryRequest](src/ShortcutSoftware/Requests/StoriesApi/UpdateStoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoriesResponse](src/ShortcutSoftware/Models/ApiV3StoriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateStoryError](src/ShortcutSoftware/Errors/UpdateStoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoriesCommentsResponse&gt; UpdateStoryComment(UpdateStoryCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Comment replaces the text of the existing Comment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.UpdateStoryComment(new UpdateStoryCommentRequest
    {
        StoryPublicId = 1L,
        CommentPublicId = 1L,
        Body = new UpdateStoryComment { Text = "some example string" },
    });
    // TODO: Handle 'response' of type ApiV3StoriesCommentsResponse
}
catch (ApiException<UpdateStoryCommentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStoryCommentRequest](src/ShortcutSoftware/Requests/StoriesApi/UpdateStoryCommentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoriesCommentsResponse](src/ShortcutSoftware/Models/ApiV3StoriesCommentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateStoryCommentError](src/ShortcutSoftware/Errors/UpdateStoryCommentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoriesTasksResponse&gt; UpdateTask(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update Task can be used to update Task properties.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoriesApi.UpdateTask(new UpdateTaskRequest
    {
        StoryPublicId = 1L,
        TaskPublicId = 1L,
        Body = new UpdateTask(),
    });
    // TODO: Handle 'response' of type ApiV3StoriesTasksResponse
}
catch (ApiException<UpdateTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTaskRequest](src/ShortcutSoftware/Requests/StoriesApi/UpdateTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoriesTasksResponse](src/ShortcutSoftware/Models/ApiV3StoriesTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateTaskError](src/ShortcutSoftware/Errors/UpdateTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StoryLinks

> Source: [StoryLinks](src/ShortcutSoftware/Api/StoryLinks.cs)

<details>
<summary><code>Task&lt;ApiV3StoryLinksResponse&gt; CreateStoryLink(CreateStoryLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Story Links (called Story Relationships in the UI) allow you create semantic relationships between two stories. The parameters read like an active voice grammatical sentence: subject -> verb -> object.

The subject story acts on the object Story; the object story is the direct object of the sentence.

The subject story "blocks", "duplicates", or "relates to" the object story. Examples:
- "story 5 blocks story 6” -- story 6 is now "blocked" until story 5 is moved to a Done workflow state.
- "story 2 duplicates story 1” -- Story 2 represents the same body of work as Story 1 (and should probably be archived).
- "story 7 relates to story 3”

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoryLinks.CreateStoryLink(new CreateStoryLinkRequest
    {
        Body = new CreateStoryLink { Verb = Verb.Blocks, SubjectId = 1L, ObjectId = 1L },
    });
    // TODO: Handle 'response' of type ApiV3StoryLinksResponse
}
catch (ApiException<CreateStoryLinkError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStoryLinkRequest](src/ShortcutSoftware/Requests/StoryLinks/CreateStoryLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoryLinksResponse](src/ShortcutSoftware/Models/ApiV3StoryLinksResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[CreateStoryLinkError](src/ShortcutSoftware/Errors/CreateStoryLinkError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteStoryLink(DeleteStoryLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the relationship between the stories for the given Story Link.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StoryLinks.DeleteStoryLink(new DeleteStoryLinkRequest { StoryLinkPublicId = 1L });
}
catch (ApiException<DeleteStoryLinkError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStoryLinkRequest](src/ShortcutSoftware/Requests/StoryLinks/DeleteStoryLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[DeleteStoryLinkError](src/ShortcutSoftware/Errors/DeleteStoryLinkError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoryLinksResponse&gt; GetStoryLink(GetStoryLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the stories and their relationship for the given Story Link.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoryLinks.GetStoryLink(new GetStoryLinkRequest { StoryLinkPublicId = 1L });
    // TODO: Handle 'response' of type ApiV3StoryLinksResponse
}
catch (ApiException<GetStoryLinkError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStoryLinkRequest](src/ShortcutSoftware/Requests/StoryLinks/GetStoryLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoryLinksResponse](src/ShortcutSoftware/Models/ApiV3StoryLinksResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetStoryLinkError](src/ShortcutSoftware/Errors/GetStoryLinkError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApiV3StoryLinksResponse&gt; UpdateStoryLink(UpdateStoryLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the stories and/or the relationship for the given Story Link.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StoryLinks.UpdateStoryLink(new UpdateStoryLinkRequest
    {
        StoryLinkPublicId = 1L,
        Body = new UpdateStoryLink(),
    });
    // TODO: Handle 'response' of type ApiV3StoryLinksResponse
}
catch (ApiException<UpdateStoryLinkError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStoryLinkRequest](src/ShortcutSoftware/Requests/StoryLinks/UpdateStoryLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3StoryLinksResponse](src/ShortcutSoftware/Models/ApiV3StoryLinksResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[UpdateStoryLinkError](src/ShortcutSoftware/Errors/UpdateStoryLinkError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Workflows

> Source: [Workflows](src/ShortcutSoftware/Api/Workflows.cs)

<details>
<summary><code>Task&lt;ApiV3WorkflowsResponse&gt; GetWorkflow(GetWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Workflow returns information about a chosen Workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflows.GetWorkflow(new GetWorkflowRequest { WorkflowPublicId = 1L });
    // TODO: Handle 'response' of type ApiV3WorkflowsResponse
}
catch (ApiException<GetWorkflowError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkflowRequest](src/ShortcutSoftware/Requests/Workflows/GetWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApiV3WorkflowsResponse](src/ShortcutSoftware/Models/ApiV3WorkflowsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[GetWorkflowError](src/ShortcutSoftware/Errors/GetWorkflowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Workflow&gt;&gt; ListWorkflows(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all Workflows in the Workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflows.ListWorkflows();
    // TODO: Handle 'response' of type IReadOnlyList<Workflow>
}
catch (ApiException<ListWorkflowsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Workflow](src/ShortcutSoftware/Models/Workflow.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ShortcutSoftware/Core/Exceptions/ApiException.cs)&lt;[ListWorkflowsError](src/ShortcutSoftware/Errors/ListWorkflowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

