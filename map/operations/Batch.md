<!-- Generated file — do not edit; regenerated with the SDK. -->

# Batch — operations

Accessor: `client.Batch` · Source: `src/AmazonDynamodb/Api/Batch.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchExecuteStatement

- **Auth**: `options.Sigv4`
- **Signature**: `BatchExecuteStatement(BatchExecuteStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchExecuteStatementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchExecuteStatementRequest` | `src/AmazonDynamodb/Requests/Batch/BatchExecuteStatementRequest.cs` |
| `XAmzTargetAmazonDynamoDbBatchApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbBatchApi.cs` |
| `BatchExecuteStatementError` | `src/AmazonDynamodb/Errors/BatchExecuteStatementError.cs` |

### BatchGetItem

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetItem(BatchGetItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchGetItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetItemRequest` | `src/AmazonDynamodb/Requests/Batch/BatchGetItemRequest.cs` |
| `XAmzTargetBatchGetItem` | `src/AmazonDynamodb/Models/Enums/XAmzTargetBatchGetItem.cs` |
| `BatchGetItemError` | `src/AmazonDynamodb/Errors/BatchGetItemError.cs` |

### BatchWriteItem

- **Auth**: `options.Sigv4`
- **Signature**: `BatchWriteItem(BatchWriteItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchWriteItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchWriteItemRequest` | `src/AmazonDynamodb/Requests/Batch/BatchWriteItemRequest.cs` |
| `XAmzTargetBatchWriteItem` | `src/AmazonDynamodb/Models/Enums/XAmzTargetBatchWriteItem.cs` |
| `BatchWriteItemError` | `src/AmazonDynamodb/Errors/BatchWriteItemError.cs` |

