<!-- Generated file — do not edit; regenerated with the SDK. -->

# Queries — operations

Accessor: `client.Queries` · Source: `src/AmazonDynamodb/Api/Queries.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ExecuteStatement

- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteStatement(ExecuteStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExecuteStatementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteStatementRequest` | `src/AmazonDynamodb/Requests/Queries/ExecuteStatementRequest.cs` |
| `XAmzTargetAmazonDynamoDbQueriesApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbQueriesApi.cs` |
| `ExecuteStatementError` | `src/AmazonDynamodb/Errors/ExecuteStatementError.cs` |

### ExecuteTransaction

- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteTransaction(ExecuteTransactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExecuteTransactionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteTransactionRequest` | `src/AmazonDynamodb/Requests/Queries/ExecuteTransactionRequest.cs` |
| `XAmzTargetExecuteTransaction` | `src/AmazonDynamodb/Models/Enums/XAmzTargetExecuteTransaction.cs` |
| `ExecuteTransactionError` | `src/AmazonDynamodb/Errors/ExecuteTransactionError.cs` |

### Query2

- **Auth**: `options.Sigv4`
- **Signature**: `Query2(Query2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<Query2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Query2Request` | `src/AmazonDynamodb/Requests/Queries/Query2Request.cs` |
| `XAmzTargetQuery` | `src/AmazonDynamodb/Models/Enums/XAmzTargetQuery.cs` |
| `Query2Error` | `src/AmazonDynamodb/Errors/Query2Error.cs` |

### Scan2

- **Auth**: `options.Sigv4`
- **Signature**: `Scan2(Scan2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<Scan2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Scan2Request` | `src/AmazonDynamodb/Requests/Queries/Scan2Request.cs` |
| `XAmzTargetScan` | `src/AmazonDynamodb/Models/Enums/XAmzTargetScan.cs` |
| `Scan2Error` | `src/AmazonDynamodb/Errors/Scan2Error.cs` |

