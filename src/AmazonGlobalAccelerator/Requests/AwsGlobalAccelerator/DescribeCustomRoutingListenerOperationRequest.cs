using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DescribeCustomRoutingListener operation.
/// </summary>
public sealed record DescribeCustomRoutingListenerOperationRequest
{
    public required XAmzTargetDescribeCustomRoutingListener XAmzTarget { get; init; }
}
