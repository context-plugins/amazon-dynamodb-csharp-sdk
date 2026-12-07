using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record ContinuousBackupsDescription
{
    /// <summary>
    /// ContinuousBackupsStatus can be one of the following states: ENABLED, DISABLED
    /// </summary>
    [JsonPropertyName("ContinuousBackupsStatus")]
    public required ContinuousBackupsStatus ContinuousBackupsStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointInTimeRecoveryDescription")]
    public PointInTimeRecoveryDescription? PointInTimeRecoveryDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
