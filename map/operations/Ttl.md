<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ttl — operations

Accessor: `client.Ttl` · Source: `src/AmazonDynamodb/Api/Ttl.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeTimeToLive

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTimeToLive(DescribeTimeToLiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTimeToLiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTimeToLiveRequest` | `src/AmazonDynamodb/Requests/Ttl/DescribeTimeToLiveRequest.cs` |
| `XAmzTargetAmazonDynamoDbTtlApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbTtlApi.cs` |
| `DescribeTimeToLiveError` | `src/AmazonDynamodb/Errors/DescribeTimeToLiveError.cs` |

### UpdateTimeToLive

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTimeToLive(UpdateTimeToLiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateTimeToLiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTimeToLiveRequest` | `src/AmazonDynamodb/Requests/Ttl/UpdateTimeToLiveRequest.cs` |
| `XAmzTargetUpdateTimeToLive` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateTimeToLive.cs` |
| `UpdateTimeToLiveError` | `src/AmazonDynamodb/Errors/UpdateTimeToLiveError.cs` |

