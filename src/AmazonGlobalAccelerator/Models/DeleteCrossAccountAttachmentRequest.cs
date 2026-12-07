using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record DeleteCrossAccountAttachmentRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the cross-account attachment to delete.
    /// </summary>
    [JsonPropertyName("AttachmentArn")]
    public required string AttachmentArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
