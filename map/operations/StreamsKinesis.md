<!-- Generated file — do not edit; regenerated with the SDK. -->

# StreamsKinesis — operations

Accessor: `client.StreamsKinesis` · Source: `src/AmazonDynamodb/Api/StreamsKinesis.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeKinesisStreamingDestination

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeKinesisStreamingDestination(DescribeKinesisStreamingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeKinesisStreamingDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeKinesisStreamingDestinationRequest` | `src/AmazonDynamodb/Requests/StreamsKinesis/DescribeKinesisStreamingDestinationRequest.cs` |
| `XAmzTargetAmazonDynamoDbStreamsKinesisApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbStreamsKinesisApi.cs` |
| `DescribeKinesisStreamingDestinationError` | `src/AmazonDynamodb/Errors/DescribeKinesisStreamingDestinationError.cs` |

### DisableKinesisStreamingDestination

- **Auth**: `options.Sigv4`
- **Signature**: `DisableKinesisStreamingDestination(DisableKinesisStreamingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableKinesisStreamingDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableKinesisStreamingDestinationRequest` | `src/AmazonDynamodb/Requests/StreamsKinesis/DisableKinesisStreamingDestinationRequest.cs` |
| `XAmzTargetDisableKinesisStreamingDestination` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDisableKinesisStreamingDestination.cs` |
| `DisableKinesisStreamingDestinationError` | `src/AmazonDynamodb/Errors/DisableKinesisStreamingDestinationError.cs` |

### EnableKinesisStreamingDestination

- **Auth**: `options.Sigv4`
- **Signature**: `EnableKinesisStreamingDestination(EnableKinesisStreamingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableKinesisStreamingDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableKinesisStreamingDestinationRequest` | `src/AmazonDynamodb/Requests/StreamsKinesis/EnableKinesisStreamingDestinationRequest.cs` |
| `XAmzTargetEnableKinesisStreamingDestination` | `src/AmazonDynamodb/Models/Enums/XAmzTargetEnableKinesisStreamingDestination.cs` |
| `EnableKinesisStreamingDestinationError` | `src/AmazonDynamodb/Errors/EnableKinesisStreamingDestinationError.cs` |

### UpdateKinesisStreamingDestination

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateKinesisStreamingDestination(UpdateKinesisStreamingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateKinesisStreamingDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateKinesisStreamingDestinationRequest` | `src/AmazonDynamodb/Requests/StreamsKinesis/UpdateKinesisStreamingDestinationRequest.cs` |
| `XAmzTargetUpdateKinesisStreamingDestination` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateKinesisStreamingDestination.cs` |
| `UpdateKinesisStreamingDestinationError` | `src/AmazonDynamodb/Errors/UpdateKinesisStreamingDestinationError.cs` |

