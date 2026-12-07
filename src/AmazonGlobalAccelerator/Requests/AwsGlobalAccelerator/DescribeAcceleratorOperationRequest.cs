using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DescribeAccelerator operation.
/// </summary>
public sealed record DescribeAcceleratorOperationRequest
{
    public required XAmzTargetDescribeAccelerator XAmzTarget { get; init; }
}
