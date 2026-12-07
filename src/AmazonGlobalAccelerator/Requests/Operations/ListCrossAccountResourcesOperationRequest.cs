using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.Operations;

/// <summary>
/// The inputs of the ListCrossAccountResources operation.
/// </summary>
public sealed record ListCrossAccountResourcesOperationRequest
{
    public required XAmzTargetListCrossAccountResources XAmzTarget { get; init; }
}
