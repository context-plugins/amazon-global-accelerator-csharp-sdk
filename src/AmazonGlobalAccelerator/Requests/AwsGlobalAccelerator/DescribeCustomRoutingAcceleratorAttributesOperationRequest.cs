using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DescribeCustomRoutingAcceleratorAttributes operation.
/// </summary>
public sealed record DescribeCustomRoutingAcceleratorAttributesOperationRequest
{
    public required XAmzTargetDescribeCustomRoutingAcceleratorAttributes XAmzTarget { get; init; }
}
