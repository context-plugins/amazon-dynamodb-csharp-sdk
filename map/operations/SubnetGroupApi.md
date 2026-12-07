<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubnetGroupApi — operations

Accessor: `client.SubnetGroupApi` · Source: `src/AmazonDynamodb/Api/SubnetGroupApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSubnetGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateSubnetGroup(CreateSubnetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSubnetGroupOperationRequest` | `src/AmazonDynamodb/Requests/SubnetGroupApi/CreateSubnetGroupOperationRequest.cs` |
| `XAmzTargetAmazonDynamoDbSubnetGroupApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbSubnetGroupApi.cs` |
| `CreateSubnetGroupError` | `src/AmazonDynamodb/Errors/CreateSubnetGroupError.cs` |

### DeleteSubnetGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSubnetGroup(DeleteSubnetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSubnetGroupOperationRequest` | `src/AmazonDynamodb/Requests/SubnetGroupApi/DeleteSubnetGroupOperationRequest.cs` |
| `XAmzTargetDeleteSubnetGroup` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDeleteSubnetGroup.cs` |
| `DeleteSubnetGroupError` | `src/AmazonDynamodb/Errors/DeleteSubnetGroupError.cs` |

### DescribeSubnetGroups

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSubnetGroups(DescribeSubnetGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeSubnetGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSubnetGroupsOperationRequest` | `src/AmazonDynamodb/Requests/SubnetGroupApi/DescribeSubnetGroupsOperationRequest.cs` |
| `XAmzTargetDescribeSubnetGroups` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeSubnetGroups.cs` |
| `DescribeSubnetGroupsError` | `src/AmazonDynamodb/Errors/DescribeSubnetGroupsError.cs` |

### UpdateSubnetGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSubnetGroup(UpdateSubnetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSubnetGroupOperationRequest` | `src/AmazonDynamodb/Requests/SubnetGroupApi/UpdateSubnetGroupOperationRequest.cs` |
| `XAmzTargetUpdateSubnetGroup` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateSubnetGroup.cs` |
| `UpdateSubnetGroupError` | `src/AmazonDynamodb/Errors/UpdateSubnetGroupError.cs` |

