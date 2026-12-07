using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record CreateClusterRequest
{
    /// <summary>
    /// The cluster identifier. This parameter is stored as a lowercase string. Constraints: A name must contain from 1 to 20 alphanumeric characters or hyphens. The first character must be a letter. A name cannot end with a hyphen or contain two consecutive hyphens.
    /// </summary>
    [JsonPropertyName("ClusterName")]
    public required string ClusterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The compute and memory capacity of the nodes in the cluster.
    /// </summary>
    [JsonPropertyName("NodeType")]
    public required string NodeType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The number of nodes in the DAX cluster. A replication factor of 1 will create a single-node cluster, without any read replicas. For additional fault tolerance, you can create a multiple node cluster with one or more read replicas. To do this, set ReplicationFactor to a number between 3 (one primary and two read replicas) and 10 (one primary and nine read replicas). If the AvailabilityZones parameter is provided, its length must equal the ReplicationFactor. Amazon Web Services recommends that you have at least two read replicas per cluster.
    /// </summary>
    [JsonPropertyName("ReplicationFactor")]
    public required int ReplicationFactor { get; init; }

    /// <summary>
    /// The Availability Zones (AZs) in which the cluster nodes will reside after the cluster has been created or updated. If provided, the length of this list must equal the ReplicationFactor parameter. If you omit this parameter, DAX will spread the nodes across Availability Zones for the highest availability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// The name of the subnet group to be used for the replication group. DAX clusters can only run in an Amazon VPC environment. All of the subnets that you specify in a subnet group must exist in the same VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetGroupName")]
    public string? SubnetGroupName { get; init; }

    /// <summary>
    /// A list of security group IDs to be assigned to each node in the DAX cluster. (Each of the security group ID is system-generated.) If this parameter is not specified, DAX assigns the default VPC security group to each node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// Specifies the weekly time range during which maintenance on the DAX cluster is performed. It is specified as a range in the format ddd:hh24:mi-ddd:hh24:mi (24H Clock UTC). The minimum maintenance window is a 60 minute period. Valid values for ddd are: sun mon tue wed thu fri sat Example: sun:05:00-sun:09:00 If you don't specify a preferred maintenance window when you create or modify a cache cluster, DAX assigns a 60-minute maintenance window on a randomly selected day of the week.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon SNS topic to which notifications will be sent. The Amazon SNS topic owner must be same as the DAX cluster owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationTopicArn")]
    public string? NotificationTopicArn { get; init; }

    /// <summary>
    /// A valid Amazon Resource Name (ARN) that identifies an IAM role. At runtime, DAX will assume this role and use the role's permissions to access DynamoDB on your behalf.
    /// </summary>
    [JsonPropertyName("IamRoleArn")]
    public required string IamRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The parameter group to be associated with the DAX cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterGroupName")]
    public string? ParameterGroupName { get; init; }

    /// <summary>
    /// A set of tags to associate with the DAX cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<DaxTag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SSESpecification")]
    public DaxSseSpecification? SseSpecification { get; init; }

    /// <summary>
    /// The type of encryption the cluster's endpoint should support. Values are: NONE for no encryption TLS for Transport Layer Security
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterEndpointEncryptionType")]
    public ClusterEndpointEncryptionTypeCreateClusterRequest? ClusterEndpointEncryptionType { get; init; }

    /// <summary>
    /// Specifies the IP protocol(s) the cluster uses for network communications. Values are: ipv4 - The cluster is accessible only through IPv4 addresses ipv6 - The cluster is accessible only through IPv6 addresses dual_stack - The cluster is accessible through both IPv4 and IPv6 addresses. If no explicit NetworkType is provided, the network type is derived based on the subnet group's configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkTypeCreateClusterRequest? NetworkType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateClusterRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterName.ValueEquals(other.ClusterName)
            && NodeType.ValueEquals(other.NodeType)
            && Description.ValueEquals(other.Description)
            && ReplicationFactor.ValueEquals(other.ReplicationFactor)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && SubnetGroupName.ValueEquals(other.SubnetGroupName)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && NotificationTopicArn.ValueEquals(other.NotificationTopicArn)
            && IamRoleArn.ValueEquals(other.IamRoleArn)
            && ParameterGroupName.ValueEquals(other.ParameterGroupName)
            && Tags.ValueEquals(other.Tags)
            && SseSpecification.ValueEquals(other.SseSpecification)
            && ClusterEndpointEncryptionType.ValueEquals(other.ClusterEndpointEncryptionType)
            && NetworkType.ValueEquals(other.NetworkType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterName);
        hash.AddValue(NodeType);
        hash.AddValue(Description);
        hash.AddValue(ReplicationFactor);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(SubnetGroupName);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(NotificationTopicArn);
        hash.AddValue(IamRoleArn);
        hash.AddValue(ParameterGroupName);
        hash.AddValue(Tags);
        hash.AddValue(SseSpecification);
        hash.AddValue(ClusterEndpointEncryptionType);
        hash.AddValue(NetworkType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
