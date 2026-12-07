using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record OutputS3Configuration
{
    /// <summary>
    /// The Amazon Web Services account ID of the output bucket owner. If you omit this value, DynamoDB uses the Amazon Web Services account ID of the requester. S3BucketOwner is required when the bucket is owned by another Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BucketOwner")]
    public string? S3BucketOwner { get; init; }

    /// <summary>
    /// The name of the Amazon S3 bucket where DynamoDB writes output records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Bucket")]
    public string? S3Bucket { get; init; }

    /// <summary>
    /// An optional key prefix under which DynamoDB writes the output records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3KeyPrefix")]
    public string? S3KeyPrefix { get; init; }

    /// <summary>
    /// The server-side encryption algorithm for the output objects. Valid values are AES256 and KMS. If you don't specify a value, Amazon S3 applies the destination bucket's default encryption settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3SseAlgorithm")]
    public S3SseAlgorithm? S3SseAlgorithm { get; init; }

    /// <summary>
    /// The identifier of the KMS key that encrypts the output objects. Specify this value when S3SseAlgorithm is KMS. Don't specify it when the algorithm is AES256.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3SseKmsKeyId")]
    public string? S3SseKmsKeyId { get; init; }

    /// <summary>
    /// The following values describe the types of output that DynamoDB writes for individual input items. Include one or both values. ERROR Reports input records or input objects that DynamoDB couldn't process. This includes malformed input and item validation failures, such as a missing or incorrectly typed primary key attribute or an item that exceeds a DynamoDB limit. CONDITION_CHECK_FAILURE Reports the attempted item and, when present, the existing item for a write whose condition expression evaluates to false.
    /// </summary>
    [JsonPropertyName("OutputType")]
    public required IReadOnlyList<OutputType> OutputType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OutputS3Configuration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return S3BucketOwner.ValueEquals(other.S3BucketOwner)
            && S3Bucket.ValueEquals(other.S3Bucket)
            && S3KeyPrefix.ValueEquals(other.S3KeyPrefix)
            && S3SseAlgorithm.ValueEquals(other.S3SseAlgorithm)
            && S3SseKmsKeyId.ValueEquals(other.S3SseKmsKeyId)
            && OutputType.ValueEquals(other.OutputType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(S3BucketOwner);
        hash.AddValue(S3Bucket);
        hash.AddValue(S3KeyPrefix);
        hash.AddValue(S3SseAlgorithm);
        hash.AddValue(S3SseKmsKeyId);
        hash.AddValue(OutputType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
