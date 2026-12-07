using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record SubnetGroup
{
    /// <summary>
    /// The name of the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetGroupName")]
    public string? SubnetGroupName { get; init; }

    /// <summary>
    /// The description of the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Virtual Private Cloud identifier (VPC ID) of the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// A list of subnets associated with the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subnets")]
    public IReadOnlyList<Subnet>? Subnets { get; init; }

    /// <summary>
    /// The network types supported by this subnet. Returns an array of strings that can include ipv4, ipv6, or both, indicating whether the subnet group supports IPv4 only, IPv6 only, or dual-stack deployments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedNetworkTypes")]
    public IReadOnlyList<SupportedNetworkType>? SupportedNetworkTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubnetGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetGroupName.ValueEquals(other.SubnetGroupName)
            && Description.ValueEquals(other.Description)
            && VpcId.ValueEquals(other.VpcId)
            && Subnets.ValueEquals(other.Subnets)
            && SupportedNetworkTypes.ValueEquals(other.SupportedNetworkTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetGroupName);
        hash.AddValue(Description);
        hash.AddValue(VpcId);
        hash.AddValue(Subnets);
        hash.AddValue(SupportedNetworkTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
