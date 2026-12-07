using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record S3BucketSource
{
    /// <summary>
    /// The account number of the S3 bucket that is being imported from. If the bucket is owned by the requester this is optional.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BucketOwner")]
    public string? S3BucketOwner { get; init; }

    /// <summary>
    /// The S3 bucket that is being imported from.
    /// </summary>
    [JsonPropertyName("S3Bucket")]
    public required string S3Bucket
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The key prefix shared by all S3 Objects that are being imported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3KeyPrefix")]
    public string? S3KeyPrefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
