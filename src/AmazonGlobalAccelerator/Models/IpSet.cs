using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;
using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Models;

public record IpSet
{
    /// <summary>
    /// IpFamily is deprecated and has been replaced by IpAddressFamily.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpFamily")]
    public string? IpFamily { get; init; }

    /// <summary>
    /// The array of IP addresses in the IP address set. An IP address set can have a maximum of two IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddresses")]
    public IReadOnlyList<string>? IpAddresses { get; init; }

    /// <summary>
    /// The types of IP addresses included in this IP set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddressFamily")]
    public IpAddressFamily? IpAddressFamily { get; init; }

    /// <summary>
    /// The array of IP addresses in the IP address set, with detailed information about the IP addresses. An IP address set can have a maximum of two IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddressDetails")]
    public IReadOnlyList<IpAddressDetail>? IpAddressDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpSet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpFamily.ValueEquals(other.IpFamily)
            && IpAddresses.ValueEquals(other.IpAddresses)
            && IpAddressFamily.ValueEquals(other.IpAddressFamily)
            && IpAddressDetails.ValueEquals(other.IpAddressDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpFamily);
        hash.AddValue(IpAddresses);
        hash.AddValue(IpAddressFamily);
        hash.AddValue(IpAddressDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
