using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record ListGlobalTablesOutput
{
    /// <summary>
    /// List of global table names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTables")]
    public IReadOnlyList<GlobalTable>? GlobalTables { get; init; }

    /// <summary>
    /// Last evaluated global table name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastEvaluatedGlobalTableName")]
    public string? LastEvaluatedGlobalTableName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListGlobalTablesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GlobalTables.ValueEquals(other.GlobalTables)
            && LastEvaluatedGlobalTableName.ValueEquals(other.LastEvaluatedGlobalTableName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GlobalTables);
        hash.AddValue(LastEvaluatedGlobalTableName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
