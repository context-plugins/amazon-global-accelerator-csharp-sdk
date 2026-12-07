using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record AddEndpointsResponse
{
    /// <summary>
    /// The list of endpoint objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointDescriptions")]
    public IReadOnlyList<EndpointDescription>? EndpointDescriptions { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointGroupArn")]
    public string? EndpointGroupArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddEndpointsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EndpointDescriptions.ValueEquals(other.EndpointDescriptions)
            && EndpointGroupArn.ValueEquals(other.EndpointGroupArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EndpointDescriptions);
        hash.AddValue(EndpointGroupArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
