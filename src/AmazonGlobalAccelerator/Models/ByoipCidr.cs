using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;
using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Models;

public record ByoipCidr
{
    /// <summary>
    /// The address range, in CIDR notation. For more information, see Bring your own IP addresses (BYOIP) in the Global Accelerator Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cidr")]
    public string? Cidr { get; init; }

    /// <summary>
    /// The state of the address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public State? State { get; init; }

    /// <summary>
    /// A history of status changes for an IP address range that you bring to Global Accelerator through bring your own IP address (BYOIP).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Events")]
    public IReadOnlyList<ByoipCidrEvent>? Events { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ByoipCidr? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cidr.ValueEquals(other.Cidr)
            && State.ValueEquals(other.State)
            && Events.ValueEquals(other.Events)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cidr);
        hash.AddValue(State);
        hash.AddValue(Events);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
