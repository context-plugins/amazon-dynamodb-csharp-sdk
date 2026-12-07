using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonDynamoDbExportsImportsApi>))]
public sealed class XAmzTargetAmazonDynamoDbExportsImportsApi : OpenStringEnum<XAmzTargetAmazonDynamoDbExportsImportsApi>
{
    private XAmzTargetAmazonDynamoDbExportsImportsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonDynamoDbExportsImportsApi DynamoDb20120810ExportTableToPointInTime = new(
        "DynamoDB_20120810.ExportTableToPointInTime");

    public TResult Match<TResult>(Func<TResult> onDynamoDb20120810ExportTableToPointInTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DynamoDb20120810ExportTableToPointInTime => onDynamoDb20120810ExportTableToPointInTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onDynamoDb20120810ExportTableToPointInTime, Action<string> otherwise)
    {
        if (this == DynamoDb20120810ExportTableToPointInTime) onDynamoDb20120810ExportTableToPointInTime();
        else otherwise(Value);
    }
}
