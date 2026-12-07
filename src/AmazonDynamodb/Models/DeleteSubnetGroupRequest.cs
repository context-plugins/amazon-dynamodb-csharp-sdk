using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DeleteSubnetGroupRequest
{
    /// <summary>
    /// The name of the subnet group to delete.
    /// </summary>
    [JsonPropertyName("SubnetGroupName")]
    public required string SubnetGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
