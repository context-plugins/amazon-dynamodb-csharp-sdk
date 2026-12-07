using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTableReplicaAutoScaling>))]
public sealed class XAmzTargetDescribeTableReplicaAutoScaling : OpenStringEnum<XAmzTargetDescribeTableReplicaAutoScaling>
{
    private XAmzTargetDescribeTableReplicaAutoScaling(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTableReplicaAutoScaling DynamoDb20120810DescribeTableReplicaAutoScaling = new(
        "DynamoDB_20120810.DescribeTableReplicaAutoScaling");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810DescribeTableReplicaAutoScaling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DynamoDb20120810DescribeTableReplicaAutoScaling => onDynamoDb20120810DescribeTableReplicaAutoScaling(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810DescribeTableReplicaAutoScaling, Action<string> otherwise)
    {
        if (this ==
            DynamoDb20120810DescribeTableReplicaAutoScaling) onDynamoDb20120810DescribeTableReplicaAutoScaling();
        else otherwise(Value);
    }
}
