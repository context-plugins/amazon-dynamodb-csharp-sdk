using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record StreamDescription
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamArn")]
    public string? StreamArn { get; init; }

    /// <summary>
    /// A timestamp, in ISO 8601 format, for this stream. Note that LatestStreamLabel is not a unique identifier for the stream, because it is possible that a stream from another table might have the same timestamp. However, the combination of the following three elements is guaranteed to be unique: the Amazon Web Services customer ID. the table name the StreamLabel
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamLabel")]
    public string? StreamLabel { get; init; }

    /// <summary>
    /// Indicates the current status of the stream: ENABLING - Streams is currently being enabled on the DynamoDB table. ENABLED - the stream is enabled. DISABLING - Streams is currently being disabled on the DynamoDB table. DISABLED - the stream is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamStatus")]
    public StreamStatus? StreamStatus { get; init; }

    /// <summary>
    /// Indicates the format of the records within this stream: KEYS_ONLY - only the key attributes of items that were modified in the DynamoDB table. NEW_IMAGE - entire items from the table, as they appeared after they were modified. OLD_IMAGE - entire items from the table, as they appeared before they were modified. NEW_AND_OLD_IMAGES - both the new and the old images of the items from the table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamViewType")]
    public StreamViewTypeAmazonDynamoDbOperationsApi? StreamViewType { get; init; }

    /// <summary>
    /// The date and time when the request to create this stream was issued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationRequestDateTime")]
    public DateTimeOffset? CreationRequestDateTime { get; init; }

    /// <summary>
    /// The DynamoDB table with which the stream is associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableName")]
    public string? TableName { get; init; }

    /// <summary>
    /// The key attribute(s) of the stream's DynamoDB table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeySchema")]
    public IReadOnlyList<KeySchemaElement>? KeySchema { get; init; }

    /// <summary>
    /// The shards that comprise the stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Shards")]
    public IReadOnlyList<Shard>? Shards { get; init; }

    /// <summary>
    /// The shard ID of the item where the operation stopped, inclusive of the previous result set. Use this value to start a new operation, excluding this value in the new request. If LastEvaluatedShardId is empty, then the "last page" of results has been processed and there is currently no more data to be retrieved. If LastEvaluatedShardId is not empty, it does not necessarily mean that there is more data in the result set. The only way to know when you have reached the end of the result set is when LastEvaluatedShardId is empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastEvaluatedShardId")]
    public string? LastEvaluatedShardId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StreamDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StreamArn.ValueEquals(other.StreamArn)
            && StreamLabel.ValueEquals(other.StreamLabel)
            && StreamStatus.ValueEquals(other.StreamStatus)
            && StreamViewType.ValueEquals(other.StreamViewType)
            && CreationRequestDateTime.ValueEquals(other.CreationRequestDateTime)
            && TableName.ValueEquals(other.TableName)
            && KeySchema.ValueEquals(other.KeySchema)
            && Shards.ValueEquals(other.Shards)
            && LastEvaluatedShardId.ValueEquals(other.LastEvaluatedShardId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StreamArn);
        hash.AddValue(StreamLabel);
        hash.AddValue(StreamStatus);
        hash.AddValue(StreamViewType);
        hash.AddValue(CreationRequestDateTime);
        hash.AddValue(TableName);
        hash.AddValue(KeySchema);
        hash.AddValue(Shards);
        hash.AddValue(LastEvaluatedShardId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
