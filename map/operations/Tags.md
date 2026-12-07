<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonDynamodb/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTags

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTags(ListTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsOperationRequest` | `src/AmazonDynamodb/Requests/Tags/ListTagsOperationRequest.cs` |
| `XAmzTargetAmazonDynamoDbTagsApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbTagsApi.cs` |
| `ListTagsError` | `src/AmazonDynamodb/Errors/ListTagsError.cs` |

### ListTagsOfResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsOfResource(ListTagsOfResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsOfResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsOfResourceRequest` | `src/AmazonDynamodb/Requests/Tags/ListTagsOfResourceRequest.cs` |
| `XAmzTargetListTagsOfResource` | `src/AmazonDynamodb/Models/Enums/XAmzTargetListTagsOfResource.cs` |
| `ListTagsOfResourceError` | `src/AmazonDynamodb/Errors/ListTagsOfResourceError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonDynamodb/Requests/Tags/TagResourceRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonDynamodb/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonDynamodb/Errors/TagResourceError.cs` |

