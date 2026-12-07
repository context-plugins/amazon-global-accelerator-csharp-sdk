using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the CreateCustomRoutingListener operation.
/// </summary>
public sealed record CreateCustomRoutingListenerOperationRequest
{
    public required XAmzTargetCreateCustomRoutingListener XAmzTarget { get; init; }
}
