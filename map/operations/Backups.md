<!-- Generated file — do not edit; regenerated with the SDK. -->

# Backups — operations

Accessor: `client.Backups` · Source: `src/AmazonDynamodb/Api/Backups.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBackup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBackup(CreateBackupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateBackupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBackupRequest` | `src/AmazonDynamodb/Requests/Backups/CreateBackupRequest.cs` |
| `XAmzTarget` | `src/AmazonDynamodb/Models/Enums/XAmzTarget.cs` |
| `CreateBackupError` | `src/AmazonDynamodb/Errors/CreateBackupError.cs` |

### DeleteBackup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBackup(DeleteBackupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteBackupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBackupRequest` | `src/AmazonDynamodb/Requests/Backups/DeleteBackupRequest.cs` |
| `XAmzTargetDeleteBackup` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDeleteBackup.cs` |
| `DeleteBackupError` | `src/AmazonDynamodb/Errors/DeleteBackupError.cs` |

### DescribeBackup

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeBackup(DescribeBackupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeBackupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeBackupRequest` | `src/AmazonDynamodb/Requests/Backups/DescribeBackupRequest.cs` |
| `XAmzTargetDescribeBackup` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeBackup.cs` |
| `DescribeBackupError` | `src/AmazonDynamodb/Errors/DescribeBackupError.cs` |

### DescribeContinuousBackups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContinuousBackups(DescribeContinuousBackupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeContinuousBackupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContinuousBackupsRequest` | `src/AmazonDynamodb/Requests/Backups/DescribeContinuousBackupsRequest.cs` |
| `XAmzTargetDescribeContinuousBackups` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeContinuousBackups.cs` |
| `DescribeContinuousBackupsError` | `src/AmazonDynamodb/Errors/DescribeContinuousBackupsError.cs` |

### ListBackups

- **Auth**: `options.Sigv4`
- **Signature**: `ListBackups(ListBackupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListBackupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBackupsRequest` | `src/AmazonDynamodb/Requests/Backups/ListBackupsRequest.cs` |
| `XAmzTargetListBackups` | `src/AmazonDynamodb/Models/Enums/XAmzTargetListBackups.cs` |
| `ListBackupsError` | `src/AmazonDynamodb/Errors/ListBackupsError.cs` |

### RestoreTableFromBackup

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreTableFromBackup(RestoreTableFromBackupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RestoreTableFromBackupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreTableFromBackupRequest` | `src/AmazonDynamodb/Requests/Backups/RestoreTableFromBackupRequest.cs` |
| `XAmzTargetRestoreTableFromBackup` | `src/AmazonDynamodb/Models/Enums/XAmzTargetRestoreTableFromBackup.cs` |
| `RestoreTableFromBackupError` | `src/AmazonDynamodb/Errors/RestoreTableFromBackupError.cs` |

### RestoreTableToPointInTime

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreTableToPointInTime(RestoreTableToPointInTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RestoreTableToPointInTimeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreTableToPointInTimeRequest` | `src/AmazonDynamodb/Requests/Backups/RestoreTableToPointInTimeRequest.cs` |
| `XAmzTargetRestoreTableToPointInTime` | `src/AmazonDynamodb/Models/Enums/XAmzTargetRestoreTableToPointInTime.cs` |
| `RestoreTableToPointInTimeError` | `src/AmazonDynamodb/Errors/RestoreTableToPointInTimeError.cs` |

### UpdateContinuousBackups

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContinuousBackups(UpdateContinuousBackupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateContinuousBackupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContinuousBackupsRequest` | `src/AmazonDynamodb/Requests/Backups/UpdateContinuousBackupsRequest.cs` |
| `XAmzTargetUpdateContinuousBackups` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateContinuousBackups.cs` |
| `UpdateContinuousBackupsError` | `src/AmazonDynamodb/Errors/UpdateContinuousBackupsError.cs` |

