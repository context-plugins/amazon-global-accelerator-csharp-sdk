using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record UpdateCrossAccountAttachmentRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the cross-account attachment to update.
    /// </summary>
    [JsonPropertyName("AttachmentArn")]
    public required string AttachmentArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the cross-account attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The principals to add to the cross-account attachment. A principal is an account or the Amazon Resource Name (ARN) of an accelerator that the attachment gives permission to work with resources from another account. The resources are also listed in the attachment. To add more than one principal, separate the account numbers or accelerator ARNs, or both, with commas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddPrincipals")]
    public IReadOnlyList<string>? AddPrincipals { get; init; }

    /// <summary>
    /// The principals to remove from the cross-account attachment. A principal is an account or the Amazon Resource Name (ARN) of an accelerator that the attachment gives permission to work with resources from another account. The resources are also listed in the attachment. To remove more than one principal, separate the account numbers or accelerator ARNs, or both, with commas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemovePrincipals")]
    public IReadOnlyList<string>? RemovePrincipals { get; init; }

    /// <summary>
    /// The resources to add to the cross-account attachment. A resource listed in a cross-account attachment can be used with an accelerator by the principals that are listed in the attachment. To add more than one resource, separate the resource ARNs with commas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddResources")]
    public IReadOnlyList<Resource>? AddResources { get; init; }

    /// <summary>
    /// The resources to remove from the cross-account attachment. A resource listed in a cross-account attachment can be used with an accelerator by the principals that are listed in the attachment. To remove more than one resource, separate the resource ARNs with commas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveResources")]
    public IReadOnlyList<Resource>? RemoveResources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateCrossAccountAttachmentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AttachmentArn.ValueEquals(other.AttachmentArn)
            && Name.ValueEquals(other.Name)
            && AddPrincipals.ValueEquals(other.AddPrincipals)
            && RemovePrincipals.ValueEquals(other.RemovePrincipals)
            && AddResources.ValueEquals(other.AddResources)
            && RemoveResources.ValueEquals(other.RemoveResources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AttachmentArn);
        hash.AddValue(Name);
        hash.AddValue(AddPrincipals);
        hash.AddValue(RemovePrincipals);
        hash.AddValue(AddResources);
        hash.AddValue(RemoveResources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
