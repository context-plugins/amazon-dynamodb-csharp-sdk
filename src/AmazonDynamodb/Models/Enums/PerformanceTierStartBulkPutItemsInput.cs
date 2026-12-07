using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The performance tier for the bulk operation. Valid values are STANDARD and ACCELERATED. If you don't specify a value, the operation uses STANDARD.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PerformanceTierStartBulkPutItemsInput>))]
public sealed class PerformanceTierStartBulkPutItemsInput : OpenStringEnum<PerformanceTierStartBulkPutItemsInput>
{
    private PerformanceTierStartBulkPutItemsInput(string value) : base(value)
    {
    }

    public static readonly PerformanceTierStartBulkPutItemsInput Standard = new("STANDARD");

    public static readonly PerformanceTierStartBulkPutItemsInput Accelerated = new("ACCELERATED");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onAccelerated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Accelerated => onAccelerated(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onAccelerated, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Accelerated) onAccelerated();
        else otherwise(Value);
    }
}
