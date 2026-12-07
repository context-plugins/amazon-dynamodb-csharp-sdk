using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record ProvisionedThroughputOverride
{
    /// <summary>
    /// Replica-specific read capacity units. If not specified, uses the source table's read capacity settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadCapacityUnits")]
    public int? ReadCapacityUnits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
