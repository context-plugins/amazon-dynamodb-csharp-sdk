<!-- Generated file — do not edit; regenerated with the SDK. -->

# Items — operations

Accessor: `client.Items` · Source: `src/AmazonDynamodb/Api/Items.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetItem2

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetItem2(BatchGetItem2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchGetItem2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetItem2Request` | `src/AmazonDynamodb/Requests/Items/BatchGetItem2Request.cs` |
| `XAmzTargetBatchGetItem` | `src/AmazonDynamodb/Models/Enums/XAmzTargetBatchGetItem.cs` |
| `BatchGetItem2Error` | `src/AmazonDynamodb/Errors/BatchGetItem2Error.cs` |

### DeleteItem

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteItem(DeleteItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteItemRequest` | `src/AmazonDynamodb/Requests/Items/DeleteItemRequest.cs` |
| `XAmzTargetDeleteItem` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDeleteItem.cs` |
| `DeleteItemError` | `src/AmazonDynamodb/Errors/DeleteItemError.cs` |

### GetItem

- **Auth**: `options.Sigv4`
- **Signature**: `GetItem(GetItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetItemRequest` | `src/AmazonDynamodb/Requests/Items/GetItemRequest.cs` |
| `XAmzTargetGetItem` | `src/AmazonDynamodb/Models/Enums/XAmzTargetGetItem.cs` |
| `GetItemError` | `src/AmazonDynamodb/Errors/GetItemError.cs` |

### PutItem

- **Auth**: `options.Sigv4`
- **Signature**: `PutItem(PutItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutItemRequest` | `src/AmazonDynamodb/Requests/Items/PutItemRequest.cs` |
| `XAmzTargetPutItem` | `src/AmazonDynamodb/Models/Enums/XAmzTargetPutItem.cs` |
| `PutItemError` | `src/AmazonDynamodb/Errors/PutItemError.cs` |

### UpdateItem

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateItem(UpdateItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateItemRequest` | `src/AmazonDynamodb/Requests/Items/UpdateItemRequest.cs` |
| `XAmzTargetUpdateItem` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateItem.cs` |
| `UpdateItemError` | `src/AmazonDynamodb/Errors/UpdateItemError.cs` |

