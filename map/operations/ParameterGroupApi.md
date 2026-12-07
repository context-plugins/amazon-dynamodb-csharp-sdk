<!-- Generated file — do not edit; regenerated with the SDK. -->

# ParameterGroupApi — operations

Accessor: `client.ParameterGroupApi` · Source: `src/AmazonDynamodb/Api/ParameterGroupApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateParameterGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateParameterGroup(CreateParameterGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateParameterGroupOperationRequest` | `src/AmazonDynamodb/Requests/ParameterGroupApi/CreateParameterGroupOperationRequest.cs` |
| `XAmzTargetAmazonDynamoDbParameterGroupApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbParameterGroupApi.cs` |
| `CreateParameterGroupError` | `src/AmazonDynamodb/Errors/CreateParameterGroupError.cs` |

### DeleteParameterGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteParameterGroup(DeleteParameterGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteParameterGroupOperationRequest` | `src/AmazonDynamodb/Requests/ParameterGroupApi/DeleteParameterGroupOperationRequest.cs` |
| `XAmzTargetDeleteParameterGroup` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDeleteParameterGroup.cs` |
| `DeleteParameterGroupError` | `src/AmazonDynamodb/Errors/DeleteParameterGroupError.cs` |

### DescribeParameterGroups

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeParameterGroups(DescribeParameterGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeParameterGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeParameterGroupsOperationRequest` | `src/AmazonDynamodb/Requests/ParameterGroupApi/DescribeParameterGroupsOperationRequest.cs` |
| `XAmzTargetDescribeParameterGroups` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeParameterGroups.cs` |
| `DescribeParameterGroupsError` | `src/AmazonDynamodb/Errors/DescribeParameterGroupsError.cs` |

### UpdateParameterGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateParameterGroup(UpdateParameterGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateParameterGroupOperationRequest` | `src/AmazonDynamodb/Requests/ParameterGroupApi/UpdateParameterGroupOperationRequest.cs` |
| `XAmzTargetUpdateParameterGroup` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateParameterGroup.cs` |
| `UpdateParameterGroupError` | `src/AmazonDynamodb/Errors/UpdateParameterGroupError.cs` |

