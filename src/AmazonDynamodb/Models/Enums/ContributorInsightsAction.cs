using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// Represents the contributor insights action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContributorInsightsAction>))]
public sealed class ContributorInsightsAction : OpenStringEnum<ContributorInsightsAction>
{
    private ContributorInsightsAction(string value) : base(value)
    {
    }

    public static readonly ContributorInsightsAction Enable = new("ENABLE");

    public static readonly ContributorInsightsAction Disable = new("DISABLE");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
