using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The set of attributes that are projected into the index: KEYS_ONLY - Only the index and primary keys are projected into the index. INCLUDE - In addition to the attributes described in KEYS_ONLY, the secondary index will include other non-key attributes that you specify. ALL - All of the table attributes are projected into the index. When using the DynamoDB console, ALL is selected by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProjectionType>))]
public sealed class ProjectionType : OpenStringEnum<ProjectionType>
{
    private ProjectionType(string value) : base(value)
    {
    }

    public static readonly ProjectionType All = new("ALL");

    public static readonly ProjectionType KeysOnly = new("KEYS_ONLY");

    public static readonly ProjectionType Include = new("INCLUDE");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onKeysOnly,
        Func<TResult> onInclude,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == KeysOnly => onKeysOnly(),
            _ when this == Include => onInclude(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onKeysOnly, Action onInclude, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == KeysOnly) onKeysOnly();
        else if (this == Include) onInclude();
        else otherwise(Value);
    }
}
