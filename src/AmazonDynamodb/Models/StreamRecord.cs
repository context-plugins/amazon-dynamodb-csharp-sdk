using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record StreamRecord
{
    /// <summary>
    /// The approximate date and time when the stream record was created, in UNIX epoch time format and rounded down to the closest second. Some tools and SDKs may convert this value to a different format, such as ISO 8601.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApproximateCreationDateTime")]
    public DateTimeOffset? ApproximateCreationDateTime { get; init; }

    /// <summary>
    /// The primary key attribute(s) for the DynamoDB item that was modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Keys")]
    public IReadOnlyDictionary<string, AttributeValue>? Keys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The item in the DynamoDB table as it appeared after it was modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewImage")]
    public IReadOnlyDictionary<string, AttributeValue>? NewImage
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The item in the DynamoDB table as it appeared before it was modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OldImage")]
    public IReadOnlyDictionary<string, AttributeValue>? OldImage
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The sequence number of the stream record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SequenceNumber")]
    public string? SequenceNumber { get; init; }

    /// <summary>
    /// The size of the stream record, in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SizeBytes")]
    public int? SizeBytes { get; init; }

    /// <summary>
    /// The type of data from the modified DynamoDB item that was captured in this stream record: KEYS_ONLY - only the key attributes of the modified item. NEW_IMAGE - the entire item, as it appeared after it was modified. OLD_IMAGE - the entire item, as it appeared before it was modified. NEW_AND_OLD_IMAGES - both the new and the old item images of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamViewType")]
    public StreamViewTypeStreamRecord? StreamViewType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StreamRecord? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApproximateCreationDateTime.ValueEquals(other.ApproximateCreationDateTime)
            && Keys.ValueEquals(other.Keys)
            && NewImage.ValueEquals(other.NewImage)
            && OldImage.ValueEquals(other.OldImage)
            && SequenceNumber.ValueEquals(other.SequenceNumber)
            && SizeBytes.ValueEquals(other.SizeBytes)
            && StreamViewType.ValueEquals(other.StreamViewType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApproximateCreationDateTime);
        hash.AddValue(Keys);
        hash.AddValue(NewImage);
        hash.AddValue(OldImage);
        hash.AddValue(SequenceNumber);
        hash.AddValue(SizeBytes);
        hash.AddValue(StreamViewType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
