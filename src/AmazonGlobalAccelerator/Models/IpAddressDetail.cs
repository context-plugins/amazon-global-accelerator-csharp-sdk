using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record IpAddressDetail
{
    /// <summary>
    /// The static IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// The network zone that the specified IP address is located on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkZone")]
    public string? NetworkZone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
