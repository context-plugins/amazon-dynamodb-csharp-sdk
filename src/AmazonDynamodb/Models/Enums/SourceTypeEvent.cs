using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Specifies the origin of this event - a cluster, a parameter group, a node ID, etc.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTypeEvent>))]
public sealed class SourceTypeEvent : OpenStringEnum<SourceTypeEvent>
{
    private SourceTypeEvent(string value) : base(value)
    {
    }

    public static readonly SourceTypeEvent Cluster = new("CLUSTER");

    public static readonly SourceTypeEvent ParameterGroup = new("PARAMETER_GROUP");

    public static readonly SourceTypeEvent SubnetGroup = new("SUBNET_GROUP");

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
