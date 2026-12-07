using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DeleteCustomRoutingEndpointGroup operation.
/// </summary>
public sealed record DeleteCustomRoutingEndpointGroupOperationRequest
{
    public required XAmzTargetDeleteCustomRoutingEndpointGroup XAmzTarget { get; init; }
}
