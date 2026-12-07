<!-- Generated file — do not edit; regenerated with the SDK. -->

# BulkOperation — operations

Accessor: `client.BulkOperation` · Source: `src/AmazonDynamodb/Api/BulkOperation.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelBulkOperation

- **Auth**: `options.Sigv4`
- **Signature**: `CancelBulkOperation(CancelBulkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelBulkOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelBulkOperationRequest` | `src/AmazonDynamodb/Requests/BulkOperation/CancelBulkOperationRequest.cs` |
| `XAmzTargetAmazonDynamoDbBulkOperationApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbBulkOperationApi.cs` |
| `CancelBulkOperationError` | `src/AmazonDynamodb/Errors/CancelBulkOperationError.cs` |

### DecreaseReplicationFactor

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DecreaseReplicationFactor(DecreaseReplicationFactorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DecreaseReplicationFactorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DecreaseReplicationFactorOperationRequest` | `src/AmazonDynamodb/Requests/BulkOperation/DecreaseReplicationFactorOperationRequest.cs` |
| `XAmzTargetDecreaseReplicationFactor` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDecreaseReplicationFactor.cs` |
| `DecreaseReplicationFactorError` | `src/AmazonDynamodb/Errors/DecreaseReplicationFactorError.cs` |

### DescribeBulkOperation

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeBulkOperation(DescribeBulkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeBulkOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeBulkOperationRequest` | `src/AmazonDynamodb/Requests/BulkOperation/DescribeBulkOperationRequest.cs` |
| `XAmzTargetDescribeBulkOperation` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeBulkOperation.cs` |
| `DescribeBulkOperationError` | `src/AmazonDynamodb/Errors/DescribeBulkOperationError.cs` |

### IncreaseReplicationFactor

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `IncreaseReplicationFactor(IncreaseReplicationFactorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<IncreaseReplicationFactorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IncreaseReplicationFactorOperationRequest` | `src/AmazonDynamodb/Requests/BulkOperation/IncreaseReplicationFactorOperationRequest.cs` |
| `XAmzTargetIncreaseReplicationFactor` | `src/AmazonDynamodb/Models/Enums/XAmzTargetIncreaseReplicationFactor.cs` |
| `IncreaseReplicationFactorError` | `src/AmazonDynamodb/Errors/IncreaseReplicationFactorError.cs` |

### ListBulkOperations

- **Auth**: `options.Sigv4`
- **Signature**: `ListBulkOperations(ListBulkOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListBulkOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [421] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBulkOperationsRequest` | `src/AmazonDynamodb/Requests/BulkOperation/ListBulkOperationsRequest.cs` |
| `XAmzTargetListBulkOperations` | `src/AmazonDynamodb/Models/Enums/XAmzTargetListBulkOperations.cs` |
| `ListBulkOperationsError` | `src/AmazonDynamodb/Errors/ListBulkOperationsError.cs` |

### Query

- **Auth**: `options.Sigv4`
- **Signature**: `Query(QueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<QueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `QueryRequest` | `src/AmazonDynamodb/Requests/BulkOperation/QueryRequest.cs` |
| `XAmzTargetQuery` | `src/AmazonDynamodb/Models/Enums/XAmzTargetQuery.cs` |
| `QueryError` | `src/AmazonDynamodb/Errors/QueryError.cs` |

### RebootNode

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `RebootNode(RebootNodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RebootNodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RebootNodeOperationRequest` | `src/AmazonDynamodb/Requests/BulkOperation/RebootNodeOperationRequest.cs` |
| `XAmzTargetRebootNode` | `src/AmazonDynamodb/Models/Enums/XAmzTargetRebootNode.cs` |
| `RebootNodeError` | `src/AmazonDynamodb/Errors/RebootNodeError.cs` |

### Scan

- **Auth**: `options.Sigv4`
- **Signature**: `Scan(ScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ScanError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScanRequest` | `src/AmazonDynamodb/Requests/BulkOperation/ScanRequest.cs` |
| `XAmzTargetScan` | `src/AmazonDynamodb/Models/Enums/XAmzTargetScan.cs` |
| `ScanError` | `src/AmazonDynamodb/Errors/ScanError.cs` |

### TransactGetItems

- **Auth**: `options.Sigv4`
- **Signature**: `TransactGetItems(TransactGetItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TransactGetItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TransactGetItemsRequest` | `src/AmazonDynamodb/Requests/BulkOperation/TransactGetItemsRequest.cs` |
| `XAmzTargetTransactGetItems` | `src/AmazonDynamodb/Models/Enums/XAmzTargetTransactGetItems.cs` |
| `TransactGetItemsError` | `src/AmazonDynamodb/Errors/TransactGetItemsError.cs` |

### TransactWriteItems

- **Auth**: `options.Sigv4`
- **Signature**: `TransactWriteItems(TransactWriteItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TransactWriteItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TransactWriteItemsRequest` | `src/AmazonDynamodb/Requests/BulkOperation/TransactWriteItemsRequest.cs` |
| `XAmzTargetTransactWriteItems` | `src/AmazonDynamodb/Models/Enums/XAmzTargetTransactWriteItems.cs` |
| `TransactWriteItemsError` | `src/AmazonDynamodb/Errors/TransactWriteItemsError.cs` |

