using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Enum;

namespace AmazonDynamodb.Models.Enums;

/// <summary>
/// The distance function used to calculate similarity between vectors.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DistanceFunctionVectorIndexDescription>))]
public sealed class DistanceFunctionVectorIndexDescription : OpenStringEnum<DistanceFunctionVectorIndexDescription>
{
    private DistanceFunctionVectorIndexDescription(string value) : base(value)
    {
    }

    public static readonly DistanceFunctionVectorIndexDescription Cosine = new("COSINE");

    public static readonly DistanceFunctionVectorIndexDescription DotProduct = new("DOT_PRODUCT");

    public static readonly DistanceFunctionVectorIndexDescription Euclidean = new("EUCLIDEAN");

    public TResult Match<TResult>(Func<TResult> onCosine,
        Func<TResult> onDotProduct,
        Func<TResult> onEuclidean,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cosine => onCosine(),
            _ when this == DotProduct => onDotProduct(),
            _ when this == Euclidean => onEuclidean(),
            _ => otherwise(Value)
        };

    public void Match(Action onCosine, Action onDotProduct, Action onEuclidean, Action<string> otherwise)
    {
        if (this == Cosine) onCosine();
        else if (this == DotProduct) onDotProduct();
        else if (this == Euclidean) onEuclidean();
        else otherwise(Value);
    }
}
