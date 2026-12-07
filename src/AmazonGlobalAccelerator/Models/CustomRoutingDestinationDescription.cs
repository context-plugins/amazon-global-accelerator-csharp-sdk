using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;
using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Models;

public record CustomRoutingDestinationDescription
{
    /// <summary>
    /// The first port, inclusive, in the range of ports for the endpoint group that is associated with a custom routing accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FromPort")]
    public int? FromPort { get; init; }

    /// <summary>
    /// The last port, inclusive, in the range of ports for the endpoint group that is associated with a custom routing accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ToPort")]
    public int? ToPort { get; init; }

    /// <summary>
    /// The protocol for the endpoint group that is associated with a custom routing accelerator. The protocol can be either TCP or UDP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocols")]
    public IReadOnlyList<Protocol>? Protocols { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomRoutingDestinationDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FromPort.ValueEquals(other.FromPort)
            && ToPort.ValueEquals(other.ToPort)
            && Protocols.ValueEquals(other.Protocols)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FromPort);
        hash.AddValue(ToPort);
        hash.AddValue(Protocols);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
