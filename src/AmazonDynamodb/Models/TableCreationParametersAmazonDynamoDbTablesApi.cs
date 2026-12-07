using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record TableCreationParametersAmazonDynamoDbTablesApi
{
    /// <summary>
    /// The name of the table created as part of the import operation.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The attributes of the table created as part of the import operation.
    /// </summary>
    [JsonPropertyName("AttributeDefinitions")]
    public required IReadOnlyList<AttributeDefinition> AttributeDefinitions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The primary key and option sort key of the table created as part of the import operation.
    /// </summary>
    [JsonPropertyName("KeySchema")]
    public required IReadOnlyList<KeySchemaElement> KeySchema
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The billing mode for provisioning the table created as part of the import operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingMode")]
    public BillingModeTableCreationParameters? BillingMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedThroughput")]
    public ProvisionedThroughput? ProvisionedThroughput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandThroughput")]
    public OnDemandThroughput? OnDemandThroughput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SSESpecification")]
    public SseSpecification? SseSpecification { get; init; }

    /// <summary>
    /// The Global Secondary Indexes (GSI) of the table to be created as part of the import operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSecondaryIndexes")]
    public IReadOnlyList<GlobalSecondaryIndex>? GlobalSecondaryIndexes { get; init; }

    /// <summary>
    /// The vector indexes of the table to be created as part of the import operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VectorIndexes")]
    public IReadOnlyList<VectorIndex>? VectorIndexes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TableCreationParametersAmazonDynamoDbTablesApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TableName.ValueEquals(other.TableName)
            && AttributeDefinitions.ValueEquals(other.AttributeDefinitions)
            && KeySchema.ValueEquals(other.KeySchema)
            && BillingMode.ValueEquals(other.BillingMode)
            && ProvisionedThroughput.ValueEquals(other.ProvisionedThroughput)
            && OnDemandThroughput.ValueEquals(other.OnDemandThroughput)
            && SseSpecification.ValueEquals(other.SseSpecification)
            && GlobalSecondaryIndexes.ValueEquals(other.GlobalSecondaryIndexes)
            && VectorIndexes.ValueEquals(other.VectorIndexes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TableName);
        hash.AddValue(AttributeDefinitions);
        hash.AddValue(KeySchema);
        hash.AddValue(BillingMode);
        hash.AddValue(ProvisionedThroughput);
        hash.AddValue(OnDemandThroughput);
        hash.AddValue(SseSpecification);
        hash.AddValue(GlobalSecondaryIndexes);
        hash.AddValue(VectorIndexes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
