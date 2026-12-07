using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record Cluster
{
    /// <summary>
    /// The name of the DAX cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterName")]
    public string? ClusterName { get; init; }

    /// <summary>
    /// The description of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The total number of nodes in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalNodes")]
    public int? TotalNodes { get; init; }

    /// <summary>
    /// The number of nodes in the cluster that are active (i.e., capable of serving requests).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActiveNodes")]
    public int? ActiveNodes { get; init; }

    /// <summary>
    /// The node type for the nodes in the cluster. (All nodes in a DAX cluster are of the same type.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeType")]
    public string? NodeType { get; init; }

    /// <summary>
    /// The current status of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterDiscoveryEndpoint")]
    public DaxEndpoint? ClusterDiscoveryEndpoint { get; init; }

    /// <summary>
    /// A list of nodes to be removed from the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeIdsToRemove")]
    public IReadOnlyList<string>? NodeIdsToRemove { get; init; }

    /// <summary>
    /// A list of nodes that are currently in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Nodes")]
    public IReadOnlyList<Node>? Nodes { get; init; }

    /// <summary>
    /// A range of time when maintenance of DAX cluster software will be performed. For example: sun:01:00-sun:09:00. Cluster maintenance normally takes less than 30 minutes, and is performed automatically within the maintenance window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationConfiguration")]
    public NotificationConfiguration? NotificationConfiguration { get; init; }

    /// <summary>
    /// The subnet group where the DAX cluster is running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetGroup")]
    public string? SubnetGroup { get; init; }

    /// <summary>
    /// A list of security groups, and the status of each, for the nodes in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<SecurityGroupMembership>? SecurityGroups { get; init; }

    /// <summary>
    /// A valid Amazon Resource Name (ARN) that identifies an IAM role. At runtime, DAX will assume this role and use the role's permissions to access DynamoDB on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamRoleArn")]
    public string? IamRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterGroup")]
    public ParameterGroupStatus? ParameterGroup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SSEDescription")]
    public DaxSseDescription? SseDescription { get; init; }

    /// <summary>
    /// The type of encryption supported by the cluster's endpoint. Values are: NONE for no encryption TLS for Transport Layer Security
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterEndpointEncryptionType")]
    public ClusterEndpointEncryptionType? ClusterEndpointEncryptionType { get; init; }

    /// <summary>
    /// The IP address type of the cluster. Values are: ipv4 - IPv4 addresses only ipv6 - IPv6 addresses only dual_stack - Both IPv4 and IPv6 addresses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkType? NetworkType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Cluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterName.ValueEquals(other.ClusterName)
            && Description.ValueEquals(other.Description)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && TotalNodes.ValueEquals(other.TotalNodes)
            && ActiveNodes.ValueEquals(other.ActiveNodes)
            && NodeType.ValueEquals(other.NodeType)
            && Status.ValueEquals(other.Status)
            && ClusterDiscoveryEndpoint.ValueEquals(other.ClusterDiscoveryEndpoint)
            && NodeIdsToRemove.ValueEquals(other.NodeIdsToRemove)
            && Nodes.ValueEquals(other.Nodes)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && NotificationConfiguration.ValueEquals(other.NotificationConfiguration)
            && SubnetGroup.ValueEquals(other.SubnetGroup)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && IamRoleArn.ValueEquals(other.IamRoleArn)
            && ParameterGroup.ValueEquals(other.ParameterGroup)
            && SseDescription.ValueEquals(other.SseDescription)
            && ClusterEndpointEncryptionType.ValueEquals(other.ClusterEndpointEncryptionType)
            && NetworkType.ValueEquals(other.NetworkType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterName);
        hash.AddValue(Description);
        hash.AddValue(ClusterArn);
        hash.AddValue(TotalNodes);
        hash.AddValue(ActiveNodes);
        hash.AddValue(NodeType);
        hash.AddValue(Status);
        hash.AddValue(ClusterDiscoveryEndpoint);
        hash.AddValue(NodeIdsToRemove);
        hash.AddValue(Nodes);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(NotificationConfiguration);
        hash.AddValue(SubnetGroup);
        hash.AddValue(SecurityGroups);
        hash.AddValue(IamRoleArn);
        hash.AddValue(ParameterGroup);
        hash.AddValue(SseDescription);
        hash.AddValue(ClusterEndpointEncryptionType);
        hash.AddValue(NetworkType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
