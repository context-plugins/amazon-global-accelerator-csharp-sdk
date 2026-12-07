using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the CreateCustomRoutingEndpointGroup operation.
/// </summary>
public sealed record CreateCustomRoutingEndpointGroupOperationRequest
{
    public required XAmzTargetCreateCustomRoutingEndpointGroup XAmzTarget { get; init; }
}
