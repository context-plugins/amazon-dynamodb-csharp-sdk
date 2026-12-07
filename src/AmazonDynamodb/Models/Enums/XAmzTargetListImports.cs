using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListImports>))]
public sealed class XAmzTargetListImports : OpenStringEnum<XAmzTargetListImports>
{
    private XAmzTargetListImports(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListImports DynamoDb20120810ListImports = new("DynamoDB_20120810.ListImports");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ListImports, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ListImports => onDynamoDb20120810ListImports(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ListImports, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ListImports) onDynamoDb20120810ListImports();
        else otherwise(Value);
    }
}
