<!-- Generated file — do not edit; regenerated with the SDK. -->

# Transactions — operations

Accessor: `client.Transactions` · Source: `src/AmazonDynamodb/Api/Transactions.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ExecuteTransaction2

- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteTransaction2(ExecuteTransaction2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExecuteTransaction2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteTransaction2Request` | `src/AmazonDynamodb/Requests/Transactions/ExecuteTransaction2Request.cs` |
| `XAmzTargetExecuteTransaction` | `src/AmazonDynamodb/Models/Enums/XAmzTargetExecuteTransaction.cs` |
| `ExecuteTransaction2Error` | `src/AmazonDynamodb/Errors/ExecuteTransaction2Error.cs` |

### TransactGetItems2

- **Auth**: `options.Sigv4`
- **Signature**: `TransactGetItems2(TransactGetItems2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TransactGetItems2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TransactGetItems2Request` | `src/AmazonDynamodb/Requests/Transactions/TransactGetItems2Request.cs` |
| `XAmzTargetTransactGetItems` | `src/AmazonDynamodb/Models/Enums/XAmzTargetTransactGetItems.cs` |
| `TransactGetItems2Error` | `src/AmazonDynamodb/Errors/TransactGetItems2Error.cs` |

### TransactWriteItems2

- **Auth**: `options.Sigv4`
- **Signature**: `TransactWriteItems2(TransactWriteItems2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TransactWriteItems2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TransactWriteItems2Request` | `src/AmazonDynamodb/Requests/Transactions/TransactWriteItems2Request.cs` |
| `XAmzTargetTransactWriteItems` | `src/AmazonDynamodb/Models/Enums/XAmzTargetTransactWriteItems.cs` |
| `TransactWriteItems2Error` | `src/AmazonDynamodb/Errors/TransactWriteItems2Error.cs` |

