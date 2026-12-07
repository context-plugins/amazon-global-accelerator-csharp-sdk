using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DeleteCustomRoutingListener operation.
/// </summary>
public sealed record DeleteCustomRoutingListenerOperationRequest
{
    public required XAmzTargetDeleteCustomRoutingListener XAmzTarget { get; init; }
}
