using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Use ReturnValues if you want to get the item attributes as they appear before or after they are successfully updated. For UpdateItem, the valid values are: NONE - If ReturnValues is not specified, or if its value is NONE, then nothing is returned. (This setting is the default for ReturnValues.) ALL_OLD - Returns all of the attributes of the item, as they appeared before the UpdateItem operation. UPDATED_OLD - Returns only the updated attributes, as they appeared before the UpdateItem operation. ALL_NEW - Returns all of the attributes of the item, as they appear after the UpdateItem operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReturnValuesUpdateItemInput>))]
public sealed class ReturnValuesUpdateItemInput : OpenStringEnum<ReturnValuesUpdateItemInput>
{
    private ReturnValuesUpdateItemInput(string value) : base(value)
    {
    }

    public static readonly ReturnValuesUpdateItemInput None = new("NONE");

    public static readonly ReturnValuesUpdateItemInput AllOld = new("ALL_OLD");

    public static readonly ReturnValuesUpdateItemInput UpdatedOld = new("UPDATED_OLD");

    public static readonly ReturnValuesUpdateItemInput AllNew = new("ALL_NEW");

    public static readonly ReturnValuesUpdateItemInput UpdatedNew = new("UPDATED_NEW");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onAllOld,
        Func<TResult> onUpdatedOld,
        Func<TResult> onAllNew,
        Func<TResult> onUpdatedNew,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == AllOld => onAllOld(),
            _ when this == UpdatedOld => onUpdatedOld(),
            _ when this == AllNew => onAllNew(),
            _ when this == UpdatedNew => onUpdatedNew(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onAllOld,
        Action onUpdatedOld,
        Action onAllNew,
        Action onUpdatedNew,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == AllOld) onAllOld();
        else if (this == UpdatedOld) onUpdatedOld();
        else if (this == AllNew) onAllNew();
        else if (this == UpdatedNew) onUpdatedNew();
        else otherwise(Value);
    }
}
