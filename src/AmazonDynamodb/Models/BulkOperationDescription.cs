using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Extensions;
using AmazonDynamodb.Core.Models;
using AmazonDynamodb.Models.Enums;

namespace AmazonDynamodb.Models;

public record BulkOperationDescription
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the bulk operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BulkOperationArn")]
    public string? BulkOperationArn { get; init; }

    /// <summary>
    /// The current status of the bulk operation can be one of the following values: IN_PROGRESS DynamoDB is processing the input. COMPLETED The bulk operation finished without parsing or validation errors. Condition-check failures do not cause the operation to complete with errors. COMPLETED_WITH_ERRORS The bulk operation finished, but DynamoDB couldn't process at least one input item because of a parsing or validation error. When you enable ERROR output, DynamoDB writes the details to the configured Amazon S3 output location. CANCELLING DynamoDB accepted a cancellation request and is stopping the op
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BulkOperationStatus")]
    public BulkOperationStatus? BulkOperationStatus { get; init; }

    /// <summary>
    /// A list containing identifying information for the table targeted by the bulk operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableDetails")]
    public IReadOnlyList<BulkOperationTableDetail>? TableDetails { get; init; }

    /// <summary>
    /// The idempotency token associated with the start request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputS3Configuration")]
    public InputS3Configuration? InputS3Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputS3Configuration")]
    public OutputS3Configuration? OutputS3Configuration { get; init; }

    /// <summary>
    /// The time when DynamoDB accepted the start request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time when the operation reached a terminal status. DynamoDB omits this value while the operation remains in progress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The number of input items that DynamoDB has processed. This count includes successful writes, parsing or validation failures, and condition-check failures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessedItemCount")]
    public int? ProcessedItemCount { get; init; }

    /// <summary>
    /// The number of bytes that DynamoDB has read from the Amazon S3 input objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessedInputBytes")]
    public int? ProcessedInputBytes { get; init; }

    /// <summary>
    /// The total size, in bytes, of the Amazon S3 input objects. DynamoDB omits this value until the initial input-size calculation completes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalInputBytes")]
    public int? TotalInputBytes { get; init; }

    /// <summary>
    /// Usage information for the table and its indexes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BulkOperationUsage")]
    public IReadOnlyList<BulkOperationUsage>? BulkOperationUsage { get; init; }

    /// <summary>
    /// The number of processed input items that failed because of parsing or validation errors. This count is included in ProcessedItemCount. Condition-check failures do not increase this count.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedItemCount")]
    public int? FailedItemCount { get; init; }

    /// <summary>
    /// A code that identifies why the bulk operation failed or was cancelled. DynamoDB returns this value only when BulkOperationStatus is FAILED or CANCELLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureCode")]
    public string? FailureCode { get; init; }

    /// <summary>
    /// A message that describes why the bulk operation failed or was cancelled. DynamoDB returns this value only when BulkOperationStatus is FAILED or CANCELLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureMessage")]
    public string? FailureMessage { get; init; }

    /// <summary>
    /// The maximum write request unit rate configured for the bulk operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxWriteRequestUnits")]
    public int? MaxWriteRequestUnits { get; init; }

    /// <summary>
    /// The performance tier selected for the bulk operation. Valid values are STANDARD and ACCELERATED. If the start request omitted this value, DynamoDB uses STANDARD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceTier")]
    public PerformanceTier? PerformanceTier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BulkOperationDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BulkOperationArn.ValueEquals(other.BulkOperationArn)
            && BulkOperationStatus.ValueEquals(other.BulkOperationStatus)
            && TableDetails.ValueEquals(other.TableDetails)
            && ClientToken.ValueEquals(other.ClientToken)
            && InputS3Configuration.ValueEquals(other.InputS3Configuration)
            && OutputS3Configuration.ValueEquals(other.OutputS3Configuration)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && ProcessedItemCount.ValueEquals(other.ProcessedItemCount)
            && ProcessedInputBytes.ValueEquals(other.ProcessedInputBytes)
            && TotalInputBytes.ValueEquals(other.TotalInputBytes)
            && BulkOperationUsage.ValueEquals(other.BulkOperationUsage)
            && FailedItemCount.ValueEquals(other.FailedItemCount)
            && FailureCode.ValueEquals(other.FailureCode)
            && FailureMessage.ValueEquals(other.FailureMessage)
            && MaxWriteRequestUnits.ValueEquals(other.MaxWriteRequestUnits)
            && PerformanceTier.ValueEquals(other.PerformanceTier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BulkOperationArn);
        hash.AddValue(BulkOperationStatus);
        hash.AddValue(TableDetails);
        hash.AddValue(ClientToken);
        hash.AddValue(InputS3Configuration);
        hash.AddValue(OutputS3Configuration);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(ProcessedItemCount);
        hash.AddValue(ProcessedInputBytes);
        hash.AddValue(TotalInputBytes);
        hash.AddValue(BulkOperationUsage);
        hash.AddValue(FailedItemCount);
        hash.AddValue(FailureCode);
        hash.AddValue(FailureMessage);
        hash.AddValue(MaxWriteRequestUnits);
        hash.AddValue(PerformanceTier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
