using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record AddCustomRoutingEndpointsRequest
{
    /// <summary>
    /// The list of endpoint objects to add to a custom routing accelerator.
    /// </summary>
    [JsonPropertyName("EndpointConfigurations")]
    public required IReadOnlyList<CustomRoutingEndpointConfiguration> EndpointConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint group for the custom routing endpoint.
    /// </summary>
    [JsonPropertyName("EndpointGroupArn")]
    public required string EndpointGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddCustomRoutingEndpointsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EndpointConfigurations.ValueEquals(other.EndpointConfigurations)
            && EndpointGroupArn.ValueEquals(other.EndpointGroupArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EndpointConfigurations);
        hash.AddValue(EndpointGroupArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
