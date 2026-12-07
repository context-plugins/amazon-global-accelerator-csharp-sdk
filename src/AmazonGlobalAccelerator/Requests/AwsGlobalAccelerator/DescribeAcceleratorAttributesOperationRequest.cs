using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DescribeAcceleratorAttributes operation.
/// </summary>
public sealed record DescribeAcceleratorAttributesOperationRequest
{
    public required XAmzTargetDescribeAcceleratorAttributes XAmzTarget { get; init; }
}
