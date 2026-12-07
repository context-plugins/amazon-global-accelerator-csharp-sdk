using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record CustomRoutingEndpointGroup
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointGroupArn")]
    public string? EndpointGroupArn { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the endpoint group is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointGroupRegion")]
    public string? EndpointGroupRegion { get; init; }

    /// <summary>
    /// For a custom routing accelerator, describes the port range and protocol for all endpoints (virtual private cloud subnets) in an endpoint group to accept client traffic on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationDescriptions")]
    public IReadOnlyList<CustomRoutingDestinationDescription>? DestinationDescriptions { get; init; }

    /// <summary>
    /// For a custom routing accelerator, describes the endpoints (virtual private cloud subnets) in an endpoint group to accept client traffic on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointDescriptions")]
    public IReadOnlyList<CustomRoutingEndpointDescription>? EndpointDescriptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomRoutingEndpointGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EndpointGroupArn.ValueEquals(other.EndpointGroupArn)
            && EndpointGroupRegion.ValueEquals(other.EndpointGroupRegion)
            && DestinationDescriptions.ValueEquals(other.DestinationDescriptions)
            && EndpointDescriptions.ValueEquals(other.EndpointDescriptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EndpointGroupArn);
        hash.AddValue(EndpointGroupRegion);
        hash.AddValue(DestinationDescriptions);
        hash.AddValue(EndpointDescriptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
