using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.Operations;

/// <summary>
/// The inputs of the ListCrossAccountResourceAccounts operation.
/// </summary>
public sealed record ListCrossAccountResourceAccountsRequest
{
    public required XAmzTargetListCrossAccountResourceAccounts XAmzTarget { get; init; }
}
