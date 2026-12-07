using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record CustomRoutingListener
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the listener.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListenerArn")]
    public string? ListenerArn { get; init; }

    /// <summary>
    /// The port range to support for connections from clients to your accelerator. Separately, you set port ranges for endpoints. For more information, see About endpoints for custom routing accelerators.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortRanges")]
    public IReadOnlyList<PortRange>? PortRanges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomRoutingListener? other)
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
