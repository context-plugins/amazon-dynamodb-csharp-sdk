using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSearchVectors>))]
public sealed class XAmzTargetSearchVectors : OpenStringEnum<XAmzTargetSearchVectors>
{
    private XAmzTargetSearchVectors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSearchVectors DynamoDb20120810SearchVectors = new(
        "DynamoDB_20120810.SearchVectors");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810SearchVectors, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810SearchVectors => onDynamoDb20120810SearchVectors(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810SearchVectors, Action<string> otherwise)
    {
        if (this == DynamoDb20120810SearchVectors) onDynamoDb20120810SearchVectors();
        else otherwise(Value);
    }
}
