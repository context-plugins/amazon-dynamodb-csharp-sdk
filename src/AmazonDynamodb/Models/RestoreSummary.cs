using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record RestoreSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the backup from which the table was restored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceBackupArn")]
    public string? SourceBackupArn { get; init; }

    /// <summary>
    /// The ARN of the source table of the backup that is being restored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTableArn")]
    public string? SourceTableArn { get; init; }

    /// <summary>
    /// Point in time or source backup time.
    /// </summary>
    [JsonPropertyName("RestoreDateTime")]
    public required DateTimeOffset RestoreDateTime { get; init; }

    /// <summary>
    /// Indicates if a restore is in progress or not.
    /// </summary>
    [JsonPropertyName("RestoreInProgress")]
    public required bool RestoreInProgress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
