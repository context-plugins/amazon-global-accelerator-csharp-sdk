using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record AddEndpointsRequest
{
    /// <summary>
    /// The list of endpoint objects.
    /// </summary>
    [JsonPropertyName("EndpointConfigurations")]
    public required IReadOnlyList<EndpointConfiguration> EndpointConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint group.
    /// </summary>
    [JsonPropertyName("EndpointGroupArn")]
    public required string EndpointGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddEndpointsRequest? other)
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
