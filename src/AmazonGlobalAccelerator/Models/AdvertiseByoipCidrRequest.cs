using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record AdvertiseByoipCidrRequest
{
    /// <summary>
    /// The address range, in CIDR notation. This must be the exact range that you provisioned. You can't advertise only a portion of the provisioned range. For more information, see Bring your own IP addresses (BYOIP) in the Global Accelerator Developer Guide.
    /// </summary>
    [JsonPropertyName("Cidr")]
    public required string Cidr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
