using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record PointInTimeRecoveryDescription
{
    /// <summary>
    /// The current state of point in time recovery: ENABLED - Point in time recovery is enabled. DISABLED - Point in time recovery is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointInTimeRecoveryStatus")]
    public PointInTimeRecoveryStatus? PointInTimeRecoveryStatus { get; init; }

    /// <summary>
    /// The number of preceding days for which continuous backups are taken and maintained. Your table data is only recoverable to any point-in-time from within the configured recovery period. This parameter is optional.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecoveryPeriodInDays")]
    public int? RecoveryPeriodInDays { get; init; }

    /// <summary>
    /// Specifies the earliest point in time you can restore your table to. You can restore your table to any point in time during the last 35 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EarliestRestorableDateTime")]
    public DateTimeOffset? EarliestRestorableDateTime { get; init; }

    /// <summary>
    /// LatestRestorableDateTime is typically 5 minutes before the current time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestRestorableDateTime")]
    public DateTimeOffset? LatestRestorableDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
