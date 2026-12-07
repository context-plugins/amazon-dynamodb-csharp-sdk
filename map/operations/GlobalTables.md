<!-- Generated file — do not edit; regenerated with the SDK. -->

# GlobalTables — operations

Accessor: `client.GlobalTables` · Source: `src/AmazonDynamodb/Api/GlobalTables.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGlobalTable

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGlobalTable(CreateGlobalTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateGlobalTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGlobalTableRequest` | `src/AmazonDynamodb/Requests/GlobalTables/CreateGlobalTableRequest.cs` |
| `XAmzTargetAmazonDynamoDbGlobalTablesApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbGlobalTablesApi.cs` |
| `CreateGlobalTableError` | `src/AmazonDynamodb/Errors/CreateGlobalTableError.cs` |

### DescribeGlobalTable

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGlobalTable(DescribeGlobalTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGlobalTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGlobalTableRequest` | `src/AmazonDynamodb/Requests/GlobalTables/DescribeGlobalTableRequest.cs` |
| `XAmzTargetDescribeGlobalTable` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeGlobalTable.cs` |
| `DescribeGlobalTableError` | `src/AmazonDynamodb/Errors/DescribeGlobalTableError.cs` |

### DescribeGlobalTableSettings

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGlobalTableSettings(DescribeGlobalTableSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGlobalTableSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGlobalTableSettingsRequest` | `src/AmazonDynamodb/Requests/GlobalTables/DescribeGlobalTableSettingsRequest.cs` |
| `XAmzTargetDescribeGlobalTableSettings` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeGlobalTableSettings.cs` |
| `DescribeGlobalTableSettingsError` | `src/AmazonDynamodb/Errors/DescribeGlobalTableSettingsError.cs` |

### ListGlobalTables

- **Auth**: `options.Sigv4`
- **Signature**: `ListGlobalTables(ListGlobalTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListGlobalTablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGlobalTablesRequest` | `src/AmazonDynamodb/Requests/GlobalTables/ListGlobalTablesRequest.cs` |
| `XAmzTargetListGlobalTables` | `src/AmazonDynamodb/Models/Enums/XAmzTargetListGlobalTables.cs` |
| `ListGlobalTablesError` | `src/AmazonDynamodb/Errors/ListGlobalTablesError.cs` |

### UpdateGlobalTable

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGlobalTable(UpdateGlobalTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateGlobalTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGlobalTableRequest` | `src/AmazonDynamodb/Requests/GlobalTables/UpdateGlobalTableRequest.cs` |
| `XAmzTargetUpdateGlobalTable` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateGlobalTable.cs` |
| `UpdateGlobalTableError` | `src/AmazonDynamodb/Errors/UpdateGlobalTableError.cs` |

### UpdateGlobalTableSettings

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGlobalTableSettings(UpdateGlobalTableSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateGlobalTableSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGlobalTableSettingsRequest` | `src/AmazonDynamodb/Requests/GlobalTables/UpdateGlobalTableSettingsRequest.cs` |
| `XAmzTargetUpdateGlobalTableSettings` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateGlobalTableSettings.cs` |
| `UpdateGlobalTableSettingsError` | `src/AmazonDynamodb/Errors/UpdateGlobalTableSettingsError.cs` |

