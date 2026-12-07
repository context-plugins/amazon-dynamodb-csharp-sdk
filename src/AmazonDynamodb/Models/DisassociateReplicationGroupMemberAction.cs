using System;
using System.Text.Json.Serialization;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb.Models;

public record DisassociateReplicationGroupMemberAction
{
    /// <summary>
    /// The Region of the replica to disassociate. Set this value to the Region where you send the UpdateTable request. You must use credentials for the account that owns the replica.
    /// </summary>
    [JsonPropertyName("RegionName")]
    public required string RegionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The mode for handling pending replication before disassociation completes. You must specify WAIT_FOR_REPLICATION. For more information, see Disassociating a global table replica in the Amazon DynamoDB Developer Guide.
    /// </summary>
    [JsonPropertyName("DisassociationMode")]
    public string DisassociationMode { get; } = "WAIT_FOR_REPLICATION";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
