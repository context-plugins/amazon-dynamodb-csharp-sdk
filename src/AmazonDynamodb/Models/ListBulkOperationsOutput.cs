using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record ListBulkOperationsOutput
{
    /// <summary>
    /// A list of bulk operation summaries for the current Amazon Web Services account and Amazon Web Services Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BulkOperationsSummaryList")]
    public IReadOnlyList<BulkOperationSummary>? BulkOperationsSummaryList { get; init; }

    /// <summary>
    /// If this value is returned, there are additional results to be displayed. To retrieve them, call ListBulkOperations again, with NextToken set to this value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListBulkOperationsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BulkOperationsSummaryList.ValueEquals(other.BulkOperationsSummaryList)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BulkOperationsSummaryList);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
