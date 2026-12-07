using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record BillingModeSummary
{
    /// <summary>
    /// Controls how you are charged for read and write throughput and how you manage capacity. This setting can be changed later. PROVISIONED - Sets the read/write capacity mode to PROVISIONED. We recommend using PROVISIONED for predictable workloads. PAY_PER_REQUEST - Sets the read/write capacity mode to PAY_PER_REQUEST. We recommend using PAY_PER_REQUEST for unpredictable workloads.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingMode")]
    public BillingMode? BillingMode { get; init; }

    /// <summary>
    /// Represents the time when PAY_PER_REQUEST was last set as the read/write capacity mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateToPayPerRequestDateTime")]
    public DateTimeOffset? LastUpdateToPayPerRequestDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
