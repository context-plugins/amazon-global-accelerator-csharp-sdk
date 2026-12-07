using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record CreateCustomRoutingEndpointGroupRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the listener for a custom routing endpoint.
    /// </summary>
    [JsonPropertyName("ListenerArn")]
    public required string ListenerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services Region where the endpoint group is located. A listener can have only one endpoint group in a specific Region.
    /// </summary>
    [JsonPropertyName("EndpointGroupRegion")]
    public required string EndpointGroupRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sets the port range and protocol for all endpoints (virtual private cloud subnets) in a custom routing endpoint group to accept client traffic on.
    /// </summary>
    [JsonPropertyName("DestinationConfigurations")]
    public required IReadOnlyList<CustomRoutingDestinationConfiguration> DestinationConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency—that is, the uniqueness—of the request.
    /// </summary>
    [JsonPropertyName("IdempotencyToken")]
    public required string IdempotencyToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateCustomRoutingEndpointGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ListenerArn.ValueEquals(other.ListenerArn)
            && EndpointGroupRegion.ValueEquals(other.EndpointGroupRegion)
            && DestinationConfigurations.ValueEquals(other.DestinationConfigurations)
            && IdempotencyToken.ValueEquals(other.IdempotencyToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ListenerArn);
        hash.AddValue(EndpointGroupRegion);
        hash.AddValue(DestinationConfigurations);
        hash.AddValue(IdempotencyToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
