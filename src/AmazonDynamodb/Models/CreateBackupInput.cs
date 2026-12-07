using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record CreateBackupInput
{
    /// <summary>
    /// The name of the table. You can also provide the Amazon Resource Name (ARN) of the table in this parameter.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specified name for the backup.
    /// </summary>
    [JsonPropertyName("BackupName")]
    public required string BackupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
