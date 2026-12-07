using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record DescribeContributorInsightsOutput
{
    /// <summary>
    /// The name of the table being described.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableName")]
    public string? TableName { get; init; }

    /// <summary>
    /// The name of the global secondary index being described.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexName")]
    public string? IndexName { get; init; }

    /// <summary>
    /// List of names of the associated contributor insights rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContributorInsightsRuleList")]
    public IReadOnlyList<string>? ContributorInsightsRuleList { get; init; }

    /// <summary>
    /// Current status of contributor insights.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContributorInsightsStatus")]
    public ContributorInsightsStatusDescribeContributorInsightsOutput? ContributorInsightsStatus { get; init; }

    /// <summary>
    /// Timestamp of the last time the status was changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateDateTime")]
    public DateTimeOffset? LastUpdateDateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureException")]
    public FailureException? FailureException { get; init; }

    /// <summary>
    /// The mode of CloudWatch Contributor Insights for DynamoDB that determines which events are emitted. Can be set to track all access and throttled events or throttled events only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContributorInsightsMode")]
    public ContributorInsightsModeDescribeContributorInsightsOutput? ContributorInsightsMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeContributorInsightsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TableName.ValueEquals(other.TableName)
            && IndexName.ValueEquals(other.IndexName)
            && ContributorInsightsRuleList.ValueEquals(other.ContributorInsightsRuleList)
            && ContributorInsightsStatus.ValueEquals(other.ContributorInsightsStatus)
            && LastUpdateDateTime.ValueEquals(other.LastUpdateDateTime)
            && FailureException.ValueEquals(other.FailureException)
            && ContributorInsightsMode.ValueEquals(other.ContributorInsightsMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TableName);
        hash.AddValue(IndexName);
        hash.AddValue(ContributorInsightsRuleList);
        hash.AddValue(ContributorInsightsStatus);
        hash.AddValue(LastUpdateDateTime);
        hash.AddValue(FailureException);
        hash.AddValue(ContributorInsightsMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
