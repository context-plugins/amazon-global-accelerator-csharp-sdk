using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the CreateEndpointGroup operation.
/// </summary>
public sealed record CreateEndpointGroupOperationRequest
{
    public required XAmzTargetCreateEndpointGroup XAmzTarget { get; init; }
}
