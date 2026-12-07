using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The event source to retrieve events for. If no value is specified, all events are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceType>))]
public sealed class SourceType : OpenStringEnum<SourceType>
{
    private SourceType(string value) : base(value)
    {
    }

    public static readonly SourceType Cluster = new("CLUSTER");

    public static readonly SourceType ParameterGroup = new("PARAMETER_GROUP");

    public static readonly SourceType SubnetGroup = new("SUBNET_GROUP");

    public TResult Match<TResult>(Func<TResult> onCluster,
        Func<TResult> onParameterGroup,
        Func<TResult> onSubnetGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cluster => onCluster(),
            _ when this == ParameterGroup => onParameterGroup(),
            _ when this == SubnetGroup => onSubnetGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onCluster, Action onParameterGroup, Action onSubnetGroup, Action<string> otherwise)
    {
        if (this == Cluster) onCluster();
        else if (this == ParameterGroup) onParameterGroup();
        else if (this == SubnetGroup) onSubnetGroup();
        else otherwise(Value);
    }
}
