<!-- Generated file — do not edit; regenerated with the SDK. -->

# ExportsImports — operations

Accessor: `client.ExportsImports` · Source: `src/AmazonDynamodb/Api/ExportsImports.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeExport

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeExport(DescribeExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeExportRequest` | `src/AmazonDynamodb/Requests/ExportsImports/DescribeExportRequest.cs` |
| `XAmzTargetDescribeExport` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeExport.cs` |
| `DescribeExportError` | `src/AmazonDynamodb/Errors/DescribeExportError.cs` |

### DescribeImport

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeImport(DescribeImportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeImportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeImportRequest` | `src/AmazonDynamodb/Requests/ExportsImports/DescribeImportRequest.cs` |
| `XAmzTargetDescribeImport` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeImport.cs` |
| `DescribeImportError` | `src/AmazonDynamodb/Errors/DescribeImportError.cs` |

### ExportTableToPointInTime

- **Auth**: `options.Sigv4`
- **Signature**: `ExportTableToPointInTime(ExportTableToPointInTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExportTableToPointInTimeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportTableToPointInTimeRequest` | `src/AmazonDynamodb/Requests/ExportsImports/ExportTableToPointInTimeRequest.cs` |
| `XAmzTargetAmazonDynamoDbExportsImportsApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbExportsImportsApi.cs` |
| `ExportTableToPointInTimeError` | `src/AmazonDynamodb/Errors/ExportTableToPointInTimeError.cs` |

### ImportTable

- **Auth**: `options.Sigv4`
- **Signature**: `ImportTable(ImportTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ImportTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportTableRequest` | `src/AmazonDynamodb/Requests/ExportsImports/ImportTableRequest.cs` |
| `XAmzTargetImportTable` | `src/AmazonDynamodb/Models/Enums/XAmzTargetImportTable.cs` |
| `ImportTableError` | `src/AmazonDynamodb/Errors/ImportTableError.cs` |

### ListExports

- **Auth**: `options.Sigv4`
- **Signature**: `ListExports(ListExportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListExportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExportsRequest` | `src/AmazonDynamodb/Requests/ExportsImports/ListExportsRequest.cs` |
| `XAmzTargetListExports` | `src/AmazonDynamodb/Models/Enums/XAmzTargetListExports.cs` |
| `ListExportsError` | `src/AmazonDynamodb/Errors/ListExportsError.cs` |

### ListImports

- **Auth**: `options.Sigv4`
- **Signature**: `ListImports(ListImportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListImportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListImportsRequest` | `src/AmazonDynamodb/Requests/ExportsImports/ListImportsRequest.cs` |
| `XAmzTargetListImports` | `src/AmazonDynamodb/Models/Enums/XAmzTargetListImports.cs` |
| `ListImportsError` | `src/AmazonDynamodb/Errors/ListImportsError.cs` |

