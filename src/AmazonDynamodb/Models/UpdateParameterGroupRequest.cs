using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record UpdateParameterGroupRequest
{
    /// <summary>
    /// The name of the parameter group.
    /// </summary>
    [JsonPropertyName("ParameterGroupName")]
    public required string ParameterGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of name-value pairs for the parameters in the group. Each element in the array represents a single parameter. record-ttl-millis and query-ttl-millis are the only supported parameter names. For more details, see Configuring TTL Settings.
    /// </summary>
    [JsonPropertyName("ParameterNameValues")]
    public required IReadOnlyList<ParameterNameValue> ParameterNameValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateParameterGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParameterGroupName.ValueEquals(other.ParameterGroupName)
            && ParameterNameValues.ValueEquals(other.ParameterNameValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParameterGroupName);
        hash.AddValue(ParameterNameValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
