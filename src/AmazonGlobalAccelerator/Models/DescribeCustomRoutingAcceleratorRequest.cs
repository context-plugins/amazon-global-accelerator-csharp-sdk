using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record DescribeCustomRoutingAcceleratorRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the accelerator to describe.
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
