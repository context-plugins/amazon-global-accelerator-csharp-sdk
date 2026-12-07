using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record DescribeCustomRoutingAcceleratorAttributesRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the custom routing accelerator to describe the attributes for.
    /// </summary>
    [JsonPropertyName("AcceleratorArn")]
    public required string AcceleratorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
