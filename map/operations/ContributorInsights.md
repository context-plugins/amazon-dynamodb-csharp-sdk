<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContributorInsights — operations

Accessor: `client.ContributorInsights` · Source: `src/AmazonDynamodb/Api/ContributorInsights.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeContributorInsights

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContributorInsights(DescribeContributorInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeContributorInsightsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContributorInsightsRequest` | `src/AmazonDynamodb/Requests/ContributorInsights/DescribeContributorInsightsRequest.cs` |
| `XAmzTargetAmazonDynamoDbContributorInsightsApi` | `src/AmazonDynamodb/Models/Enums/XAmzTargetAmazonDynamoDbContributorInsightsApi.cs` |
| `DescribeContributorInsightsError` | `src/AmazonDynamodb/Errors/DescribeContributorInsightsError.cs` |

### ListContributorInsights

- **Auth**: `options.Sigv4`
- **Signature**: `ListContributorInsights(ListContributorInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListContributorInsightsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContributorInsightsRequest` | `src/AmazonDynamodb/Requests/ContributorInsights/ListContributorInsightsRequest.cs` |
| `XAmzTargetListContributorInsights` | `src/AmazonDynamodb/Models/Enums/XAmzTargetListContributorInsights.cs` |
| `ListContributorInsightsError` | `src/AmazonDynamodb/Errors/ListContributorInsightsError.cs` |

### UpdateContributorInsights

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContributorInsights(UpdateContributorInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateContributorInsightsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContributorInsightsRequest` | `src/AmazonDynamodb/Requests/ContributorInsights/UpdateContributorInsightsRequest.cs` |
| `XAmzTargetUpdateContributorInsights` | `src/AmazonDynamodb/Models/Enums/XAmzTargetUpdateContributorInsights.cs` |
| `UpdateContributorInsightsError` | `src/AmazonDynamodb/Errors/UpdateContributorInsightsError.cs` |

