using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record CreateSubnetGroupRequest
{
    /// <summary>
    /// A name for the subnet group. This value is stored as a lowercase string.
    /// </summary>
    [JsonPropertyName("SubnetGroupName")]
    public required string SubnetGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the subnet group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of VPC subnet IDs for the subnet group.
    /// </summary>
    [JsonPropertyName("SubnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateSubnetGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetGroupName.ValueEquals(other.SubnetGroupName)
            && Description.ValueEquals(other.Description)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetGroupName);
        hash.AddValue(Description);
        hash.AddValue(SubnetIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
