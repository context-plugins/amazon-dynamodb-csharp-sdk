using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record Parameter
{
    /// <summary>
    /// The name of the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterName")]
    public string? ParameterName { get; init; }

    /// <summary>
    /// Determines whether the parameter can be applied to any nodes, or only nodes of a particular type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterType")]
    public ParameterType? ParameterType { get; init; }

    /// <summary>
    /// The value for the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterValue")]
    public string? ParameterValue { get; init; }

    /// <summary>
    /// A list of node types, and specific parameter values for each node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeTypeSpecificValues")]
    public IReadOnlyList<NodeTypeSpecificValue>? NodeTypeSpecificValues { get; init; }

    /// <summary>
    /// A description of the parameter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// How the parameter is defined. For example, system denotes a system-defined parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public string? Source { get; init; }

    /// <summary>
    /// The data type of the parameter. For example, integer:
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataType")]
    public string? DataType { get; init; }

    /// <summary>
    /// A range of values within which the parameter can be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedValues")]
    public string? AllowedValues { get; init; }

    /// <summary>
    /// Whether the customer is allowed to modify the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsModifiable")]
    public IsModifiable? IsModifiable { get; init; }

    /// <summary>
    /// The conditions under which changes to this parameter can be applied. For example, requires-reboot indicates that a new value for this parameter will only take effect if a node is rebooted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeType")]
    public ChangeType? ChangeType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Parameter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParameterName.ValueEquals(other.ParameterName)
            && ParameterType.ValueEquals(other.ParameterType)
            && ParameterValue.ValueEquals(other.ParameterValue)
            && NodeTypeSpecificValues.ValueEquals(other.NodeTypeSpecificValues)
            && Description.ValueEquals(other.Description)
            && Source.ValueEquals(other.Source)
            && DataType.ValueEquals(other.DataType)
            && AllowedValues.ValueEquals(other.AllowedValues)
            && IsModifiable.ValueEquals(other.IsModifiable)
            && ChangeType.ValueEquals(other.ChangeType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParameterName);
        hash.AddValue(ParameterType);
        hash.AddValue(ParameterValue);
        hash.AddValue(NodeTypeSpecificValues);
        hash.AddValue(Description);
        hash.AddValue(Source);
        hash.AddValue(DataType);
        hash.AddValue(AllowedValues);
        hash.AddValue(IsModifiable);
        hash.AddValue(ChangeType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
