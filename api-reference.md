# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDynamodbClient](src/AmazonDynamodb/AmazonDynamodbClient.cs)

## Backups

> Source: [Backups](src/AmazonDynamodb/Api/Backups.cs)

<details>
<summary><code>Task CreateBackup(CreateBackupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a backup for an existing table. Each time you create an on-demand backup, the entire table data is backed up. There is no limit to the number of on-demand backups that can be taken. When you create an on-demand backup, a time marker of the request is cataloged, and the backup is created asynchronously, by applying all changes until the time of the request to the last full table snapshot. Backup requests are processed instantaneously and become available for restore within minutes. You can call CreateBackup at a maximum rate of 50 times per second. All backups in DynamoDB work without consuming any provisioned throughput on the table. If you submit a backup request on 2018-12-14 at 14:25:00, the backup is guaranteed to contain all data committed to the table up to 14:24:00, and data committed after 14:26:00 will not be. The backup might contain data modifications made between 14:24:00 and 14:26:00. On-demand backup does not support causal consistency. Along with data, the following are also included on the backups: Global secondary indexes (GSIs) Local secondary indexes (LSIs) Streams Provisioned read and write capacity

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Backups.CreateBackup(new CreateBackupRequest { XAmzTarget = XAmzTarget.DynamoDb20120810CreateBackup });
}
catch (ApiException<CreateBackupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBackupRequest](src/AmazonDynamodb/Requests/Backups/CreateBackupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[CreateBackupError](src/AmazonDynamodb/Errors/CreateBackupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteBackup(DeleteBackupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing backup of a table. You can call DeleteBackup at a maximum rate of 10 times per second.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Backups.DeleteBackup(new DeleteBackupRequest
    {
        XAmzTarget = XAmzTargetDeleteBackup.DynamoDb20120810DeleteBackup,
    });
}
catch (ApiException<DeleteBackupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBackupRequest](src/AmazonDynamodb/Requests/Backups/DeleteBackupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DeleteBackupError](src/AmazonDynamodb/Errors/DeleteBackupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeBackup(DescribeBackupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an existing backup of a table. You can call DescribeBackup at a maximum rate of 10 times per second.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Backups.DescribeBackup(new DescribeBackupRequest
    {
        XAmzTarget = XAmzTargetDescribeBackup.DynamoDb20120810DescribeBackup,
    });
}
catch (ApiException<DescribeBackupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeBackupRequest](src/AmazonDynamodb/Requests/Backups/DescribeBackupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeBackupError](src/AmazonDynamodb/Errors/DescribeBackupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeContinuousBackups(DescribeContinuousBackupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Checks the status of continuous backups and point in time recovery on the specified table. Continuous backups are ENABLED on all tables at table creation. If point in time recovery is enabled, PointInTimeRecoveryStatus will be set to ENABLED. After continuous backups and point in time recovery are enabled, you can restore to any point in time within EarliestRestorableDateTime and LatestRestorableDateTime. LatestRestorableDateTime is typically 5 minutes before the current time. You can restore your table to any point in time in the last 35 days. You can set the recovery period to any value between 1 and 35 days. You can call DescribeContinuousBackups at a maximum rate of 10 times per second.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Backups.DescribeContinuousBackups(new DescribeContinuousBackupsRequest
    {
        XAmzTarget = XAmzTargetDescribeContinuousBackups.DynamoDb20120810DescribeContinuousBackups,
    });
}
catch (ApiException<DescribeContinuousBackupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeContinuousBackupsRequest](src/AmazonDynamodb/Requests/Backups/DescribeContinuousBackupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeContinuousBackupsError](src/AmazonDynamodb/Errors/DescribeContinuousBackupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListBackups(ListBackupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List DynamoDB backups that are associated with an Amazon Web Services account and weren't made with Amazon Web Services Backup. To list these backups for a given table, specify TableName. ListBackups returns a paginated list of results with at most 1 MB worth of items in a page. You can also specify a maximum number of entries to be returned in a page. In the request, start time is inclusive, but end time is exclusive. Note that these boundaries are for the time at which the original backup was requested. You can call ListBackups a maximum of five times per second. If you want to retrieve the complete list of backups made with Amazon Web Services Backup, use the Amazon Web Services Backup list API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Backups.ListBackups(new ListBackupsRequest
    {
        XAmzTarget = XAmzTargetListBackups.DynamoDb20120810ListBackups,
    });
}
catch (ApiException<ListBackupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBackupsRequest](src/AmazonDynamodb/Requests/Backups/ListBackupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ListBackupsError](src/AmazonDynamodb/Errors/ListBackupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RestoreTableFromBackup(RestoreTableFromBackupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new table from an existing backup. Any number of users can execute up to 50 concurrent restores (any type of restore) in a given account. You can call RestoreTableFromBackup at a maximum rate of 10 times per second. You must manually set up the following on the restored table: Auto scaling policies IAM policies Amazon CloudWatch metrics and alarms Tags Stream settings Time to Live (TTL) settings

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Backups.RestoreTableFromBackup(new RestoreTableFromBackupRequest
    {
        XAmzTarget = XAmzTargetRestoreTableFromBackup.DynamoDb20120810RestoreTableFromBackup,
    });
}
catch (ApiException<RestoreTableFromBackupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreTableFromBackupRequest](src/AmazonDynamodb/Requests/Backups/RestoreTableFromBackupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[RestoreTableFromBackupError](src/AmazonDynamodb/Errors/RestoreTableFromBackupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RestoreTableToPointInTime(RestoreTableToPointInTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores the specified table to the specified point in time within EarliestRestorableDateTime and LatestRestorableDateTime. You can restore your table to any point in time in the last 35 days. You can set the recovery period to any value between 1 and 35 days. Any number of users can execute up to 50 concurrent restores (any type of restore) in a given account. When you restore using point in time recovery, DynamoDB restores your table data to the state based on the selected date and time (day:hour:minute:second) to a new table. Along with data, the following are also included on the new restored table using point in time recovery: Global secondary indexes (GSIs) Local secondary indexes (LSIs) Provisioned read and write capacity Encryption settings All these settings come from the current settings of the source table at the time of restore. You must manually set up the following on the restored table: Auto scaling policies IAM policies Amazon CloudWatch metrics and alarms Tags Stream settings Time to Live (TTL) settings Point in time recovery settings

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Backups.RestoreTableToPointInTime(new RestoreTableToPointInTimeRequest
    {
        XAmzTarget = XAmzTargetRestoreTableToPointInTime.DynamoDb20120810RestoreTableToPointInTime,
    });
}
catch (ApiException<RestoreTableToPointInTimeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreTableToPointInTimeRequest](src/AmazonDynamodb/Requests/Backups/RestoreTableToPointInTimeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[RestoreTableToPointInTimeError](src/AmazonDynamodb/Errors/RestoreTableToPointInTimeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateContinuousBackups(UpdateContinuousBackupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

UpdateContinuousBackups enables or disables point in time recovery for the specified table. A successful UpdateContinuousBackups call returns the current ContinuousBackupsDescription. Continuous backups are ENABLED on all tables at table creation. If point in time recovery is enabled, PointInTimeRecoveryStatus will be set to ENABLED. Once continuous backups and point in time recovery are enabled, you can restore to any point in time within EarliestRestorableDateTime and LatestRestorableDateTime. LatestRestorableDateTime is typically 5 minutes before the current time. You can restore your table to any point in time in the last 35 days. You can set the RecoveryPeriodInDays to any value between 1 and 35 days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Backups.UpdateContinuousBackups(new UpdateContinuousBackupsRequest
    {
        XAmzTarget = XAmzTargetUpdateContinuousBackups.DynamoDb20120810UpdateContinuousBackups,
    });
}
catch (ApiException<UpdateContinuousBackupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContinuousBackupsRequest](src/AmazonDynamodb/Requests/Backups/UpdateContinuousBackupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateContinuousBackupsError](src/AmazonDynamodb/Errors/UpdateContinuousBackupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Batch

> Source: [Batch](src/AmazonDynamodb/Api/Batch.cs)

<details>
<summary><code>Task BatchExecuteStatement(BatchExecuteStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation allows you to perform batch reads or writes on data stored in DynamoDB, using PartiQL. Each read statement in a BatchExecuteStatement must specify an equality condition on all key attributes. This enforces that each SELECT statement in a batch returns at most a single item. For more information, see Running batch operations with PartiQL for DynamoDB . The entire batch must consist of either read statements or write statements, you cannot mix both in one batch. A HTTP 200 response does not mean that all statements in the BatchExecuteStatement succeeded. Error details for individual statements can be found under the Error field of the BatchStatementResponse for each statement.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Batch.BatchExecuteStatement(new BatchExecuteStatementRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbBatchApi.DynamoDb20120810BatchExecuteStatement,
    });
}
catch (ApiException<BatchExecuteStatementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchExecuteStatementRequest](src/AmazonDynamodb/Requests/Batch/BatchExecuteStatementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[BatchExecuteStatementError](src/AmazonDynamodb/Errors/BatchExecuteStatementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetItem(BatchGetItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The BatchGetItem operation returns the attributes of one or more items from one or more tables. You identify requested items by primary key. A single operation can retrieve up to 16 MB of data, which can contain as many as 100 items. BatchGetItem returns a partial result if the response size limit is exceeded, the table's provisioned throughput is exceeded, more than 1MB per partition is requested, or an internal processing failure occurs. If a partial result is returned, the operation returns a value for UnprocessedKeys. You can use this value to retry the operation starting with the next item to get. If you request more than 100 items, BatchGetItem returns a ValidationException with the message "Too many items requested for the BatchGetItem call." For example, if you ask to retrieve 100 items, but each individual item is 300 KB in size, the system returns 52 items (so as not to exceed the 16 MB limit). It also returns an appropriate UnprocessedKeys value so you can get the next page of results. If desired, your application can include its own logic to assemble the pages of results into one dataset. If none of the items can be processed due to insufficient provisioned throughput o

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Batch.BatchGetItem(new BatchGetItemRequest
    {
        XAmzTarget = XAmzTargetBatchGetItem.DynamoDb20120810BatchGetItem,
    });
}
catch (ApiException<BatchGetItemError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetItemRequest](src/AmazonDynamodb/Requests/Batch/BatchGetItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[BatchGetItemError](src/AmazonDynamodb/Errors/BatchGetItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchWriteItem(BatchWriteItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The BatchWriteItem operation puts or deletes multiple items in one or more tables. A single call to BatchWriteItem can transmit up to 16MB of data over the network, consisting of up to 25 item put or delete operations. While individual items can be up to 400 KB once stored, it's important to note that an item's representation might be greater than 400KB while being sent in DynamoDB's JSON format for the API call. For more details on this distinction, see Naming Rules and Data Types. BatchWriteItem cannot update items. If you perform a BatchWriteItem operation on an existing item, that item's values will be overwritten by the operation and it will appear like it was updated. To update items, we recommend you use the UpdateItem action. The individual PutItem and DeleteItem operations specified in BatchWriteItem are atomic; however BatchWriteItem as a whole is not. If any requested operations fail because the table's provisioned throughput is exceeded or an internal processing failure occurs, the failed operations are returned in the UnprocessedItems response parameter. You can investigate and optionally resend the requests. Typically, you would call BatchWriteItem in a loop. Each ite

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Batch.BatchWriteItem(new BatchWriteItemRequest
    {
        XAmzTarget = XAmzTargetBatchWriteItem.DynamoDb20120810BatchWriteItem,
    });
}
catch (ApiException<BatchWriteItemError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchWriteItemRequest](src/AmazonDynamodb/Requests/Batch/BatchWriteItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[BatchWriteItemError](src/AmazonDynamodb/Errors/BatchWriteItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## BulkOperation

> Source: [BulkOperation](src/AmazonDynamodb/Api/BulkOperation.cs)

<details>
<summary><code>Task CancelBulkOperation(CancelBulkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an in-progress bulk operation asynchronously. Cancellation doesn't remove items that the operation has already written. Use DescribeBulkOperation to monitor the operation until it reaches a terminal status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BulkOperation.CancelBulkOperation(new CancelBulkOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbBulkOperationApi.DynamoDb20120810CancelBulkOperation,
    });
}
catch (ApiException<CancelBulkOperationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelBulkOperationRequest](src/AmazonDynamodb/Requests/BulkOperation/CancelBulkOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[CancelBulkOperationError](src/AmazonDynamodb/Errors/CancelBulkOperationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DecreaseReplicationFactor(DecreaseReplicationFactorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more nodes from a DAX cluster. You cannot use DecreaseReplicationFactor to remove the last node in a DAX cluster. If you need to do this, use DeleteCluster instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BulkOperation.DecreaseReplicationFactor(new DecreaseReplicationFactorOperationRequest
    {
        XAmzTarget = XAmzTargetDecreaseReplicationFactor.AmazonDaxv3DecreaseReplicationFactor,
    });
}
catch (ApiException<DecreaseReplicationFactorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DecreaseReplicationFactorOperationRequest](src/AmazonDynamodb/Requests/BulkOperation/DecreaseReplicationFactorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DecreaseReplicationFactorError](src/AmazonDynamodb/Errors/DecreaseReplicationFactorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeBulkOperation(DescribeBulkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the specified bulk operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BulkOperation.DescribeBulkOperation(new DescribeBulkOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeBulkOperation.DynamoDb20120810DescribeBulkOperation,
    });
}
catch (ApiException<DescribeBulkOperationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeBulkOperationRequest](src/AmazonDynamodb/Requests/BulkOperation/DescribeBulkOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeBulkOperationError](src/AmazonDynamodb/Errors/DescribeBulkOperationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task IncreaseReplicationFactor(IncreaseReplicationFactorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more nodes to a DAX cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BulkOperation.IncreaseReplicationFactor(new IncreaseReplicationFactorOperationRequest
    {
        XAmzTarget = XAmzTargetIncreaseReplicationFactor.AmazonDaxv3IncreaseReplicationFactor,
    });
}
catch (ApiException<IncreaseReplicationFactorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IncreaseReplicationFactorOperationRequest](src/AmazonDynamodb/Requests/BulkOperation/IncreaseReplicationFactorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[IncreaseReplicationFactorError](src/AmazonDynamodb/Errors/IncreaseReplicationFactorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListBulkOperations(ListBulkOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists bulk operations that started within the past 90 days for the current Amazon Web Services account and Amazon Web Services Region, with the most recent operations first. Results are paginated. Use the NextToken parameter to retrieve additional results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BulkOperation.ListBulkOperations(new ListBulkOperationsRequest
    {
        XAmzTarget = XAmzTargetListBulkOperations.DynamoDb20120810ListBulkOperations,
    });
}
catch (ApiException<ListBulkOperationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBulkOperationsRequest](src/AmazonDynamodb/Requests/BulkOperation/ListBulkOperationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ListBulkOperationsError](src/AmazonDynamodb/Errors/ListBulkOperationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task Query(QueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You must provide the name of the partition key attribute and a single value for that attribute. Query returns all items with that partition key value. Optionally, you can provide a sort key attribute and use a comparison operator to refine the search results. Use the KeyConditionExpression parameter to provide a specific value for the partition key. The Query operation will return all of the items from the table or index with that partition key value. You can optionally narrow the scope of the Query operation by specifying a sort key value and a comparison operator in KeyConditionExpression. To further refine the Query results, you can optionally provide a FilterExpression. A FilterExpression determines which items within the results should be returned to you. All of the other results are discarded. A Query operation always returns a result set. If no matching items are found, the result set will be empty. Queries that do not return results consume the minimum number of read capacity units for that type of read operation. DynamoDB calculates the number of read capacity units consumed based on item size, not on the amount of data that is returned to an application. The number of cap

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BulkOperation.Query(new QueryRequest { XAmzTarget = XAmzTargetQuery.DynamoDb20120810Query });
}
catch (ApiException<QueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[QueryRequest](src/AmazonDynamodb/Requests/BulkOperation/QueryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[QueryError](src/AmazonDynamodb/Errors/QueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RebootNode(RebootNodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reboots a single node of a DAX cluster. The reboot action takes place as soon as possible. During the reboot, the node status is set to REBOOTING. RebootNode restarts the DAX engine process and does not remove the contents of the cache.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BulkOperation.RebootNode(new RebootNodeOperationRequest
    {
        XAmzTarget = XAmzTargetRebootNode.AmazonDaxv3RebootNode,
    });
}
catch (ApiException<RebootNodeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RebootNodeOperationRequest](src/AmazonDynamodb/Requests/BulkOperation/RebootNodeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[RebootNodeError](src/AmazonDynamodb/Errors/RebootNodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task Scan(ScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The Scan operation returns one or more items and item attributes by accessing every item in a table or a secondary index. To have DynamoDB return fewer items, you can provide a FilterExpression operation. If the total size of scanned items exceeds the maximum dataset size limit of 1 MB, the scan completes and results are returned to the user. The LastEvaluatedKey value is also returned and the requestor can use the LastEvaluatedKey to continue the scan in a subsequent operation. Each scan response also includes number of items that were scanned (ScannedCount) as part of the request. If using a FilterExpression, a scan result can result in no items meeting the criteria and the Count will result in zero. If you did not use a FilterExpression in the scan request, then Count is the same as ScannedCount. Count and ScannedCount only return the count of items specific to a single scan request and, unless the table is less than 1MB, do not represent the total number of items in the table. A single Scan operation first reads up to the maximum number of items set (if using the Limit parameter) or a maximum of 1 MB of data and then applies any filtering to the results if a FilterExpression is

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BulkOperation.Scan(new ScanRequest { XAmzTarget = XAmzTargetScan.DynamoDb20120810Scan });
}
catch (ApiException<ScanError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ScanRequest](src/AmazonDynamodb/Requests/BulkOperation/ScanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ScanError](src/AmazonDynamodb/Errors/ScanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TransactGetItems(TransactGetItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

TransactGetItems is a synchronous operation that atomically retrieves multiple items from one or more tables (but not from indexes) in a single account and Region. A TransactGetItems call can contain up to 100 TransactGetItem objects, each of which contains a Get structure that specifies an item to retrieve from a table in the account and Region. A call to TransactGetItems cannot retrieve items from tables in more than one Amazon Web Services account or Region. The aggregate size of the items in the transaction cannot exceed 4 MB. DynamoDB rejects the entire TransactGetItems request if any of the following is true: A conflicting operation is in the process of updating an item to be read. There is insufficient provisioned capacity for the transaction to be completed. There is a user error, such as an invalid data format. The aggregate size of the items in the transaction exceeded 4 MB.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BulkOperation.TransactGetItems(new TransactGetItemsRequest
    {
        XAmzTarget = XAmzTargetTransactGetItems.DynamoDb20120810TransactGetItems,
    });
}
catch (ApiException<TransactGetItemsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TransactGetItemsRequest](src/AmazonDynamodb/Requests/BulkOperation/TransactGetItemsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[TransactGetItemsError](src/AmazonDynamodb/Errors/TransactGetItemsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TransactWriteItems(TransactWriteItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

TransactWriteItems is a synchronous write operation that groups up to 100 action requests. These actions can target items in different tables, but not in different Amazon Web Services accounts or Regions, and no two actions can target the same item. For example, you cannot both ConditionCheck and Update the same item. The aggregate size of the items in the transaction cannot exceed 4 MB. The actions are completed atomically so that either all of them succeed, or all of them fail. They are defined by the following objects: Put — Initiates a PutItem operation to write a new item. This structure specifies the primary key of the item to be written, the name of the table to write it in, an optional condition expression that must be satisfied for the write to succeed, a list of the item's attributes, and a field indicating whether to retrieve the item's attributes if the condition is not met. Update — Initiates an UpdateItem operation to update an existing item. This structure specifies the primary key of the item to be updated, the name of the table where it resides, an optional condition expression that must be satisfied for the update to succeed, an expression that defines one or more

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BulkOperation.TransactWriteItems(new TransactWriteItemsRequest
    {
        XAmzTarget = XAmzTargetTransactWriteItems.DynamoDb20120810TransactWriteItems,
    });
}
catch (ApiException<TransactWriteItemsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TransactWriteItemsRequest](src/AmazonDynamodb/Requests/BulkOperation/TransactWriteItemsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[TransactWriteItemsError](src/AmazonDynamodb/Errors/TransactWriteItemsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ClusterApi

> Source: [ClusterApi](src/AmazonDynamodb/Api/ClusterApi.cs)

<details>
<summary><code>Task CreateCluster(CreateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a DAX cluster. All nodes in the cluster run the same DAX caching software.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClusterApi.CreateCluster(new CreateClusterOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbClusterApi.AmazonDaxv3CreateCluster,
    });
}
catch (ApiException<CreateClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateClusterOperationRequest](src/AmazonDynamodb/Requests/ClusterApi/CreateClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[CreateClusterError](src/AmazonDynamodb/Errors/CreateClusterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCluster(DeleteClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a previously provisioned DAX cluster. DeleteCluster deletes all associated nodes, node endpoints and the DAX cluster itself. When you receive a successful response from this action, DAX immediately begins deleting the cluster; you cannot cancel or revert this action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClusterApi.DeleteCluster(new DeleteClusterOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteCluster.AmazonDaxv3DeleteCluster,
    });
}
catch (ApiException<DeleteClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteClusterOperationRequest](src/AmazonDynamodb/Requests/ClusterApi/DeleteClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DeleteClusterError](src/AmazonDynamodb/Errors/DeleteClusterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeClusters(DescribeClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about all provisioned DAX clusters if no cluster identifier is specified, or about a specific DAX cluster if a cluster identifier is supplied. If the cluster is in the CREATING state, only cluster level information will be displayed until all of the nodes are successfully provisioned. If the cluster is in the DELETING state, only cluster level information will be displayed. If nodes are currently being added to the DAX cluster, node endpoint information and creation time for the additional nodes will not be displayed until they are completely provisioned. When the DAX cluster state is available, the cluster is ready for use. If nodes are currently being removed from the DAX cluster, no endpoint information for the removed nodes is displayed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClusterApi.DescribeClusters(new DescribeClustersOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeClusters.AmazonDaxv3DescribeClusters,
    });
}
catch (ApiException<DescribeClustersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeClustersOperationRequest](src/AmazonDynamodb/Requests/ClusterApi/DescribeClustersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeClustersError](src/AmazonDynamodb/Errors/DescribeClustersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCluster(UpdateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the settings for a DAX cluster. You can use this action to change one or more cluster configuration parameters by specifying the parameters and the new values.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ClusterApi.UpdateCluster(new UpdateClusterOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateCluster.AmazonDaxv3UpdateCluster,
    });
}
catch (ApiException<UpdateClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClusterOperationRequest](src/AmazonDynamodb/Requests/ClusterApi/UpdateClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateClusterError](src/AmazonDynamodb/Errors/UpdateClusterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ContributorInsights

> Source: [ContributorInsights](src/AmazonDynamodb/Api/ContributorInsights.cs)

<details>
<summary><code>Task DescribeContributorInsights(DescribeContributorInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about contributor insights for a given table or global secondary index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContributorInsights.DescribeContributorInsights(new DescribeContributorInsightsRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbContributorInsightsApi.DynamoDb20120810DescribeContributorInsights,
    });
}
catch (ApiException<DescribeContributorInsightsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeContributorInsightsRequest](src/AmazonDynamodb/Requests/ContributorInsights/DescribeContributorInsightsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeContributorInsightsError](src/AmazonDynamodb/Errors/DescribeContributorInsightsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListContributorInsights(ListContributorInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of ContributorInsightsSummary for a table and all its global secondary indexes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContributorInsights.ListContributorInsights(new ListContributorInsightsRequest
    {
        XAmzTarget = XAmzTargetListContributorInsights.DynamoDb20120810ListContributorInsights,
    });
}
catch (ApiException<ListContributorInsightsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContributorInsightsRequest](src/AmazonDynamodb/Requests/ContributorInsights/ListContributorInsightsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ListContributorInsightsError](src/AmazonDynamodb/Errors/ListContributorInsightsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateContributorInsights(UpdateContributorInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status for contributor insights for a specific table or index. CloudWatch Contributor Insights for DynamoDB graphs display the partition key and (if applicable) sort key of frequently accessed items and frequently throttled items in plaintext. If you require the use of Amazon Web Services Key Management Service (KMS) to encrypt this table’s partition key and sort key data with an Amazon Web Services managed key or customer managed key, you should not enable CloudWatch Contributor Insights for DynamoDB for this table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContributorInsights.UpdateContributorInsights(new UpdateContributorInsightsRequest
    {
        XAmzTarget = XAmzTargetUpdateContributorInsights.DynamoDb20120810UpdateContributorInsights,
    });
}
catch (ApiException<UpdateContributorInsightsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContributorInsightsRequest](src/AmazonDynamodb/Requests/ContributorInsights/UpdateContributorInsightsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateContributorInsightsError](src/AmazonDynamodb/Errors/UpdateContributorInsightsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ExportsImports

> Source: [ExportsImports](src/AmazonDynamodb/Api/ExportsImports.cs)

<details>
<summary><code>Task DescribeExport(DescribeExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an existing table export.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExportsImports.DescribeExport(new DescribeExportRequest
    {
        XAmzTarget = XAmzTargetDescribeExport.DynamoDb20120810DescribeExport,
    });
}
catch (ApiException<DescribeExportError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeExportRequest](src/AmazonDynamodb/Requests/ExportsImports/DescribeExportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeExportError](src/AmazonDynamodb/Errors/DescribeExportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeImport(DescribeImportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Represents the properties of the import.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExportsImports.DescribeImport(new DescribeImportRequest
    {
        XAmzTarget = XAmzTargetDescribeImport.DynamoDb20120810DescribeImport,
    });
}
catch (ApiException<DescribeImportError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeImportRequest](src/AmazonDynamodb/Requests/ExportsImports/DescribeImportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeImportError](src/AmazonDynamodb/Errors/DescribeImportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportTableToPointInTime(ExportTableToPointInTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exports table data to an S3 bucket. The table must have point in time recovery enabled, and you can export data from any time within the point in time recovery window.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExportsImports.ExportTableToPointInTime(new ExportTableToPointInTimeRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbExportsImportsApi.DynamoDb20120810ExportTableToPointInTime,
    });
}
catch (ApiException<ExportTableToPointInTimeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportTableToPointInTimeRequest](src/AmazonDynamodb/Requests/ExportsImports/ExportTableToPointInTimeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ExportTableToPointInTimeError](src/AmazonDynamodb/Errors/ExportTableToPointInTimeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ImportTable(ImportTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Imports table data from an S3 bucket.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExportsImports.ImportTable(new ImportTableRequest
    {
        XAmzTarget = XAmzTargetImportTable.DynamoDb20120810ImportTable,
    });
}
catch (ApiException<ImportTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportTableRequest](src/AmazonDynamodb/Requests/ExportsImports/ImportTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ImportTableError](src/AmazonDynamodb/Errors/ImportTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListExports(ListExportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists completed exports within the past 90 days, in reverse alphanumeric order of ExportArn.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExportsImports.ListExports(new ListExportsRequest
    {
        XAmzTarget = XAmzTargetListExports.DynamoDb20120810ListExports,
    });
}
catch (ApiException<ListExportsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListExportsRequest](src/AmazonDynamodb/Requests/ExportsImports/ListExportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ListExportsError](src/AmazonDynamodb/Errors/ListExportsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListImports(ListImportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists completed imports within the past 90 days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExportsImports.ListImports(new ListImportsRequest
    {
        XAmzTarget = XAmzTargetListImports.DynamoDb20120810ListImports,
    });
}
catch (ApiException<ListImportsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListImportsRequest](src/AmazonDynamodb/Requests/ExportsImports/ListImportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ListImportsError](src/AmazonDynamodb/Errors/ListImportsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GlobalTables

> Source: [GlobalTables](src/AmazonDynamodb/Api/GlobalTables.cs)

<details>
<summary><code>Task CreateGlobalTable(CreateGlobalTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a global table from an existing table. A global table creates a replication relationship between two or more DynamoDB tables with the same table name in the provided Regions. This documentation is for version 2017.11.29 (Legacy) of global tables, which should be avoided for new global tables. Customers should use Global Tables version 2019.11.21 (Current) when possible, because it provides greater flexibility, higher efficiency, and consumes less write capacity than 2017.11.29 (Legacy). To determine which version you're using, see Determining the global table version you are using. To update existing global tables from version 2017.11.29 (Legacy) to version 2019.11.21 (Current), see Upgrading global tables. If you want to add a new replica table to a global table, each of the following conditions must be true: The table must have the same primary key as all of the other replicas. The table must have the same name as all of the other replicas. The table must have DynamoDB Streams enabled, with the stream containing both the new and the old images of the item. None of the replica tables in the global table can contain any data. If global secondary indexes are specified, then

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalTables.CreateGlobalTable(new CreateGlobalTableRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbGlobalTablesApi.DynamoDb20120810CreateGlobalTable,
    });
}
catch (ApiException<CreateGlobalTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGlobalTableRequest](src/AmazonDynamodb/Requests/GlobalTables/CreateGlobalTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[CreateGlobalTableError](src/AmazonDynamodb/Errors/CreateGlobalTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGlobalTable(DescribeGlobalTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the specified global table. This documentation is for version 2017.11.29 (Legacy) of global tables, which should be avoided for new global tables. Customers should use Global Tables version 2019.11.21 (Current) when possible, because it provides greater flexibility, higher efficiency, and consumes less write capacity than 2017.11.29 (Legacy). To determine which version you're using, see Determining the global table version you are using. To update existing global tables from version 2017.11.29 (Legacy) to version 2019.11.21 (Current), see Upgrading global tables.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalTables.DescribeGlobalTable(new DescribeGlobalTableRequest
    {
        XAmzTarget = XAmzTargetDescribeGlobalTable.DynamoDb20120810DescribeGlobalTable,
    });
}
catch (ApiException<DescribeGlobalTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGlobalTableRequest](src/AmazonDynamodb/Requests/GlobalTables/DescribeGlobalTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeGlobalTableError](src/AmazonDynamodb/Errors/DescribeGlobalTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGlobalTableSettings(DescribeGlobalTableSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes Region-specific settings for a global table. This documentation is for version 2017.11.29 (Legacy) of global tables, which should be avoided for new global tables. Customers should use Global Tables version 2019.11.21 (Current) when possible, because it provides greater flexibility, higher efficiency, and consumes less write capacity than 2017.11.29 (Legacy). To determine which version you're using, see Determining the global table version you are using. To update existing global tables from version 2017.11.29 (Legacy) to version 2019.11.21 (Current), see Upgrading global tables.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalTables.DescribeGlobalTableSettings(new DescribeGlobalTableSettingsRequest
    {
        XAmzTarget = XAmzTargetDescribeGlobalTableSettings.DynamoDb20120810DescribeGlobalTableSettings,
    });
}
catch (ApiException<DescribeGlobalTableSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGlobalTableSettingsRequest](src/AmazonDynamodb/Requests/GlobalTables/DescribeGlobalTableSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeGlobalTableSettingsError](src/AmazonDynamodb/Errors/DescribeGlobalTableSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGlobalTables(ListGlobalTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all global tables that have a replica in the specified Region. This documentation is for version 2017.11.29 (Legacy) of global tables, which should be avoided for new global tables. Customers should use Global Tables version 2019.11.21 (Current) when possible, because it provides greater flexibility, higher efficiency, and consumes less write capacity than 2017.11.29 (Legacy). To determine which version you're using, see Determining the global table version you are using. To update existing global tables from version 2017.11.29 (Legacy) to version 2019.11.21 (Current), see Upgrading global tables.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalTables.ListGlobalTables(new ListGlobalTablesRequest
    {
        XAmzTarget = XAmzTargetListGlobalTables.DynamoDb20120810ListGlobalTables,
    });
}
catch (ApiException<ListGlobalTablesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGlobalTablesRequest](src/AmazonDynamodb/Requests/GlobalTables/ListGlobalTablesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ListGlobalTablesError](src/AmazonDynamodb/Errors/ListGlobalTablesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateGlobalTable(UpdateGlobalTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds or removes replicas in the specified global table. The global table must already exist to be able to use this operation. Any replica to be added must be empty, have the same name as the global table, have the same key schema, have DynamoDB Streams enabled, and have the same provisioned and maximum write capacity units. This documentation is for version 2017.11.29 (Legacy) of global tables, which should be avoided for new global tables. Customers should use Global Tables version 2019.11.21 (Current) when possible, because it provides greater flexibility, higher efficiency, and consumes less write capacity than 2017.11.29 (Legacy). To determine which version you're using, see Determining the global table version you are using. To update existing global tables from version 2017.11.29 (Legacy) to version 2019.11.21 (Current), see Upgrading global tables. If you are using global tables Version 2019.11.21 (Current) you can use UpdateTable instead. Although you can use UpdateGlobalTable to add replicas and remove replicas in a single request, for simplicity we recommend that you issue separate requests for adding or removing replicas. If global secondary indexes are specified, then t

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalTables.UpdateGlobalTable(new UpdateGlobalTableRequest
    {
        XAmzTarget = XAmzTargetUpdateGlobalTable.DynamoDb20120810UpdateGlobalTable,
    });
}
catch (ApiException<UpdateGlobalTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGlobalTableRequest](src/AmazonDynamodb/Requests/GlobalTables/UpdateGlobalTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateGlobalTableError](src/AmazonDynamodb/Errors/UpdateGlobalTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateGlobalTableSettings(UpdateGlobalTableSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates settings for a global table. This documentation is for version 2017.11.29 (Legacy) of global tables, which should be avoided for new global tables. Customers should use Global Tables version 2019.11.21 (Current) when possible, because it provides greater flexibility, higher efficiency, and consumes less write capacity than 2017.11.29 (Legacy). To determine which version you're using, see Determining the global table version you are using. To update existing global tables from version 2017.11.29 (Legacy) to version 2019.11.21 (Current), see Upgrading global tables.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalTables.UpdateGlobalTableSettings(new UpdateGlobalTableSettingsRequest
    {
        XAmzTarget = XAmzTargetUpdateGlobalTableSettings.DynamoDb20120810UpdateGlobalTableSettings,
    });
}
catch (ApiException<UpdateGlobalTableSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGlobalTableSettingsRequest](src/AmazonDynamodb/Requests/GlobalTables/UpdateGlobalTableSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateGlobalTableSettingsError](src/AmazonDynamodb/Errors/UpdateGlobalTableSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Items

> Source: [Items](src/AmazonDynamodb/Api/Items.cs)

<details>
<summary><code>Task BatchGetItem2(BatchGetItem2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The BatchGetItem operation returns the attributes of one or more items from one or more tables. You identify requested items by primary key. A single operation can retrieve up to 16 MB of data, which can contain as many as 100 items. BatchGetItem returns a partial result if the response size limit is exceeded, the table's provisioned throughput is exceeded, more than 1MB per partition is requested, or an internal processing failure occurs. If a partial result is returned, the operation returns a value for UnprocessedKeys. You can use this value to retry the operation starting with the next item to get. If you request more than 100 items, BatchGetItem returns a ValidationException with the message "Too many items requested for the BatchGetItem call." For example, if you ask to retrieve 100 items, but each individual item is 300 KB in size, the system returns 52 items (so as not to exceed the 16 MB limit). It also returns an appropriate UnprocessedKeys value so you can get the next page of results. If desired, your application can include its own logic to assemble the pages of results into one dataset. If none of the items can be processed due to insufficient provisioned throughput o

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Items.BatchGetItem2(new BatchGetItem2Request
    {
        XAmzTarget = XAmzTargetBatchGetItem.DynamoDb20120810BatchGetItem,
    });
}
catch (ApiException<BatchGetItem2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetItem2Request](src/AmazonDynamodb/Requests/Items/BatchGetItem2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[BatchGetItem2Error](src/AmazonDynamodb/Errors/BatchGetItem2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteItem(DeleteItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a single item in a table by primary key. You can perform a conditional delete operation that deletes the item if it exists, or if it has an expected attribute value. In addition to deleting an item, you can also return the item's attribute values in the same operation, using the ReturnValues parameter. Unless you specify conditions, the DeleteItem is an idempotent operation; running it multiple times on the same item or attribute does not result in an error response. Conditional deletes are useful for deleting items only if specific conditions are met. If those conditions are met, DynamoDB performs the delete. Otherwise, the item is not deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Items.DeleteItem(new DeleteItemRequest
    {
        XAmzTarget = XAmzTargetDeleteItem.DynamoDb20120810DeleteItem,
    });
}
catch (ApiException<DeleteItemError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteItemRequest](src/AmazonDynamodb/Requests/Items/DeleteItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DeleteItemError](src/AmazonDynamodb/Errors/DeleteItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetItem(GetItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The GetItem operation returns a set of attributes for the item with the given primary key. If there is no matching item, GetItem does not return any data and there will be no Item element in the response. GetItem provides an eventually consistent read by default. If your application requires a strongly consistent read, set ConsistentRead to true. Although a strongly consistent read might take more time than an eventually consistent read, it always returns the last updated value.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Items.GetItem(new GetItemRequest { XAmzTarget = XAmzTargetGetItem.DynamoDb20120810GetItem });
}
catch (ApiException<GetItemError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetItemRequest](src/AmazonDynamodb/Requests/Items/GetItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[GetItemError](src/AmazonDynamodb/Errors/GetItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutItem(PutItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new item, or replaces an old item with a new item. If an item that has the same primary key as the new item already exists in the specified table, the new item completely replaces the existing item. You can perform a conditional put operation (add a new item if one with the specified primary key doesn't exist), or replace an existing item if it has certain attribute values. You can return the item's attribute values in the same operation, using the ReturnValues parameter. When you add an item, the primary key attributes are the only required attributes. Empty String and Binary attribute values are allowed. Attribute values of type String and Binary must have a length greater than zero if the attribute is used as a key attribute for a table or index. Set type attributes cannot be empty. Invalid Requests with empty values will be rejected with a ValidationException exception. To prevent a new item from replacing an existing item, use a conditional expression that contains the attribute_not_exists function with the name of the attribute being used as the partition key for the table. Since every record must contain that attribute, the attribute_not_exists function will only s

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Items.PutItem(new PutItemRequest { XAmzTarget = XAmzTargetPutItem.DynamoDb20120810PutItem });
}
catch (ApiException<PutItemError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutItemRequest](src/AmazonDynamodb/Requests/Items/PutItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[PutItemError](src/AmazonDynamodb/Errors/PutItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateItem(UpdateItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Edits an existing item's attributes, or adds a new item to the table if it does not already exist. You can put, delete, or add attribute values. You can also perform a conditional update on an existing item (insert a new attribute name-value pair if it doesn't exist, or replace an existing name-value pair if it has certain expected attribute values). You can also return the item's attribute values in the same UpdateItem operation using the ReturnValues parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Items.UpdateItem(new UpdateItemRequest
    {
        XAmzTarget = XAmzTargetUpdateItem.DynamoDb20120810UpdateItem,
    });
}
catch (ApiException<UpdateItemError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateItemRequest](src/AmazonDynamodb/Requests/Items/UpdateItemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateItemError](src/AmazonDynamodb/Errors/UpdateItemError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonDynamodb/Api/Operations.cs)

<details>
<summary><code>Task DecreaseReplicationFactor2(DecreaseReplicationFactor2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more nodes from a DAX cluster. You cannot use DecreaseReplicationFactor to remove the last node in a DAX cluster. If you need to do this, use DeleteCluster instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DecreaseReplicationFactor2(new DecreaseReplicationFactor2Request
    {
        XAmzTarget = XAmzTargetDecreaseReplicationFactor.AmazonDaxv3DecreaseReplicationFactor,
    });
}
catch (ApiException<DecreaseReplicationFactor2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DecreaseReplicationFactor2Request](src/AmazonDynamodb/Requests/Operations/DecreaseReplicationFactor2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DecreaseReplicationFactor2Error](src/AmazonDynamodb/Errors/DecreaseReplicationFactor2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDefaultParameters(DescribeDefaultParametersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the default system parameter information for the DAX caching software.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeDefaultParameters(new DescribeDefaultParametersOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDefaultParameters.AmazonDaxv3DescribeDefaultParameters,
    });
}
catch (ApiException<DescribeDefaultParametersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDefaultParametersOperationRequest](src/AmazonDynamodb/Requests/Operations/DescribeDefaultParametersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeDefaultParametersError](src/AmazonDynamodb/Errors/DescribeDefaultParametersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEvents(DescribeEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns events related to DAX clusters and parameter groups. You can obtain events specific to a particular DAX cluster or parameter group by providing the name as a parameter. By default, only the events occurring within the last 24 hours are returned; however, you can retrieve up to 14 days' worth of events if necessary.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEvents(new DescribeEventsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEvents.AmazonDaxv3DescribeEvents,
    });
}
catch (ApiException<DescribeEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventsOperationRequest](src/AmazonDynamodb/Requests/Operations/DescribeEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeEventsError](src/AmazonDynamodb/Errors/DescribeEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeParameters(DescribeParametersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the detailed parameter list for a particular parameter group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeParameters(new DescribeParametersOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeParameters.AmazonDaxv3DescribeParameters,
    });
}
catch (ApiException<DescribeParametersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeParametersOperationRequest](src/AmazonDynamodb/Requests/Operations/DescribeParametersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeParametersError](src/AmazonDynamodb/Errors/DescribeParametersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeStream(DescribeStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a stream, including the current status of the stream, its Amazon Resource Name (ARN), the composition of its shards, and its corresponding DynamoDB table. You can call DescribeStream at a maximum rate of 10 times per second. Each shard in the stream has a SequenceNumberRange associated with it. If the SequenceNumberRange has a StartingSequenceNumber but no EndingSequenceNumber, then the shard is still open (able to receive more stream records). If both StartingSequenceNumber and EndingSequenceNumber are present, then that shard is closed and can no longer receive more data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeStream(new DescribeStreamRequest
    {
        XAmzTarget = XAmzTargetDescribeStream.DynamoDbStreams20120810DescribeStream,
    });
}
catch (ApiException<DescribeStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStreamRequest](src/AmazonDynamodb/Requests/Operations/DescribeStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeStreamError](src/AmazonDynamodb/Errors/DescribeStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRecords(GetRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the stream records from a given shard. Specify a shard iterator using the ShardIterator parameter. The shard iterator specifies the position in the shard from which you want to start reading stream records sequentially. If there are no stream records available in the portion of the shard that the iterator points to, GetRecords returns an empty list. Note that it might take multiple calls to get to a portion of the shard that contains stream records. GetRecords can retrieve a maximum of 1 MB of data or 1000 stream records, whichever comes first.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetRecords(new GetRecordsRequest
    {
        XAmzTarget = XAmzTargetGetRecords.DynamoDbStreams20120810GetRecords,
    });
}
catch (ApiException<GetRecordsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecordsRequest](src/AmazonDynamodb/Requests/Operations/GetRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[GetRecordsError](src/AmazonDynamodb/Errors/GetRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetShardIterator(GetShardIteratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a shard iterator. A shard iterator provides information about how to retrieve the stream records from within a shard. Use the shard iterator in a subsequent GetRecords request to read the stream records from the shard. A shard iterator expires 15 minutes after it is returned to the requester.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetShardIterator(new GetShardIteratorRequest
    {
        XAmzTarget = XAmzTargetGetShardIterator.DynamoDbStreams20120810GetShardIterator,
    });
}
catch (ApiException<GetShardIteratorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetShardIteratorRequest](src/AmazonDynamodb/Requests/Operations/GetShardIteratorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[GetShardIteratorError](src/AmazonDynamodb/Errors/GetShardIteratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task IncreaseReplicationFactor2(IncreaseReplicationFactor2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more nodes to a DAX cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.IncreaseReplicationFactor2(new IncreaseReplicationFactor2Request
    {
        XAmzTarget = XAmzTargetIncreaseReplicationFactor.AmazonDaxv3IncreaseReplicationFactor,
    });
}
catch (ApiException<IncreaseReplicationFactor2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IncreaseReplicationFactor2Request](src/AmazonDynamodb/Requests/Operations/IncreaseReplicationFactor2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[IncreaseReplicationFactor2Error](src/AmazonDynamodb/Errors/IncreaseReplicationFactor2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStreams(ListStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array of stream ARNs associated with the current account and endpoint. If the TableName parameter is present, then ListStreams will return only the streams ARNs for that table. You can call ListStreams at a maximum rate of 5 times per second.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListStreams(new ListStreamsRequest
    {
        XAmzTarget = XAmzTargetListStreams.DynamoDbStreams20120810ListStreams,
    });
}
catch (ApiException<ListStreamsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamsRequest](src/AmazonDynamodb/Requests/Operations/ListStreamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ListStreamsError](src/AmazonDynamodb/Errors/ListStreamsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RebootNode2(RebootNode2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reboots a single node of a DAX cluster. The reboot action takes place as soon as possible. During the reboot, the node status is set to REBOOTING. RebootNode restarts the DAX engine process and does not remove the contents of the cache.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RebootNode2(new RebootNode2Request
    {
        XAmzTarget = XAmzTargetRebootNode.AmazonDaxv3RebootNode,
    });
}
catch (ApiException<RebootNode2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RebootNode2Request](src/AmazonDynamodb/Requests/Operations/RebootNode2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[RebootNode2Error](src/AmazonDynamodb/Errors/RebootNode2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SearchVectors(SearchVectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Performs a vector similarity search on a vector index associated with an Amazon DynamoDB table, and returns the most similar items sorted by similarity score based on the distance function configured for the index. Score interpretation depends on the distance function: COSINE - Returns the items with the k smallest scores. Scores range from 0 (identical) to 2 (opposite). Lower scores indicate higher similarity. EUCLIDEAN - Returns the items with the k smallest scores. Scores represent the Euclidean distance between vectors. Lower scores indicate higher similarity. DOT_PRODUCT - Returns the items with the k highest scores. Higher scores indicate higher similarity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SearchVectors(new SearchVectorsRequest
    {
        XAmzTarget = XAmzTargetSearchVectors.DynamoDb20120810SearchVectors,
    });
}
catch (ApiException<SearchVectorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchVectorsRequest](src/AmazonDynamodb/Requests/Operations/SearchVectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[SearchVectorsError](src/AmazonDynamodb/Errors/SearchVectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartBulkPutItems(StartBulkPutItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an asynchronous bulk operation that reads items from Amazon S3 and writes them to an existing DynamoDB table, so you can efficiently load or migrate large datasets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartBulkPutItems(new StartBulkPutItemsRequest
    {
        XAmzTarget = XAmzTargetStartBulkPutItems.DynamoDb20120810StartBulkPutItems,
    });
}
catch (ApiException<StartBulkPutItemsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartBulkPutItemsRequest](src/AmazonDynamodb/Requests/Operations/StartBulkPutItemsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[StartBulkPutItemsError](src/AmazonDynamodb/Errors/StartBulkPutItemsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the association of tags from an Amazon DynamoDB resource. You can call UntagResource up to five times per second, per account. UntagResource is an asynchronous operation. If you issue a ListTagsOfResource request immediately after an UntagResource request, DynamoDB might return your previous tag set, if there was one, or an empty tag set. This is because ListTagsOfResource uses an eventually consistent query, and the metadata for your tags or table might not be available at that moment. Wait for a few seconds, and then try the ListTagsOfResource request again. The application or removal of tags using TagResource and UntagResource APIs is eventually consistent. ListTagsOfResource API will only reflect the changes after a few seconds. For an overview on tagging DynamoDB resources, see Tagging for DynamoDB in the Amazon DynamoDB Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceRequest
    {
        XAmzTarget = XAmzTargetUntagResource.DynamoDb20120810UntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonDynamodb/Requests/Operations/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonDynamodb/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ParameterGroupApi

> Source: [ParameterGroupApi](src/AmazonDynamodb/Api/ParameterGroupApi.cs)

<details>
<summary><code>Task CreateParameterGroup(CreateParameterGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new parameter group. A parameter group is a collection of parameters that you apply to all of the nodes in a DAX cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ParameterGroupApi.CreateParameterGroup(new CreateParameterGroupOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbParameterGroupApi.AmazonDaxv3CreateParameterGroup,
    });
}
catch (ApiException<CreateParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateParameterGroupOperationRequest](src/AmazonDynamodb/Requests/ParameterGroupApi/CreateParameterGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[CreateParameterGroupError](src/AmazonDynamodb/Errors/CreateParameterGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteParameterGroup(DeleteParameterGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified parameter group. You cannot delete a parameter group if it is associated with any DAX clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ParameterGroupApi.DeleteParameterGroup(new DeleteParameterGroupOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteParameterGroup.AmazonDaxv3DeleteParameterGroup,
    });
}
catch (ApiException<DeleteParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteParameterGroupOperationRequest](src/AmazonDynamodb/Requests/ParameterGroupApi/DeleteParameterGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DeleteParameterGroupError](src/AmazonDynamodb/Errors/DeleteParameterGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeParameterGroups(DescribeParameterGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of parameter group descriptions. If a parameter group name is specified, the list will contain only the descriptions for that group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ParameterGroupApi.DescribeParameterGroups(new DescribeParameterGroupsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeParameterGroups.AmazonDaxv3DescribeParameterGroups,
    });
}
catch (ApiException<DescribeParameterGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeParameterGroupsOperationRequest](src/AmazonDynamodb/Requests/ParameterGroupApi/DescribeParameterGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeParameterGroupsError](src/AmazonDynamodb/Errors/DescribeParameterGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateParameterGroup(UpdateParameterGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the parameters of a parameter group. You can modify up to 20 parameters in a single request by submitting a list parameter name and value pairs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ParameterGroupApi.UpdateParameterGroup(new UpdateParameterGroupOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateParameterGroup.AmazonDaxv3UpdateParameterGroup,
    });
}
catch (ApiException<UpdateParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateParameterGroupOperationRequest](src/AmazonDynamodb/Requests/ParameterGroupApi/UpdateParameterGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateParameterGroupError](src/AmazonDynamodb/Errors/UpdateParameterGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Queries

> Source: [Queries](src/AmazonDynamodb/Api/Queries.cs)

<details>
<summary><code>Task ExecuteStatement(ExecuteStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation allows you to perform reads and singleton writes on data stored in DynamoDB, using PartiQL. For PartiQL reads (SELECT statement), if the total number of processed items exceeds the maximum dataset size limit of 1 MB, the read stops and results are returned to the user as a LastEvaluatedKey value to continue the read in a subsequent operation. If the filter criteria in WHERE clause does not match any data, the read will return an empty result set. A single SELECT statement response can return up to the maximum number of items (if using the Limit parameter) or a maximum of 1 MB of data (and then apply any filtering to the results using WHERE clause). If LastEvaluatedKey is present in the response, you need to paginate the result set. If NextToken is present, you need to paginate the result set and include NextToken.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Queries.ExecuteStatement(new ExecuteStatementRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbQueriesApi.DynamoDb20120810ExecuteStatement,
    });
}
catch (ApiException<ExecuteStatementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteStatementRequest](src/AmazonDynamodb/Requests/Queries/ExecuteStatementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ExecuteStatementError](src/AmazonDynamodb/Errors/ExecuteStatementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExecuteTransaction(ExecuteTransactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation allows you to perform transactional reads or writes on data stored in DynamoDB, using PartiQL. The entire transaction must consist of either read statements or write statements, you cannot mix both in one transaction. The EXISTS function is an exception and can be used to check the condition of specific attributes of the item in a similar manner to ConditionCheck in the TransactWriteItems API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Queries.ExecuteTransaction(new ExecuteTransactionRequest
    {
        XAmzTarget = XAmzTargetExecuteTransaction.DynamoDb20120810ExecuteTransaction,
    });
}
catch (ApiException<ExecuteTransactionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteTransactionRequest](src/AmazonDynamodb/Requests/Queries/ExecuteTransactionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ExecuteTransactionError](src/AmazonDynamodb/Errors/ExecuteTransactionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task Query2(Query2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You must provide the name of the partition key attribute and a single value for that attribute. Query returns all items with that partition key value. Optionally, you can provide a sort key attribute and use a comparison operator to refine the search results. Use the KeyConditionExpression parameter to provide a specific value for the partition key. The Query operation will return all of the items from the table or index with that partition key value. You can optionally narrow the scope of the Query operation by specifying a sort key value and a comparison operator in KeyConditionExpression. To further refine the Query results, you can optionally provide a FilterExpression. A FilterExpression determines which items within the results should be returned to you. All of the other results are discarded. A Query operation always returns a result set. If no matching items are found, the result set will be empty. Queries that do not return results consume the minimum number of read capacity units for that type of read operation. DynamoDB calculates the number of read capacity units consumed based on item size, not on the amount of data that is returned to an application. The number of cap

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Queries.Query2(new Query2Request { XAmzTarget = XAmzTargetQuery.DynamoDb20120810Query });
}
catch (ApiException<Query2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[Query2Request](src/AmazonDynamodb/Requests/Queries/Query2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[Query2Error](src/AmazonDynamodb/Errors/Query2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task Scan2(Scan2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The Scan operation returns one or more items and item attributes by accessing every item in a table or a secondary index. To have DynamoDB return fewer items, you can provide a FilterExpression operation. If the total size of scanned items exceeds the maximum dataset size limit of 1 MB, the scan completes and results are returned to the user. The LastEvaluatedKey value is also returned and the requestor can use the LastEvaluatedKey to continue the scan in a subsequent operation. Each scan response also includes number of items that were scanned (ScannedCount) as part of the request. If using a FilterExpression, a scan result can result in no items meeting the criteria and the Count will result in zero. If you did not use a FilterExpression in the scan request, then Count is the same as ScannedCount. Count and ScannedCount only return the count of items specific to a single scan request and, unless the table is less than 1MB, do not represent the total number of items in the table. A single Scan operation first reads up to the maximum number of items set (if using the Limit parameter) or a maximum of 1 MB of data and then applies any filtering to the results if a FilterExpression is

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Queries.Scan2(new Scan2Request { XAmzTarget = XAmzTargetScan.DynamoDb20120810Scan });
}
catch (ApiException<Scan2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[Scan2Request](src/AmazonDynamodb/Requests/Queries/Scan2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[Scan2Error](src/AmazonDynamodb/Errors/Scan2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResourcePolicies

> Source: [ResourcePolicies](src/AmazonDynamodb/Api/ResourcePolicies.cs)

<details>
<summary><code>Task DeleteResourcePolicy(DeleteResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the resource-based policy attached to the resource, which can be a table or stream. DeleteResourcePolicy is an idempotent operation; running it multiple times on the same resource doesn't result in an error response, unless you specify an ExpectedRevisionId, which will then return a PolicyNotFoundException. To make sure that you don't inadvertently lock yourself out of your own resources, the root principal in your Amazon Web Services account can perform DeleteResourcePolicy requests, even if your resource-based policy explicitly denies the root principal's access. DeleteResourcePolicy is an asynchronous operation. If you issue a GetResourcePolicy request immediately after running the DeleteResourcePolicy request, DynamoDB might still return the deleted policy. This is because the policy for your resource might not have been deleted yet. Wait for a few seconds, and then try the GetResourcePolicy request again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicies.DeleteResourcePolicy(new DeleteResourcePolicyRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbResourcePoliciesApi.DynamoDb20120810DeleteResourcePolicy,
    });
}
catch (ApiException<DeleteResourcePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcePolicyRequest](src/AmazonDynamodb/Requests/ResourcePolicies/DeleteResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DeleteResourcePolicyError](src/AmazonDynamodb/Errors/DeleteResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetResourcePolicy(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the resource-based policy document attached to the resource, which can be a table or stream, in JSON format. GetResourcePolicy follows an eventually consistent model. The following list describes the outcomes when you issue the GetResourcePolicy request immediately after issuing another request: If you issue a GetResourcePolicy request immediately after a PutResourcePolicy request, DynamoDB might return a PolicyNotFoundException. If you issue a GetResourcePolicyrequest immediately after a DeleteResourcePolicy request, DynamoDB might return the policy that was present before the deletion request. If you issue a GetResourcePolicy request immediately after a CreateTable request, which includes a resource-based policy, DynamoDB might return a ResourceNotFoundException or a PolicyNotFoundException. Because GetResourcePolicy uses an eventually consistent query, the metadata for your policy or table might not be available at that moment. Wait for a few seconds, and then retry the GetResourcePolicy request. After a GetResourcePolicy request returns a policy created using the PutResourcePolicy request, the policy will be applied in the authorization of requests to the resource. Beca

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicies.GetResourcePolicy(new GetResourcePolicyRequest
    {
        XAmzTarget = XAmzTargetGetResourcePolicy.DynamoDb20120810GetResourcePolicy,
    });
}
catch (ApiException<GetResourcePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcePolicyRequest](src/AmazonDynamodb/Requests/ResourcePolicies/GetResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[GetResourcePolicyError](src/AmazonDynamodb/Errors/GetResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutResourcePolicy(PutResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches a resource-based policy document to the resource, which can be a table or stream. When you attach a resource-based policy using this API, the policy application is eventually consistent . PutResourcePolicy is an idempotent operation; running it multiple times on the same resource using the same policy document will return the same revision ID. If you specify an ExpectedRevisionId that doesn't match the current policy's RevisionId, the PolicyNotFoundException will be returned. PutResourcePolicy is an asynchronous operation. If you issue a GetResourcePolicy request immediately after a PutResourcePolicy request, DynamoDB might return your previous policy, if there was one, or return the PolicyNotFoundException. This is because GetResourcePolicy uses an eventually consistent query, and the metadata for your policy or table might not be available at that moment. Wait for a few seconds, and then try the GetResourcePolicy request again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicies.PutResourcePolicy(new PutResourcePolicyRequest
    {
        XAmzTarget = XAmzTargetPutResourcePolicy.DynamoDb20120810PutResourcePolicy,
    });
}
catch (ApiException<PutResourcePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourcePolicyRequest](src/AmazonDynamodb/Requests/ResourcePolicies/PutResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[PutResourcePolicyError](src/AmazonDynamodb/Errors/PutResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StreamsKinesis

> Source: [StreamsKinesis](src/AmazonDynamodb/Api/StreamsKinesis.cs)

<details>
<summary><code>Task DescribeKinesisStreamingDestination(DescribeKinesisStreamingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the status of Kinesis streaming.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StreamsKinesis.DescribeKinesisStreamingDestination(new DescribeKinesisStreamingDestinationRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbStreamsKinesisApi.DynamoDb20120810DescribeKinesisStreamingDestination,
    });
}
catch (ApiException<DescribeKinesisStreamingDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeKinesisStreamingDestinationRequest](src/AmazonDynamodb/Requests/StreamsKinesis/DescribeKinesisStreamingDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeKinesisStreamingDestinationError](src/AmazonDynamodb/Errors/DescribeKinesisStreamingDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableKinesisStreamingDestination(DisableKinesisStreamingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops replication from the DynamoDB table to the Kinesis data stream. This is done without deleting either of the resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StreamsKinesis.DisableKinesisStreamingDestination(new DisableKinesisStreamingDestinationRequest
    {
        XAmzTarget = XAmzTargetDisableKinesisStreamingDestination.DynamoDb20120810DisableKinesisStreamingDestination,
    });
}
catch (ApiException<DisableKinesisStreamingDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableKinesisStreamingDestinationRequest](src/AmazonDynamodb/Requests/StreamsKinesis/DisableKinesisStreamingDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DisableKinesisStreamingDestinationError](src/AmazonDynamodb/Errors/DisableKinesisStreamingDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableKinesisStreamingDestination(EnableKinesisStreamingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts table data replication to the specified Kinesis data stream at a timestamp chosen during the enable workflow. If this operation doesn't return results immediately, use DescribeKinesisStreamingDestination to check if streaming to the Kinesis data stream is ACTIVE.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StreamsKinesis.EnableKinesisStreamingDestination(new EnableKinesisStreamingDestinationRequest
    {
        XAmzTarget = XAmzTargetEnableKinesisStreamingDestination.DynamoDb20120810EnableKinesisStreamingDestination,
    });
}
catch (ApiException<EnableKinesisStreamingDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableKinesisStreamingDestinationRequest](src/AmazonDynamodb/Requests/StreamsKinesis/EnableKinesisStreamingDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[EnableKinesisStreamingDestinationError](src/AmazonDynamodb/Errors/EnableKinesisStreamingDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateKinesisStreamingDestination(UpdateKinesisStreamingDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The command to update the Kinesis stream destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StreamsKinesis.UpdateKinesisStreamingDestination(new UpdateKinesisStreamingDestinationRequest
    {
        XAmzTarget = XAmzTargetUpdateKinesisStreamingDestination.DynamoDb20120810UpdateKinesisStreamingDestination,
    });
}
catch (ApiException<UpdateKinesisStreamingDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateKinesisStreamingDestinationRequest](src/AmazonDynamodb/Requests/StreamsKinesis/UpdateKinesisStreamingDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateKinesisStreamingDestinationError](src/AmazonDynamodb/Errors/UpdateKinesisStreamingDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SubnetGroupApi

> Source: [SubnetGroupApi](src/AmazonDynamodb/Api/SubnetGroupApi.cs)

<details>
<summary><code>Task CreateSubnetGroup(CreateSubnetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new subnet group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SubnetGroupApi.CreateSubnetGroup(new CreateSubnetGroupOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbSubnetGroupApi.AmazonDaxv3CreateSubnetGroup,
    });
}
catch (ApiException<CreateSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSubnetGroupOperationRequest](src/AmazonDynamodb/Requests/SubnetGroupApi/CreateSubnetGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[CreateSubnetGroupError](src/AmazonDynamodb/Errors/CreateSubnetGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSubnetGroup(DeleteSubnetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a subnet group. You cannot delete a subnet group if it is associated with any DAX clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SubnetGroupApi.DeleteSubnetGroup(new DeleteSubnetGroupOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteSubnetGroup.AmazonDaxv3DeleteSubnetGroup,
    });
}
catch (ApiException<DeleteSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSubnetGroupOperationRequest](src/AmazonDynamodb/Requests/SubnetGroupApi/DeleteSubnetGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DeleteSubnetGroupError](src/AmazonDynamodb/Errors/DeleteSubnetGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeSubnetGroups(DescribeSubnetGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of subnet group descriptions. If a subnet group name is specified, the list will contain only the description of that group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SubnetGroupApi.DescribeSubnetGroups(new DescribeSubnetGroupsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeSubnetGroups.AmazonDaxv3DescribeSubnetGroups,
    });
}
catch (ApiException<DescribeSubnetGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSubnetGroupsOperationRequest](src/AmazonDynamodb/Requests/SubnetGroupApi/DescribeSubnetGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeSubnetGroupsError](src/AmazonDynamodb/Errors/DescribeSubnetGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateSubnetGroup(UpdateSubnetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an existing subnet group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SubnetGroupApi.UpdateSubnetGroup(new UpdateSubnetGroupOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateSubnetGroup.AmazonDaxv3UpdateSubnetGroup,
    });
}
catch (ApiException<UpdateSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSubnetGroupOperationRequest](src/AmazonDynamodb/Requests/SubnetGroupApi/UpdateSubnetGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateSubnetGroupError](src/AmazonDynamodb/Errors/UpdateSubnetGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tables

> Source: [Tables](src/AmazonDynamodb/Api/Tables.cs)

<details>
<summary><code>Task CreateTable(CreateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The CreateTable operation adds a new table to your account. In an Amazon Web Services account, table names must be unique within each Region. That is, you can have two tables with same name if you create the tables in different Regions. CreateTable is an asynchronous operation. Upon receiving a CreateTable request, DynamoDB immediately returns a response with a TableStatus of CREATING. After the table is created, DynamoDB sets the TableStatus to ACTIVE. You can perform read and write operations only on an ACTIVE table. You can optionally define secondary indexes on the new table, as part of the CreateTable operation. If you want to create multiple tables with secondary indexes on them, you must create the tables sequentially. Only one table with secondary indexes can be in the CREATING state at any given time. You can use the DescribeTable action to check the table status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.CreateTable(new CreateTableRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbTablesApi.DynamoDb20120810CreateTable,
    });
}
catch (ApiException<CreateTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTableRequest](src/AmazonDynamodb/Requests/Tables/CreateTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[CreateTableError](src/AmazonDynamodb/Errors/CreateTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteTable(DeleteTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The DeleteTable operation deletes a table and all of its items. After a DeleteTable request, the specified table is in the DELETING state until DynamoDB completes the deletion. If the table is in the ACTIVE state, you can delete it. If a table is in CREATING or UPDATING states, then DynamoDB returns a ResourceInUseException. If the specified table does not exist, DynamoDB returns a ResourceNotFoundException. If table is already in the DELETING state, no error is returned. DynamoDB might continue to accept data read and write operations, such as GetItem and PutItem, on a table in the DELETING state until the table deletion is complete. For the full list of table states, see TableStatus. When you delete a table, any indexes on that table are also deleted. If you have DynamoDB Streams enabled on the table, then the corresponding stream on that table goes into the DISABLED state, and the stream is automatically deleted after 24 hours. Use the DescribeTable action to check the status of the table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.DeleteTable(new DeleteTableRequest
    {
        XAmzTarget = XAmzTargetDeleteTable.DynamoDb20120810DeleteTable,
    });
}
catch (ApiException<DeleteTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTableRequest](src/AmazonDynamodb/Requests/Tables/DeleteTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DeleteTableError](src/AmazonDynamodb/Errors/DeleteTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEndpoints(DescribeEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the regional endpoint information. For more information on policy permissions, please see Internetwork traffic privacy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.DescribeEndpoints(new DescribeEndpointsRequest
    {
        XAmzTarget = XAmzTargetDescribeEndpoints.DynamoDb20120810DescribeEndpoints,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEndpointsRequest](src/AmazonDynamodb/Requests/Tables/DescribeEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDynamodb/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLimits(DescribeLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current provisioned-capacity quotas for your Amazon Web Services account in a Region, both for the Region as a whole and for any one DynamoDB table that you create there. When you establish an Amazon Web Services account, the account has initial quotas on the maximum read capacity units and write capacity units that you can provision across all of your DynamoDB tables in a given Region. Also, there are per-table quotas that apply when you create a table there. For more information, see Service, Account, and Table Quotas page in the Amazon DynamoDB Developer Guide. Although you can increase these quotas by filing a case at Amazon Web Services Support Center, obtaining the increase is not instantaneous. The DescribeLimits action lets you write code to compare the capacity you are currently using to those quotas imposed by your account so that you have enough time to apply for an increase before you hit a quota. For example, you could use one of the Amazon Web Services SDKs to do the following: Call DescribeLimits for a particular Region to obtain your current account quotas on provisioned capacity there. Create a variable to hold the aggregate read capacity units provisio

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.DescribeLimits(new DescribeLimitsRequest
    {
        XAmzTarget = XAmzTargetDescribeLimits.DynamoDb20120810DescribeLimits,
    });
}
catch (ApiException<DescribeLimitsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLimitsRequest](src/AmazonDynamodb/Requests/Tables/DescribeLimitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeLimitsError](src/AmazonDynamodb/Errors/DescribeLimitsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTable(DescribeTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the table, including the current status of the table, when it was created, the primary key schema, and any indexes on the table. If you issue a DescribeTable request immediately after a CreateTable request, DynamoDB might return a ResourceNotFoundException. This is because DescribeTable uses an eventually consistent query, and the metadata for your table might not be available at that moment. Wait for a few seconds, and then try the DescribeTable request again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.DescribeTable(new DescribeTableRequest
    {
        XAmzTarget = XAmzTargetDescribeTable.DynamoDb20120810DescribeTable,
    });
}
catch (ApiException<DescribeTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTableRequest](src/AmazonDynamodb/Requests/Tables/DescribeTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeTableError](src/AmazonDynamodb/Errors/DescribeTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTableReplicaAutoScaling(DescribeTableReplicaAutoScalingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes auto scaling settings across replicas of the global table at once.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.DescribeTableReplicaAutoScaling(new DescribeTableReplicaAutoScalingRequest
    {
        XAmzTarget = XAmzTargetDescribeTableReplicaAutoScaling.DynamoDb20120810DescribeTableReplicaAutoScaling,
    });
}
catch (ApiException<DescribeTableReplicaAutoScalingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTableReplicaAutoScalingRequest](src/AmazonDynamodb/Requests/Tables/DescribeTableReplicaAutoScalingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeTableReplicaAutoScalingError](src/AmazonDynamodb/Errors/DescribeTableReplicaAutoScalingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportTableToPointInTime2(ExportTableToPointInTime2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Exports table data to an S3 bucket. The table must have point in time recovery enabled, and you can export data from any time within the point in time recovery window.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.ExportTableToPointInTime2(new ExportTableToPointInTime2Request
    {
        XAmzTarget = XAmzTargetExportTableToPointInTime.DynamoDb20120810ExportTableToPointInTime,
    });
}
catch (ApiException<ExportTableToPointInTime2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportTableToPointInTime2Request](src/AmazonDynamodb/Requests/Tables/ExportTableToPointInTime2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ExportTableToPointInTime2Error](src/AmazonDynamodb/Errors/ExportTableToPointInTime2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ImportTable2(ImportTable2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Imports table data from an S3 bucket.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.ImportTable2(new ImportTable2Request
    {
        XAmzTarget = XAmzTargetImportTable.DynamoDb20120810ImportTable,
    });
}
catch (ApiException<ImportTable2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportTable2Request](src/AmazonDynamodb/Requests/Tables/ImportTable2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ImportTable2Error](src/AmazonDynamodb/Errors/ImportTable2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTables(ListTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array of table names associated with the current account and endpoint. The output from ListTables is paginated, with each page returning a maximum of 100 table names.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.ListTables(new ListTablesRequest
    {
        XAmzTarget = XAmzTargetListTables.DynamoDb20120810ListTables,
    });
}
catch (ApiException<ListTablesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTablesRequest](src/AmazonDynamodb/Requests/Tables/ListTablesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ListTablesError](src/AmazonDynamodb/Errors/ListTablesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RestoreTableFromBackup2(RestoreTableFromBackup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new table from an existing backup. Any number of users can execute up to 50 concurrent restores (any type of restore) in a given account. You can call RestoreTableFromBackup at a maximum rate of 10 times per second. You must manually set up the following on the restored table: Auto scaling policies IAM policies Amazon CloudWatch metrics and alarms Tags Stream settings Time to Live (TTL) settings

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.RestoreTableFromBackup2(new RestoreTableFromBackup2Request
    {
        XAmzTarget = XAmzTargetRestoreTableFromBackup.DynamoDb20120810RestoreTableFromBackup,
    });
}
catch (ApiException<RestoreTableFromBackup2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreTableFromBackup2Request](src/AmazonDynamodb/Requests/Tables/RestoreTableFromBackup2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[RestoreTableFromBackup2Error](src/AmazonDynamodb/Errors/RestoreTableFromBackup2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RestoreTableToPointInTime2(RestoreTableToPointInTime2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores the specified table to the specified point in time within EarliestRestorableDateTime and LatestRestorableDateTime. You can restore your table to any point in time in the last 35 days. You can set the recovery period to any value between 1 and 35 days. Any number of users can execute up to 50 concurrent restores (any type of restore) in a given account. When you restore using point in time recovery, DynamoDB restores your table data to the state based on the selected date and time (day:hour:minute:second) to a new table. Along with data, the following are also included on the new restored table using point in time recovery: Global secondary indexes (GSIs) Local secondary indexes (LSIs) Provisioned read and write capacity Encryption settings All these settings come from the current settings of the source table at the time of restore. You must manually set up the following on the restored table: Auto scaling policies IAM policies Amazon CloudWatch metrics and alarms Tags Stream settings Time to Live (TTL) settings Point in time recovery settings

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.RestoreTableToPointInTime2(new RestoreTableToPointInTime2Request
    {
        XAmzTarget = XAmzTargetRestoreTableToPointInTime.DynamoDb20120810RestoreTableToPointInTime,
    });
}
catch (ApiException<RestoreTableToPointInTime2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreTableToPointInTime2Request](src/AmazonDynamodb/Requests/Tables/RestoreTableToPointInTime2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[RestoreTableToPointInTime2Error](src/AmazonDynamodb/Errors/RestoreTableToPointInTime2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTable(UpdateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the provisioned throughput settings, global secondary indexes, DynamoDB Streams settings, or global table replica settings for a given table. You can only perform one of the following operations at once: Modify the provisioned throughput settings of the table. Remove a global secondary index from the table. Create a new global secondary index on the table. After the index begins backfilling, you can use UpdateTable to perform other operations. Enable or disable disassociation protection for the local global table replica. Disassociate the local global table replica and keep it as a standalone regional table. The Disassociate action must be the only replica update in the request. If the request includes any other update, UpdateTable fails with a ValidationException and the disassociation does not start. UpdateTable is an asynchronous operation; while it's executing, the table status changes from ACTIVE to UPDATING. While it's UPDATING, you can't issue another UpdateTable request. Use DescribeTable to monitor the table's status. To use this operation to disassociate a local replica, you must have the dynamodb:UpdateTable and dynamodb:DisassociateTableReplica IAM permissions

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.UpdateTable(new UpdateTableRequest
    {
        XAmzTarget = XAmzTargetUpdateTable.DynamoDb20120810UpdateTable,
    });
}
catch (ApiException<UpdateTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTableRequest](src/AmazonDynamodb/Requests/Tables/UpdateTableRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateTableError](src/AmazonDynamodb/Errors/UpdateTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTableReplicaAutoScaling(UpdateTableReplicaAutoScalingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates auto scaling settings on your global tables at once.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.UpdateTableReplicaAutoScaling(new UpdateTableReplicaAutoScalingRequest
    {
        XAmzTarget = XAmzTargetUpdateTableReplicaAutoScaling.DynamoDb20120810UpdateTableReplicaAutoScaling,
    });
}
catch (ApiException<UpdateTableReplicaAutoScalingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTableReplicaAutoScalingRequest](src/AmazonDynamodb/Requests/Tables/UpdateTableReplicaAutoScalingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateTableReplicaAutoScalingError](src/AmazonDynamodb/Errors/UpdateTableReplicaAutoScalingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonDynamodb/Api/Tags.cs)

<details>
<summary><code>Task ListTags(ListTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all of the tags for a DAX cluster. You can call ListTags up to 10 times per second, per account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.ListTags(new ListTagsOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbTagsApi.AmazonDaxv3ListTags,
    });
}
catch (ApiException<ListTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsOperationRequest](src/AmazonDynamodb/Requests/Tags/ListTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ListTagsError](src/AmazonDynamodb/Errors/ListTagsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsOfResource(ListTagsOfResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all tags on an Amazon DynamoDB resource. You can call ListTagsOfResource up to 10 times per second, per account. For an overview on tagging DynamoDB resources, see Tagging for DynamoDB in the Amazon DynamoDB Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.ListTagsOfResource(new ListTagsOfResourceRequest
    {
        XAmzTarget = XAmzTargetListTagsOfResource.DynamoDb20120810ListTagsOfResource,
    });
}
catch (ApiException<ListTagsOfResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsOfResourceRequest](src/AmazonDynamodb/Requests/Tags/ListTagsOfResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ListTagsOfResourceError](src/AmazonDynamodb/Errors/ListTagsOfResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associate a set of tags with an Amazon DynamoDB resource. You can then activate these user-defined tags so that they appear on the Billing and Cost Management console for cost allocation tracking. You can call TagResource up to five times per second, per account. TagResource is an asynchronous operation. If you issue a ListTagsOfResource request immediately after a TagResource request, DynamoDB might return your previous tag set, if there was one, or an empty tag set. This is because ListTagsOfResource uses an eventually consistent query, and the metadata for your tags or table might not be available at that moment. Wait for a few seconds, and then try the ListTagsOfResource request again. The application or removal of tags using TagResource and UntagResource APIs is eventually consistent. ListTagsOfResource API will only reflect the changes after a few seconds. For an overview on tagging DynamoDB resources, see Tagging for DynamoDB in the Amazon DynamoDB Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.TagResource(new TagResourceRequest
    {
        XAmzTarget = XAmzTargetTagResource.DynamoDb20120810TagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonDynamodb/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonDynamodb/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Transactions

> Source: [Transactions](src/AmazonDynamodb/Api/Transactions.cs)

<details>
<summary><code>Task ExecuteTransaction2(ExecuteTransaction2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation allows you to perform transactional reads or writes on data stored in DynamoDB, using PartiQL. The entire transaction must consist of either read statements or write statements, you cannot mix both in one transaction. The EXISTS function is an exception and can be used to check the condition of specific attributes of the item in a similar manner to ConditionCheck in the TransactWriteItems API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Transactions.ExecuteTransaction2(new ExecuteTransaction2Request
    {
        XAmzTarget = XAmzTargetExecuteTransaction.DynamoDb20120810ExecuteTransaction,
    });
}
catch (ApiException<ExecuteTransaction2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteTransaction2Request](src/AmazonDynamodb/Requests/Transactions/ExecuteTransaction2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[ExecuteTransaction2Error](src/AmazonDynamodb/Errors/ExecuteTransaction2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TransactGetItems2(TransactGetItems2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

TransactGetItems is a synchronous operation that atomically retrieves multiple items from one or more tables (but not from indexes) in a single account and Region. A TransactGetItems call can contain up to 100 TransactGetItem objects, each of which contains a Get structure that specifies an item to retrieve from a table in the account and Region. A call to TransactGetItems cannot retrieve items from tables in more than one Amazon Web Services account or Region. The aggregate size of the items in the transaction cannot exceed 4 MB. DynamoDB rejects the entire TransactGetItems request if any of the following is true: A conflicting operation is in the process of updating an item to be read. There is insufficient provisioned capacity for the transaction to be completed. There is a user error, such as an invalid data format. The aggregate size of the items in the transaction exceeded 4 MB.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Transactions.TransactGetItems2(new TransactGetItems2Request
    {
        XAmzTarget = XAmzTargetTransactGetItems.DynamoDb20120810TransactGetItems,
    });
}
catch (ApiException<TransactGetItems2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TransactGetItems2Request](src/AmazonDynamodb/Requests/Transactions/TransactGetItems2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[TransactGetItems2Error](src/AmazonDynamodb/Errors/TransactGetItems2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TransactWriteItems2(TransactWriteItems2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

TransactWriteItems is a synchronous write operation that groups up to 100 action requests. These actions can target items in different tables, but not in different Amazon Web Services accounts or Regions, and no two actions can target the same item. For example, you cannot both ConditionCheck and Update the same item. The aggregate size of the items in the transaction cannot exceed 4 MB. The actions are completed atomically so that either all of them succeed, or all of them fail. They are defined by the following objects: Put — Initiates a PutItem operation to write a new item. This structure specifies the primary key of the item to be written, the name of the table to write it in, an optional condition expression that must be satisfied for the write to succeed, a list of the item's attributes, and a field indicating whether to retrieve the item's attributes if the condition is not met. Update — Initiates an UpdateItem operation to update an existing item. This structure specifies the primary key of the item to be updated, the name of the table where it resides, an optional condition expression that must be satisfied for the update to succeed, an expression that defines one or more

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Transactions.TransactWriteItems2(new TransactWriteItems2Request
    {
        XAmzTarget = XAmzTargetTransactWriteItems.DynamoDb20120810TransactWriteItems,
    });
}
catch (ApiException<TransactWriteItems2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TransactWriteItems2Request](src/AmazonDynamodb/Requests/Transactions/TransactWriteItems2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[TransactWriteItems2Error](src/AmazonDynamodb/Errors/TransactWriteItems2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ttl

> Source: [Ttl](src/AmazonDynamodb/Api/Ttl.cs)

<details>
<summary><code>Task DescribeTimeToLive(DescribeTimeToLiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gives a description of the Time to Live (TTL) status on the specified table.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Ttl.DescribeTimeToLive(new DescribeTimeToLiveRequest
    {
        XAmzTarget = XAmzTargetAmazonDynamoDbTtlApi.DynamoDb20120810DescribeTimeToLive,
    });
}
catch (ApiException<DescribeTimeToLiveError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTimeToLiveRequest](src/AmazonDynamodb/Requests/Ttl/DescribeTimeToLiveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[DescribeTimeToLiveError](src/AmazonDynamodb/Errors/DescribeTimeToLiveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTimeToLive(UpdateTimeToLiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The UpdateTimeToLive method enables or disables Time to Live (TTL) for the specified table. A successful UpdateTimeToLive call returns the current TimeToLiveSpecification. It can take up to one hour for the change to fully process. Any additional UpdateTimeToLive calls for the same table during this one hour duration result in a ValidationException. TTL compares the current time in epoch time format to the time stored in the TTL attribute of an item. If the epoch time value stored in the attribute is less than the current time, the item is marked as expired and subsequently deleted. The epoch time format is the number of seconds elapsed since 12:00:00 AM January 1, 1970 UTC. DynamoDB deletes expired items on a best-effort basis to ensure availability of throughput for other data operations. DynamoDB typically deletes expired items within two days of expiration. The exact duration within which an item gets deleted after expiration is specific to the nature of the workload. Items that have expired and not been deleted will still show up in reads, queries, and scans. As items are deleted, they are removed from any local secondary index and global secondary index immediately in the sam

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Ttl.UpdateTimeToLive(new UpdateTimeToLiveRequest
    {
        XAmzTarget = XAmzTargetUpdateTimeToLive.DynamoDb20120810UpdateTimeToLive,
    });
}
catch (ApiException<UpdateTimeToLiveError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTimeToLiveRequest](src/AmazonDynamodb/Requests/Ttl/UpdateTimeToLiveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDynamodb/Core/Exceptions/ApiException.cs)&lt;[UpdateTimeToLiveError](src/AmazonDynamodb/Errors/UpdateTimeToLiveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

