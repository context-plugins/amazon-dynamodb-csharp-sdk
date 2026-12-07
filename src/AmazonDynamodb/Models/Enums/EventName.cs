using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The type of data modification that was performed on the DynamoDB table: INSERT - a new item was added to the table. MODIFY - one or more of an existing item's attributes were modified. REMOVE - the item was deleted from the table
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventName>))]
public sealed class EventName : OpenStringEnum<EventName>
{
    private EventName(string value) : base(value)
    {
    }

    public static readonly EventName Insert = new("INSERT");

    public static readonly EventName Modify = new("MODIFY");

    public static readonly EventName Remove = new("REMOVE");

    public TResult Match<TResult>(Func<TResult> onInsert,
        Func<TResult> onModify,
        Func<TResult> onRemove,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Insert => onInsert(),
            _ when this == Modify => onModify(),
            _ when this == Remove => onRemove(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsert, Action onModify, Action onRemove, Action<string> otherwise)
    {
        if (this == Insert) onInsert();
        else if (this == Modify) onModify();
        else if (this == Remove) onRemove();
        else otherwise(Value);
    }
}
