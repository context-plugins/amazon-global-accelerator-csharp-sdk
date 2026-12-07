using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record ListCrossAccountResourceAccountsResponse
{
    /// <summary>
    /// The account IDs of principals (resource owners) in a cross-account attachment who can work with resources listed in the same attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceOwnerAwsAccountIds")]
    public IReadOnlyList<string>? ResourceOwnerAwsAccountIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListCrossAccountResourceAccountsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceOwnerAwsAccountIds.ValueEquals(other.ResourceOwnerAwsAccountIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceOwnerAwsAccountIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
