using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The attributes to be returned in the result. You can retrieve all item attributes, specific item attributes, the count of matching items, or in the case of an index, some or all of the attributes projected into the index. ALL_ATTRIBUTES - Returns all of the item attributes from the specified table or index. If you query a local secondary index, then for each matching item in the index, DynamoDB fetches the entire item from the parent table. If the index is configured to project all item attributes, then all of the data can be obtained from the local secondary index, and no fetching is required
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Select>))]
public sealed class Select : OpenStringEnum<Select>
{
    private Select(string value) : base(value)
    {
    }

    public static readonly Select AllAttributes = new("ALL_ATTRIBUTES");

    public static readonly Select AllProjectedAttributes = new("ALL_PROJECTED_ATTRIBUTES");

    public static readonly Select SpecificAttributes = new("SPECIFIC_ATTRIBUTES");

    public static readonly Select Count = new("COUNT");

    public TResult Match<TResult>(Func<TResult> onAllAttributes,
        Func<TResult> onAllProjectedAttributes,
        Func<TResult> onSpecificAttributes,
        Func<TResult> onCount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllAttributes => onAllAttributes(),
            _ when this == AllProjectedAttributes => onAllProjectedAttributes(),
            _ when this == SpecificAttributes => onSpecificAttributes(),
            _ when this == Count => onCount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllAttributes,
        Action onAllProjectedAttributes,
        Action onSpecificAttributes,
        Action onCount,
        Action<string> otherwise)
    {
        if (this == AllAttributes) onAllAttributes();
        else if (this == AllProjectedAttributes) onAllProjectedAttributes();
        else if (this == SpecificAttributes) onSpecificAttributes();
        else if (this == Count) onCount();
        else otherwise(Value);
    }
}
