using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Determines whether the parameter can be applied to any nodes, or only nodes of a particular type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParameterType>))]
public sealed class ParameterType : OpenStringEnum<ParameterType>
{
    private ParameterType(string value) : base(value)
    {
    }

    public static readonly ParameterType Default = new("DEFAULT");

    public static readonly ParameterType NodeTypeSpecific = new("NODE_TYPE_SPECIFIC");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onNodeTypeSpecific,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == NodeTypeSpecific => onNodeTypeSpecific(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onNodeTypeSpecific, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == NodeTypeSpecific) onNodeTypeSpecific();
        else otherwise(Value);
    }
}
