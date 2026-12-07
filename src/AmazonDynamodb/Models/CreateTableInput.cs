using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record CreateTableInput
{
    /// <summary>
    /// An array of attributes that describe the key schema for the table and indexes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeDefinitions")]
    public IReadOnlyList<AttributeDefinition>? AttributeDefinitions { get; init; }

    /// <summary>
    /// The name of the table to create. You can also provide the Amazon Resource Name (ARN) of the table in this parameter.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the attributes that make up the primary key for a table or an index. The attributes in KeySchema must also be defined in the AttributeDefinitions array. For more information, see Data Model in the Amazon DynamoDB Developer Guide. Each KeySchemaElement in the array is composed of: AttributeName - The name of this key attribute. KeyType - The role that the key attribute will assume: HASH - partition key RANGE - sort key The partition key of an item is also known as its hash attribute. The term "hash attribute" derives from the DynamoDB usage of an internal hash function to evenly distr
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeySchema")]
    public IReadOnlyList<KeySchemaElement>? KeySchema { get; init; }

    /// <summary>
    /// One or more local secondary indexes (the maximum is 5) to be created on the table. Each index is scoped to a given partition key value. There is a 10 GB size limit per partition key value; otherwise, the size of a local secondary index is unconstrained. Each local secondary index in the array includes the following: IndexName - The name of the local secondary index. Must be unique only for this table. KeySchema - Specifies the key schema for the local secondary index. The key schema must begin with the same partition key as the table. Projection - Specifies attributes that are copied (projecte
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalSecondaryIndexes")]
    public IReadOnlyList<LocalSecondaryIndex>? LocalSecondaryIndexes { get; init; }

    /// <summary>
    /// One or more global secondary indexes (the maximum is 20) to be created on the table. Each global secondary index in the array includes the following: IndexName - The name of the global secondary index. Must be unique only for this table. KeySchema - Specifies the key schema for the global secondary index. Each global secondary index supports up to 4 partition keys and up to 4 sort keys. Projection - Specifies attributes that are copied (projected) from the table into the index. These are in addition to the primary key attributes and index key attributes, which are automatically projected. Each
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSecondaryIndexes")]
    public IReadOnlyList<GlobalSecondaryIndex>? GlobalSecondaryIndexes { get; init; }

    /// <summary>
    /// Controls how you are charged for read and write throughput and how you manage capacity. This setting can be changed later. PAY_PER_REQUEST - We recommend using PAY_PER_REQUEST for most DynamoDB workloads. PAY_PER_REQUEST sets the billing mode to On-demand capacity mode. PROVISIONED - We recommend using PROVISIONED for steady workloads with predictable growth where capacity requirements can be reliably forecasted. PROVISIONED sets the billing mode to Provisioned capacity mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BillingMode")]
    public BillingModeCreateTableInput? BillingMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedThroughput")]
    public ProvisionedThroughput? ProvisionedThroughput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamSpecification")]
    public StreamSpecification? StreamSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SSESpecification")]
    public SseSpecification? SseSpecification { get; init; }

    /// <summary>
    /// A list of key-value pairs to label the table. For more information, see Tagging for DynamoDB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The table class of the new table. Valid values are STANDARD and STANDARD_INFREQUENT_ACCESS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableClass")]
    public TableClassAmazonDynamoDbTablesApi? TableClass { get; init; }

    /// <summary>
    /// Indicates whether deletion protection is to be enabled (true) or disabled (false) on the table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtectionEnabled")]
    public bool? DeletionProtectionEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WarmThroughput")]
    public WarmThroughput? WarmThroughput { get; init; }

    /// <summary>
    /// An Amazon Web Services resource-based policy document in JSON format that will be attached to the table. When you attach a resource-based policy while creating a table, the policy application is strongly consistent. The maximum size supported for a resource-based policy document is 20 KB. DynamoDB counts whitespaces when calculating the size of a policy against this limit. For a full list of all considerations that apply for resource-based policies, see Resource-based policy considerations. You need to specify the CreateTable and PutResourcePolicy IAM actions for authorizing a user to create a
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourcePolicy")]
    public string? ResourcePolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandThroughput")]
    public OnDemandThroughput? OnDemandThroughput { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the source table used for the creation of a multi-account global table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableSourceArn")]
    public string? GlobalTableSourceArn { get; init; }

    /// <summary>
    /// Controls the settings synchronization mode for the global table. For multi-account global tables, this parameter is required and the only supported value is ENABLED. For same-account global tables, this parameter is set to ENABLED_WITH_OVERRIDES.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTableSettingsReplicationMode")]
    public GlobalTableSettingsReplicationModeAmazonDynamoDbTablesApi? GlobalTableSettingsReplicationMode { get; init; }

    /// <summary>
    /// One or more vector indexes to be created on the table. Each vector index enables similarity search on a vector attribute. Each element in the list consists of: IndexName - The name of the vector index. Must be unique within the table. VectorAttribute - The attribute that contains vector embeddings. If multiple vector indexes reference the same attribute, they must all use the same number of dimensions. Dimensions - The number of dimensions in each vector. DistanceFunction - The distance function used to calculate similarity. Valid values: COSINE, EUCLIDEAN, DOT_PRODUCT. Projection - Specifies
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VectorIndexes")]
    public IReadOnlyList<VectorIndex>? VectorIndexes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateTableInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttributeDefinitions.ValueEquals(other.AttributeDefinitions)
            && TableName.ValueEquals(other.TableName)
            && KeySchema.ValueEquals(other.KeySchema)
            && LocalSecondaryIndexes.ValueEquals(other.LocalSecondaryIndexes)
            && GlobalSecondaryIndexes.ValueEquals(other.GlobalSecondaryIndexes)
            && BillingMode.ValueEquals(other.BillingMode)
            && ProvisionedThroughput.ValueEquals(other.ProvisionedThroughput)
            && StreamSpecification.ValueEquals(other.StreamSpecification)
            && SseSpecification.ValueEquals(other.SseSpecification)
            && Tags.ValueEquals(other.Tags)
            && TableClass.ValueEquals(other.TableClass)
            && DeletionProtectionEnabled.ValueEquals(other.DeletionProtectionEnabled)
            && WarmThroughput.ValueEquals(other.WarmThroughput)
            && ResourcePolicy.ValueEquals(other.ResourcePolicy)
            && OnDemandThroughput.ValueEquals(other.OnDemandThroughput)
            && GlobalTableSourceArn.ValueEquals(other.GlobalTableSourceArn)
            && GlobalTableSettingsReplicationMode.ValueEquals(other.GlobalTableSettingsReplicationMode)
            && VectorIndexes.ValueEquals(other.VectorIndexes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttributeDefinitions);
        hash.AddValue(TableName);
        hash.AddValue(KeySchema);
        hash.AddValue(LocalSecondaryIndexes);
        hash.AddValue(GlobalSecondaryIndexes);
        hash.AddValue(BillingMode);
        hash.AddValue(ProvisionedThroughput);
        hash.AddValue(StreamSpecification);
        hash.AddValue(SseSpecification);
        hash.AddValue(Tags);
        hash.AddValue(TableClass);
        hash.AddValue(DeletionProtectionEnabled);
        hash.AddValue(WarmThroughput);
        hash.AddValue(ResourcePolicy);
        hash.AddValue(OnDemandThroughput);
        hash.AddValue(GlobalTableSourceArn);
        hash.AddValue(GlobalTableSettingsReplicationMode);
        hash.AddValue(VectorIndexes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
