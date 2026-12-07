using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record RemoveCustomRoutingEndpointsRequest
{
    /// <summary>
    /// The IDs for the endpoints. For custom routing accelerators, endpoint IDs are the virtual private cloud (VPC) subnet IDs.
    /// </summary>
    [JsonPropertyName("EndpointIds")]
    public required IReadOnlyList<string> EndpointIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint group to remove endpoints from.
    /// </summary>
    [JsonPropertyName("EndpointGroupArn")]
    public required string EndpointGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RemoveCustomRoutingEndpointsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EndpointIds.ValueEquals(other.EndpointIds)
            && EndpointGroupArn.ValueEquals(other.EndpointGroupArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EndpointIds);
        hash.AddValue(EndpointGroupArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
