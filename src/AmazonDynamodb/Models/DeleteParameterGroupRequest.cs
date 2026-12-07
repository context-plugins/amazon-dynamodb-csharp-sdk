using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DeleteParameterGroupRequest
{
    /// <summary>
    /// The name of the parameter group to delete.
    /// </summary>
    [JsonPropertyName("ParameterGroupName")]
    public required string ParameterGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
