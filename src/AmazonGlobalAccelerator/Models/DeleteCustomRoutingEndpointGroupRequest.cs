using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record DeleteCustomRoutingEndpointGroupRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint group to delete.
    /// </summary>
    [JsonPropertyName("EndpointGroupArn")]
    public required string EndpointGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
