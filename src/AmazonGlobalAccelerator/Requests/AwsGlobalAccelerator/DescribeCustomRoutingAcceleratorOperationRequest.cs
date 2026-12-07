using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DescribeCustomRoutingAccelerator operation.
/// </summary>
public sealed record DescribeCustomRoutingAcceleratorOperationRequest
{
    public required XAmzTargetDescribeCustomRoutingAccelerator XAmzTarget { get; init; }
}
