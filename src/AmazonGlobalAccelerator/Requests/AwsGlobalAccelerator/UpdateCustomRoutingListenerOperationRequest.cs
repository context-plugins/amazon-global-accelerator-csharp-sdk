using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the UpdateCustomRoutingListener operation.
/// </summary>
public sealed record UpdateCustomRoutingListenerOperationRequest
{
    public required XAmzTargetUpdateCustomRoutingListener XAmzTarget { get; init; }
}
