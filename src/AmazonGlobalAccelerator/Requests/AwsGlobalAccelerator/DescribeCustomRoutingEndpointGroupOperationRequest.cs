using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DescribeCustomRoutingEndpointGroup operation.
/// </summary>
public sealed record DescribeCustomRoutingEndpointGroupOperationRequest
{
    public required XAmzTargetDescribeCustomRoutingEndpointGroup XAmzTarget { get; init; }
}
