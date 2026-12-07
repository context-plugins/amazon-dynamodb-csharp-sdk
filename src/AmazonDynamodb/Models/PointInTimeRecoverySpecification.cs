using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record PointInTimeRecoverySpecification
{
    /// <summary>
    /// Indicates whether point in time recovery is enabled (true) or disabled (false) on the table.
    /// </summary>
    [JsonPropertyName("PointInTimeRecoveryEnabled")]
    public required bool PointInTimeRecoveryEnabled { get; init; }

    /// <summary>
    /// The number of preceding days for which continuous backups are taken and maintained. Your table data is only recoverable to any point-in-time from within the configured recovery period. This parameter is optional. If no value is provided, the value will default to 35.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecoveryPeriodInDays")]
    public int? RecoveryPeriodInDays { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
