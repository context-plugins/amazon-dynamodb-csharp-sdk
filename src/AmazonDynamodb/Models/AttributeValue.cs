using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AttributeValue
{
    /// <summary>
    /// An attribute of type String. For example: "S": "Hello"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S")]
    public string? S { get; init; }

    /// <summary>
    /// An attribute of type Number. For example: "N": "123.45" Numbers are sent across the network to DynamoDB as strings, to maximize compatibility across languages and libraries. However, DynamoDB treats them as number type attributes for mathematical operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("N")]
    public string? N { get; init; }

    /// <summary>
    /// An attribute of type Binary. For example: "B": "dGhpcyB0ZXh0IGlzIGJhc2U2NC1lbmNvZGVk"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("B")]
    public string? B { get; init; }

    /// <summary>
    /// An attribute of type String Set. For example: "SS": ["Giraffe", "Hippo" ,"Zebra"]
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SS")]
    public IReadOnlyList<string>? Ss { get; init; }

    /// <summary>
    /// An attribute of type Number Set. For example: "NS": ["42.2", "-19", "7.5", "3.14"] Numbers are sent across the network to DynamoDB as strings, to maximize compatibility across languages and libraries. However, DynamoDB treats them as number type attributes for mathematical operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NS")]
    public IReadOnlyList<string>? Ns { get; init; }

    /// <summary>
    /// An attribute of type Binary Set. For example: "BS": ["U3Vubnk=", "UmFpbnk=", "U25vd3k="]
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BS")]
    public IReadOnlyList<string>? Bs { get; init; }

    /// <summary>
    /// An attribute of type Map. For example: "M": {"Name": {"S": "Joe"}, "Age": {"N": "35"}}
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("M")]
    public IReadOnlyDictionary<string, AttributeValue>? M
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// An attribute of type List. For example: "L": [ {"S": "Cookies"} , {"S": "Coffee"}, {"N": "3.14159"}]
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("L")]
    public IReadOnlyList<AttributeValue>? L { get; init; }

    /// <summary>
    /// An attribute of type Null. For example: "NULL": true
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NULL")]
    public bool? Null { get; init; }

    /// <summary>
    /// An attribute of type Boolean. For example: "BOOL": true
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BOOL")]
    public bool? Bool { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return S.ValueEquals(other.S)
            && N.ValueEquals(other.N)
            && B.ValueEquals(other.B)
            && Ss.ValueEquals(other.Ss)
            && Ns.ValueEquals(other.Ns)
            && Bs.ValueEquals(other.Bs)
            && M.ValueEquals(other.M)
            && L.ValueEquals(other.L)
            && Null.ValueEquals(other.Null)
            && Bool.ValueEquals(other.Bool)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(S);
        hash.AddValue(N);
        hash.AddValue(B);
        hash.AddValue(Ss);
        hash.AddValue(Ns);
        hash.AddValue(Bs);
        hash.AddValue(M);
        hash.AddValue(L);
        hash.AddValue(Null);
        hash.AddValue(Bool);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
