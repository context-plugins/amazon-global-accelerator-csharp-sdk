using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DescribeEndpointGroup operation.
/// </summary>
public sealed record DescribeEndpointGroupOperationRequest
{
    public required XAmzTargetDescribeEndpointGroup XAmzTarget { get; init; }
}
