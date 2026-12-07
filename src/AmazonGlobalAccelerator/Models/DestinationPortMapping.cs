using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;
using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Models;

public record DestinationPortMapping
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the custom routing accelerator that you have port mappings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorArn")]
    public string? AcceleratorArn { get; init; }

    /// <summary>
    /// The IP address/port combinations (sockets) that map to a given destination socket address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorSocketAddresses")]
    public IReadOnlyList<SocketAddress>? AcceleratorSocketAddresses { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointGroupArn")]
    public string? EndpointGroupArn { get; init; }

    /// <summary>
    /// The ID for the virtual private cloud (VPC) subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointId")]
    public string? EndpointId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region for the endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointGroupRegion")]
    public string? EndpointGroupRegion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationSocketAddress")]
    public SocketAddress? DestinationSocketAddress { get; init; }

    /// <summary>
    /// The IP address type that an accelerator supports. For a custom routing accelerator, the value must be IPV4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddressType")]
    public IpAddressTypeVariantCbbemu? IpAddressType { get; init; }

    /// <summary>
    /// Indicates whether or not a port mapping destination can receive traffic. The value is either ALLOW, if traffic is allowed to the destination, or DENY, if traffic is not allowed to the destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationTrafficState")]
    public DestinationTrafficState? DestinationTrafficState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DestinationPortMapping? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AcceleratorArn.ValueEquals(other.AcceleratorArn)
            && AcceleratorSocketAddresses.ValueEquals(other.AcceleratorSocketAddresses)
            && EndpointGroupArn.ValueEquals(other.EndpointGroupArn)
            && EndpointId.ValueEquals(other.EndpointId)
            && EndpointGroupRegion.ValueEquals(other.EndpointGroupRegion)
            && DestinationSocketAddress.ValueEquals(other.DestinationSocketAddress)
            && IpAddressType.ValueEquals(other.IpAddressType)
            && DestinationTrafficState.ValueEquals(other.DestinationTrafficState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AcceleratorArn);
        hash.AddValue(AcceleratorSocketAddresses);
        hash.AddValue(EndpointGroupArn);
        hash.AddValue(EndpointId);
        hash.AddValue(EndpointGroupRegion);
        hash.AddValue(DestinationSocketAddress);
        hash.AddValue(IpAddressType);
        hash.AddValue(DestinationTrafficState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
