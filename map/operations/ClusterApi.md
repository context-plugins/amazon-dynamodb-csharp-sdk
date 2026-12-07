<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClusterApi — operations

Accessor: `client.ClusterApi` · Source: `src/AmazonDynamodb/Api/ClusterApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCluster

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateCluster(CreateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateClusterOperationRequest` | `src/AmazonDynamodb/Requests/ClusterApi/CreateClusterOperationRequest.cs` |
| `XAmzTargetAmazonDynamoDbClusterApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbClusterApi.cs` |
| `CreateClusterError` | `src/AmazonDynamodb/Errors/CreateClusterError.cs` |

### DeleteCluster

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCluster(DeleteClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteClusterOperationRequest` | `src/AmazonDynamodb/Requests/ClusterApi/DeleteClusterOperationRequest.cs` |
| `XAmzTargetDeleteCluster` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDeleteCluster.cs` |
| `DeleteClusterError` | `src/AmazonDynamodb/Errors/DeleteClusterError.cs` |

### DescribeClusters

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeClusters(DescribeClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeClustersOperationRequest` | `src/AmazonDynamodb/Requests/ClusterApi/DescribeClustersOperationRequest.cs` |
| `XAmzTargetDescribeClusters` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeClusters.cs` |
| `DescribeClustersError` | `src/AmazonDynamodb/Errors/DescribeClustersError.cs` |

### UpdateCluster

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCluster(UpdateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateClusterOperationRequest` | `src/AmazonDynamodb/Requests/ClusterApi/UpdateClusterOperationRequest.cs` |
| `XAmzTargetUpdateCluster` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateCluster.cs` |
| `UpdateClusterError` | `src/AmazonDynamodb/Errors/UpdateClusterError.cs` |

