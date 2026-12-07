using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record UpdateCustomRoutingListenerRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the listener to update.
    /// </summary>
    [JsonPropertyName("ListenerArn")]
    public required string ListenerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated port range to support for connections from clients to your accelerator. If you remove ports that are currently being used by a subnet endpoint, the call fails. Separately, you set port ranges for endpoints. For more information, see About endpoints for custom routing accelerators.
    /// </summary>
    [JsonPropertyName("PortRanges")]
    public required IReadOnlyList<PortRange> PortRanges
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateCustomRoutingListenerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ListenerArn.ValueEquals(other.ListenerArn)
            && PortRanges.ValueEquals(other.PortRanges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ListenerArn);
        hash.AddValue(PortRanges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
