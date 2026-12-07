using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record DeleteListenerRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the listener.
    /// </summary>
    [JsonPropertyName("ListenerArn")]
    public required string ListenerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
