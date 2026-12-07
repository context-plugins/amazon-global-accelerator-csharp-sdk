using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the ListCustomRoutingListeners operation.
/// </summary>
public sealed record ListCustomRoutingListenersOperationRequest
{
    public required XAmzTargetListCustomRoutingListeners XAmzTarget { get; init; }
}
