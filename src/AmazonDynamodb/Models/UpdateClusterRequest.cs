using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record UpdateClusterRequest
{
    /// <summary>
    /// The name of the DAX cluster to be modified.
    /// </summary>
    [JsonPropertyName("ClusterName")]
    public required string ClusterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the changes being made to the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A range of time when maintenance of DAX cluster software will be performed. For example: sun:01:00-sun:09:00. Cluster maintenance normally takes less than 30 minutes, and is performed automatically within the maintenance window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the topic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationTopicArn")]
    public string? NotificationTopicArn { get; init; }

    /// <summary>
    /// The current state of the topic. A value of “active” means that notifications will be sent to the topic. A value of “inactive” means that notifications will not be sent to the topic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationTopicStatus")]
    public string? NotificationTopicStatus { get; init; }

    /// <summary>
    /// The name of a parameter group for this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterGroupName")]
    public string? ParameterGroupName { get; init; }

    /// <summary>
    /// A list of user-specified security group IDs to be assigned to each node in the DAX cluster. If this parameter is not specified, DAX assigns the default VPC security group to each node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateClusterRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterName.ValueEquals(other.ClusterName)
            && Description.ValueEquals(other.Description)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && NotificationTopicArn.ValueEquals(other.NotificationTopicArn)
            && NotificationTopicStatus.ValueEquals(other.NotificationTopicStatus)
            && ParameterGroupName.ValueEquals(other.ParameterGroupName)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterName);
        hash.AddValue(Description);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(NotificationTopicArn);
        hash.AddValue(NotificationTopicStatus);
        hash.AddValue(ParameterGroupName);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
