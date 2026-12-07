using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record Attachment
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cross-account attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentArn")]
    public string? AttachmentArn { get; init; }

    /// <summary>
    /// The name of the cross-account attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The principals included in the cross-account attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Principals")]
    public IReadOnlyList<string>? Principals { get; init; }

    /// <summary>
    /// The resources included in the cross-account attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<Resource>? Resources { get; init; }

    /// <summary>
    /// The date and time that the cross-account attachment was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The date and time that the cross-account attachment was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTime")]
    public DateTimeOffset? CreatedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Attachment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttachmentArn.ValueEquals(other.AttachmentArn)
            && Name.ValueEquals(other.Name)
            && Principals.ValueEquals(other.Principals)
            && Resources.ValueEquals(other.Resources)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttachmentArn);
        hash.AddValue(Name);
        hash.AddValue(Principals);
        hash.AddValue(Resources);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(CreatedTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
