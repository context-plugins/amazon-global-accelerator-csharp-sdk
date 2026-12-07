using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;
using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Models;

public record PortMapping
{
    /// <summary>
    /// The accelerator port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorPort")]
    public int? AcceleratorPort { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointGroupArn")]
    public string? EndpointGroupArn { get; init; }

    /// <summary>
    /// The IP address of the VPC subnet (the subnet ID).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointId")]
    public string? EndpointId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationSocketAddress")]
    public SocketAddress? DestinationSocketAddress { get; init; }

    /// <summary>
    /// The protocols supported by the endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocols")]
    public IReadOnlyList<Protocol>? Protocols { get; init; }

    /// <summary>
    /// Indicates whether or not a port mapping destination can receive traffic. The value is either ALLOW, if traffic is allowed to the destination, or DENY, if traffic is not allowed to the destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationTrafficState")]
    public DestinationTrafficState? DestinationTrafficState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PortMapping? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AcceleratorPort.ValueEquals(other.AcceleratorPort)
            && EndpointGroupArn.ValueEquals(other.EndpointGroupArn)
            && EndpointId.ValueEquals(other.EndpointId)
            && DestinationSocketAddress.ValueEquals(other.DestinationSocketAddress)
            && Protocols.ValueEquals(other.Protocols)
            && DestinationTrafficState.ValueEquals(other.DestinationTrafficState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AcceleratorPort);
        hash.AddValue(EndpointGroupArn);
        hash.AddValue(EndpointId);
        hash.AddValue(DestinationSocketAddress);
        hash.AddValue(Protocols);
        hash.AddValue(DestinationTrafficState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
