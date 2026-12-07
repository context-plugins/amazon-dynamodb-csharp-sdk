using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record TableClassSummaryAmazonDynamoDbTablesApi
{
    /// <summary>
    /// The table class of the specified table. Valid values are STANDARD and STANDARD_INFREQUENT_ACCESS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableClass")]
    public TableClassTableClassSummary? TableClass { get; init; }

    /// <summary>
    /// The date and time at which the table class was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateDateTime")]
    public DateTimeOffset? LastUpdateDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
