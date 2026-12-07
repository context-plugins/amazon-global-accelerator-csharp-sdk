using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;
using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Models;

public record UpdateCustomRoutingAcceleratorRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the accelerator to update.
    /// </summary>
    [JsonPropertyName("AcceleratorArn")]
    public required string AcceleratorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the accelerator. The name can have a maximum of 64 characters, must contain only alphanumeric characters, periods (.), or hyphens (-), and must not begin or end with a hyphen or period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The IP address type that an accelerator supports. For a custom routing accelerator, the value must be IPV4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddressType")]
    public IpAddressTypeVariantCbbemu? IpAddressType { get; init; }

    /// <summary>
    /// The IP addresses for an accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddresses")]
    public IReadOnlyList<string>? IpAddresses { get; init; }

    /// <summary>
    /// Indicates whether an accelerator is enabled. The value is true or false. The default value is true. If the value is set to true, the accelerator cannot be deleted. If set to false, the accelerator can be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateCustomRoutingAcceleratorRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AcceleratorArn.ValueEquals(other.AcceleratorArn)
            && Name.ValueEquals(other.Name)
            && IpAddressType.ValueEquals(other.IpAddressType)
            && IpAddresses.ValueEquals(other.IpAddresses)
            && Enabled.ValueEquals(other.Enabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AcceleratorArn);
        hash.AddValue(Name);
        hash.AddValue(IpAddressType);
        hash.AddValue(IpAddresses);
        hash.AddValue(Enabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
