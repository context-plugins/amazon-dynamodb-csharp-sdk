<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tables — operations

Accessor: `client.Tables` · Source: `src/AmazonDynamodb/Api/Tables.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTable

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTable(CreateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTableRequest` | `src/AmazonDynamodb/Requests/Tables/CreateTableRequest.cs` |
| `XAmzTargetAmazonDynamoDbTablesApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbTablesApi.cs` |
| `CreateTableError` | `src/AmazonDynamodb/Errors/CreateTableError.cs` |

### DeleteTable

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTable(DeleteTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTableRequest` | `src/AmazonDynamodb/Requests/Tables/DeleteTableRequest.cs` |
| `XAmzTargetDeleteTable` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDeleteTable.cs` |
| `DeleteTableError` | `src/AmazonDynamodb/Errors/DeleteTableError.cs` |

### DescribeEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEndpoints(DescribeEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEndpointsRequest` | `src/AmazonDynamodb/Requests/Tables/DescribeEndpointsRequest.cs` |
| `XAmzTargetDescribeEndpoints` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeEndpoints.cs` |

### DescribeLimits

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLimits(DescribeLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLimitsRequest` | `src/AmazonDynamodb/Requests/Tables/DescribeLimitsRequest.cs` |
| `XAmzTargetDescribeLimits` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeLimits.cs` |
| `DescribeLimitsError` | `src/AmazonDynamodb/Errors/DescribeLimitsError.cs` |

### DescribeTable

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTable(DescribeTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTableRequest` | `src/AmazonDynamodb/Requests/Tables/DescribeTableRequest.cs` |
| `XAmzTargetDescribeTable` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeTable.cs` |
| `DescribeTableError` | `src/AmazonDynamodb/Errors/DescribeTableError.cs` |

### DescribeTableReplicaAutoScaling

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTableReplicaAutoScaling(DescribeTableReplicaAutoScalingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTableReplicaAutoScalingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTableReplicaAutoScalingRequest` | `src/AmazonDynamodb/Requests/Tables/DescribeTableReplicaAutoScalingRequest.cs` |
| `XAmzTargetDescribeTableReplicaAutoScaling` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeTableReplicaAutoScaling.cs` |
| `DescribeTableReplicaAutoScalingError` | `src/AmazonDynamodb/Errors/DescribeTableReplicaAutoScalingError.cs` |

### ExportTableToPointInTime2

- **Auth**: `options.Sigv4`
- **Signature**: `ExportTableToPointInTime2(ExportTableToPointInTime2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExportTableToPointInTime2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportTableToPointInTime2Request` | `src/AmazonDynamodb/Requests/Tables/ExportTableToPointInTime2Request.cs` |
| `XAmzTargetExportTableToPointInTime` | `src/AmazonDynamodb/Models/Enums/XAmzTargetExportTableToPointInTime.cs` |
| `ExportTableToPointInTime2Error` | `src/AmazonDynamodb/Errors/ExportTableToPointInTime2Error.cs` |

### ImportTable2

- **Auth**: `options.Sigv4`
- **Signature**: `ImportTable2(ImportTable2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ImportTable2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportTable2Request` | `src/AmazonDynamodb/Requests/Tables/ImportTable2Request.cs` |
| `XAmzTargetImportTable` | `src/AmazonDynamodb/Models/Enums/XAmzTargetImportTable.cs` |
| `ImportTable2Error` | `src/AmazonDynamodb/Errors/ImportTable2Error.cs` |

### ListTables

- **Auth**: `options.Sigv4`
- **Signature**: `ListTables(ListTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTablesRequest` | `src/AmazonDynamodb/Requests/Tables/ListTablesRequest.cs` |
| `XAmzTargetListTables` | `src/AmazonDynamodb/Models/Enums/XAmzTargetListTables.cs` |
| `ListTablesError` | `src/AmazonDynamodb/Errors/ListTablesError.cs` |

### RestoreTableFromBackup2

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreTableFromBackup2(RestoreTableFromBackup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RestoreTableFromBackup2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreTableFromBackup2Request` | `src/AmazonDynamodb/Requests/Tables/RestoreTableFromBackup2Request.cs` |
| `XAmzTargetRestoreTableFromBackup` | `src/AmazonDynamodb/Models/Enums/XAmzTargetRestoreTableFromBackup.cs` |
| `RestoreTableFromBackup2Error` | `src/AmazonDynamodb/Errors/RestoreTableFromBackup2Error.cs` |

### RestoreTableToPointInTime2

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreTableToPointInTime2(RestoreTableToPointInTime2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RestoreTableToPointInTime2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreTableToPointInTime2Request` | `src/AmazonDynamodb/Requests/Tables/RestoreTableToPointInTime2Request.cs` |
| `XAmzTargetRestoreTableToPointInTime` | `src/AmazonDynamodb/Models/Enums/XAmzTargetRestoreTableToPointInTime.cs` |
| `RestoreTableToPointInTime2Error` | `src/AmazonDynamodb/Errors/RestoreTableToPointInTime2Error.cs` |

### UpdateTable

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTable(UpdateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTableRequest` | `src/AmazonDynamodb/Requests/Tables/UpdateTableRequest.cs` |
| `XAmzTargetUpdateTable` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateTable.cs` |
| `UpdateTableError` | `src/AmazonDynamodb/Errors/UpdateTableError.cs` |

### UpdateTableReplicaAutoScaling

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTableReplicaAutoScaling(UpdateTableReplicaAutoScalingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateTableReplicaAutoScalingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTableReplicaAutoScalingRequest` | `src/AmazonDynamodb/Requests/Tables/UpdateTableReplicaAutoScalingRequest.cs` |
| `XAmzTargetUpdateTableReplicaAutoScaling` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateTableReplicaAutoScaling.cs` |
| `UpdateTableReplicaAutoScalingError` | `src/AmazonDynamodb/Errors/UpdateTableReplicaAutoScalingError.cs` |

