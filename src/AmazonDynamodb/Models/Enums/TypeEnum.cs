using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Contains the type of filter to be applied on the DescribeStream API. Currently, the only value this parameter accepts is CHILD_SHARDS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum ChildShards = new("CHILD_SHARDS");

    public TResult Match<TResult>(Func<TResult> onChildShards, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ChildShards => onChildShards(),
            _ => otherwise(Value)
        };

    public void Match(Action onChildShards, Action<string> otherwise)
    {
        if (this == ChildShards) onChildShards();
        else otherwise(Value);
    }
}
