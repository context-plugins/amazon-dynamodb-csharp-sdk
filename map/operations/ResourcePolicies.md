<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResourcePolicies — operations

Accessor: `client.ResourcePolicies` · Source: `src/AmazonDynamodb/Api/ResourcePolicies.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourcePolicy(DeleteResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourcePolicyRequest` | `src/AmazonDynamodb/Requests/ResourcePolicies/DeleteResourcePolicyRequest.cs` |
| `XAmzTargetAmazonDynamoDbResourcePoliciesApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbResourcePoliciesApi.cs` |
| `DeleteResourcePolicyError` | `src/AmazonDynamodb/Errors/DeleteResourcePolicyError.cs` |

### GetResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourcePolicy(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourcePolicyRequest` | `src/AmazonDynamodb/Requests/ResourcePolicies/GetResourcePolicyRequest.cs` |
| `XAmzTargetGetResourcePolicy` | `src/AmazonDynamodb/Models/Enums/XAmzTargetGetResourcePolicy.cs` |
| `GetResourcePolicyError` | `src/AmazonDynamodb/Errors/GetResourcePolicyError.cs` |

### PutResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutResourcePolicy(PutResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourcePolicyRequest` | `src/AmazonDynamodb/Requests/ResourcePolicies/PutResourcePolicyRequest.cs` |
| `XAmzTargetPutResourcePolicy` | `src/AmazonDynamodb/Models/Enums/XAmzTargetPutResourcePolicy.cs` |
| `PutResourcePolicyError` | `src/AmazonDynamodb/Errors/PutResourcePolicyError.cs` |

