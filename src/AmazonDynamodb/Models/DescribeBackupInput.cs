using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DescribeBackupInput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the backup.
    /// </summary>
    [JsonPropertyName("BackupArn")]
    public required string BackupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
