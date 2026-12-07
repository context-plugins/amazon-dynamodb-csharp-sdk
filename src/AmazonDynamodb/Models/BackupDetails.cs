using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record BackupDetails
{
    /// <summary>
    /// ARN associated with the backup.
    /// </summary>
    [JsonPropertyName("BackupArn")]
    public required string BackupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Name of the requested backup.
    /// </summary>
    [JsonPropertyName("BackupName")]
    public required string BackupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Size of the backup in bytes. DynamoDB updates this value approximately every six hours. Recent changes might not be reflected in this value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupSizeBytes")]
    public int? BackupSizeBytes { get; init; }

    /// <summary>
    /// Backup can be in one of the following states: CREATING, ACTIVE, DELETED.
    /// </summary>
    [JsonPropertyName("BackupStatus")]
    public required BackupStatus BackupStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// BackupType: USER - You create and manage these using the on-demand backup feature. SYSTEM - If you delete a table with point-in-time recovery enabled, a SYSTEM backup is automatically created and is retained for 35 days (at no additional cost). System backups allow you to restore the deleted table to the state it was in just before the point of deletion. AWS_BACKUP - On-demand backup created by you from Backup service.
    /// </summary>
    [JsonPropertyName("BackupType")]
    public required BackupType BackupType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time at which the backup was created. This is the request time of the backup.
    /// </summary>
    [JsonPropertyName("BackupCreationDateTime")]
    public required DateTimeOffset BackupCreationDateTime { get; init; }

    /// <summary>
    /// Time at which the automatic on-demand backup created by DynamoDB will expire. This SYSTEM on-demand backup expires automatically 35 days after its creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BackupExpiryDateTime")]
    public DateTimeOffset? BackupExpiryDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
