using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTableReplicaAutoScaling>))]
public sealed class XAmzTargetUpdateTableReplicaAutoScaling : OpenStringEnum<XAmzTargetUpdateTableReplicaAutoScaling>
{
    private XAmzTargetUpdateTableReplicaAutoScaling(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTableReplicaAutoScaling DynamoDb20120810UpdateTableReplicaAutoScaling = new(
        "DynamoDB_20120810.UpdateTableReplicaAutoScaling");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810UpdateTableReplicaAutoScaling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                DynamoDb20120810UpdateTableReplicaAutoScaling => onDynamoDb20120810UpdateTableReplicaAutoScaling(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810UpdateTableReplicaAutoScaling, Action<string> otherwise)
    {
        if (this == DynamoDb20120810UpdateTableReplicaAutoScaling) onDynamoDb20120810UpdateTableReplicaAutoScaling();
        else otherwise(Value);
    }
}
