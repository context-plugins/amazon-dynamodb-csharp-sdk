<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonDynamodb/Api/Operations.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DecreaseReplicationFactor2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DecreaseReplicationFactor2(DecreaseReplicationFactor2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DecreaseReplicationFactor2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DecreaseReplicationFactor2Request` | `src/AmazonDynamodb/Requests/Operations/DecreaseReplicationFactor2Request.cs` |
| `XAmzTargetDecreaseReplicationFactor` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDecreaseReplicationFactor.cs` |
| `DecreaseReplicationFactor2Error` | `src/AmazonDynamodb/Errors/DecreaseReplicationFactor2Error.cs` |

### DescribeDefaultParameters

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDefaultParameters(DescribeDefaultParametersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeDefaultParametersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDefaultParametersOperationRequest` | `src/AmazonDynamodb/Requests/Operations/DescribeDefaultParametersOperationRequest.cs` |
| `XAmzTargetDescribeDefaultParameters` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeDefaultParameters.cs` |
| `DescribeDefaultParametersError` | `src/AmazonDynamodb/Errors/DescribeDefaultParametersError.cs` |

### DescribeEvents

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEvents(DescribeEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventsOperationRequest` | `src/AmazonDynamodb/Requests/Operations/DescribeEventsOperationRequest.cs` |
| `XAmzTargetDescribeEvents` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeEvents.cs` |
| `DescribeEventsError` | `src/AmazonDynamodb/Errors/DescribeEventsError.cs` |

### DescribeParameters

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeParameters(DescribeParametersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeParametersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeParametersOperationRequest` | `src/AmazonDynamodb/Requests/Operations/DescribeParametersOperationRequest.cs` |
| `XAmzTargetDescribeParameters` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeParameters.cs` |
| `DescribeParametersError` | `src/AmazonDynamodb/Errors/DescribeParametersError.cs` |

### DescribeStream

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStream(DescribeStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeStreamRequest` | `src/AmazonDynamodb/Requests/Operations/DescribeStreamRequest.cs` |
| `XAmzTargetDescribeStream` | `src/AmazonDynamodb/Models/Enums/XAmzTargetDescribeStream.cs` |
| `DescribeStreamError` | `src/AmazonDynamodb/Errors/DescribeStreamError.cs` |

### GetRecords

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRecords(GetRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecordsRequest` | `src/AmazonDynamodb/Requests/Operations/GetRecordsRequest.cs` |
| `XAmzTargetGetRecords` | `src/AmazonDynamodb/Models/Enums/XAmzTargetGetRecords.cs` |
| `GetRecordsError` | `src/AmazonDynamodb/Errors/GetRecordsError.cs` |

### GetShardIterator

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetShardIterator(GetShardIteratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetShardIteratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetShardIteratorRequest` | `src/AmazonDynamodb/Requests/Operations/GetShardIteratorRequest.cs` |
| `XAmzTargetGetShardIterator` | `src/AmazonDynamodb/Models/Enums/XAmzTargetGetShardIterator.cs` |
| `GetShardIteratorError` | `src/AmazonDynamodb/Errors/GetShardIteratorError.cs` |

### IncreaseReplicationFactor2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `IncreaseReplicationFactor2(IncreaseReplicationFactor2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<IncreaseReplicationFactor2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IncreaseReplicationFactor2Request` | `src/AmazonDynamodb/Requests/Operations/IncreaseReplicationFactor2Request.cs` |
| `XAmzTargetIncreaseReplicationFactor` | `src/AmazonDynamodb/Models/Enums/XAmzTargetIncreaseReplicationFactor.cs` |
| `IncreaseReplicationFactor2Error` | `src/AmazonDynamodb/Errors/IncreaseReplicationFactor2Error.cs` |

### ListStreams

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListStreams(ListStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamsRequest` | `src/AmazonDynamodb/Requests/Operations/ListStreamsRequest.cs` |
| `XAmzTargetListStreams` | `src/AmazonDynamodb/Models/Enums/XAmzTargetListStreams.cs` |
| `ListStreamsError` | `src/AmazonDynamodb/Errors/ListStreamsError.cs` |

### RebootNode2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `RebootNode2(RebootNode2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RebootNode2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RebootNode2Request` | `src/AmazonDynamodb/Requests/Operations/RebootNode2Request.cs` |
| `XAmzTargetRebootNode` | `src/AmazonDynamodb/Models/Enums/XAmzTargetRebootNode.cs` |
| `RebootNode2Error` | `src/AmazonDynamodb/Errors/RebootNode2Error.cs` |

### SearchVectors

- **Auth**: `options.Sigv4`
- **Signature**: `SearchVectors(SearchVectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SearchVectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchVectorsRequest` | `src/AmazonDynamodb/Requests/Operations/SearchVectorsRequest.cs` |
| `XAmzTargetSearchVectors` | `src/AmazonDynamodb/Models/Enums/XAmzTargetSearchVectors.cs` |
| `SearchVectorsError` | `src/AmazonDynamodb/Errors/SearchVectorsError.cs` |

### StartBulkPutItems

- **Auth**: `options.Sigv4`
- **Signature**: `StartBulkPutItems(StartBulkPutItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartBulkPutItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartBulkPutItemsRequest` | `src/AmazonDynamodb/Requests/Operations/StartBulkPutItemsRequest.cs` |
| `XAmzTargetStartBulkPutItems` | `src/AmazonDynamodb/Models/Enums/XAmzTargetStartBulkPutItems.cs` |
| `StartBulkPutItemsError` | `src/AmazonDynamodb/Errors/StartBulkPutItemsError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 421, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonDynamodb/Requests/Operations/UntagResourceRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonDynamodb/Errors/UntagResourceError.cs` |

