using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record SourceTableDetails
{
    /// <summary>
    /// The name of the table for which the backup was created.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique identifier for the table for which the backup was created.
    /// </summary>
    [JsonPropertyName("TableId")]
    public required string TableId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN of the table for which backup was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableArn")]
    public string? TableArn { get; init; }

    /// <summary>
    /// Size of the table in bytes. Note that this is an approximate value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableSizeBytes")]
    public int? TableSizeBytes { get; init; }

    /// <summary>
    /// Schema of the table.
    /// </summary>
    [JsonPropertyName("KeySchema")]
    public required IReadOnlyList<KeySchemaElement> KeySchema
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time when the source table was created.
    /// </summary>
    [JsonPropertyName("TableCreationDateTime")]
    public required DateTimeOffset TableCreationDateTime { get; init; }

    [JsonPropertyName("ProvisionedThroughput")]
    public required ProvisionedThroughput ProvisionedThroughput
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandThroughput")]
    public OnDemandThroughput? OnDemandThroughput { get; init; }

    /// <summary>
    /// Number of items in the table. Note that this is an approximate value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ItemCount")]
    public int? ItemCount { get; init; }

    /// <summary>
    /// Controls how you are charged for read and write throughput and how you manage capacity. This setting can be changed later. PROVISIONED - Sets the read/write capacity mode to PROVISIONED. We recommend using PROVISIONED for predictable workloads. PAY_PER_REQUEST - Sets the read/write capacity mode to PAY_PER_REQUEST. We recommend using PAY_PER_REQUEST for unpredictable workloads.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingMode")]
    public BillingMode? BillingMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SourceTableDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TableName.ValueEquals(other.TableName)
            && TableId.ValueEquals(other.TableId)
            && TableArn.ValueEquals(other.TableArn)
            && TableSizeBytes.ValueEquals(other.TableSizeBytes)
            && KeySchema.ValueEquals(other.KeySchema)
            && TableCreationDateTime.ValueEquals(other.TableCreationDateTime)
            && ProvisionedThroughput.ValueEquals(other.ProvisionedThroughput)
            && OnDemandThroughput.ValueEquals(other.OnDemandThroughput)
            && ItemCount.ValueEquals(other.ItemCount)
            && BillingMode.ValueEquals(other.BillingMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TableName);
        hash.AddValue(TableId);
        hash.AddValue(TableArn);
        hash.AddValue(TableSizeBytes);
        hash.AddValue(KeySchema);
        hash.AddValue(TableCreationDateTime);
        hash.AddValue(ProvisionedThroughput);
        hash.AddValue(OnDemandThroughput);
        hash.AddValue(ItemCount);
        hash.AddValue(BillingMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
