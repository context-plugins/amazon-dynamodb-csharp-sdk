using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The table class of the new table. Valid values are STANDARD and STANDARD_INFREQUENT_ACCESS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TableClassAmazonDynamoDbTablesApi>))]
public sealed class TableClassAmazonDynamoDbTablesApi : OpenStringEnum<TableClassAmazonDynamoDbTablesApi>
{
    private TableClassAmazonDynamoDbTablesApi(string value) : base(value)
    {
    }

    public static readonly TableClassAmazonDynamoDbTablesApi Standard = new("STANDARD");

    public static readonly TableClassAmazonDynamoDbTablesApi StandardInfrequentAccess = new(
        "STANDARD_INFREQUENT_ACCESS");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onStandardInfrequentAccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == StandardInfrequentAccess => onStandardInfrequentAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onStandardInfrequentAccess, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == StandardInfrequentAccess) onStandardInfrequentAccess();
        else otherwise(Value);
    }
}
