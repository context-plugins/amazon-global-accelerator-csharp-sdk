using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DeleteEndpointGroup operation.
/// </summary>
public sealed record DeleteEndpointGroupOperationRequest
{
    public required XAmzTargetDeleteEndpointGroup XAmzTarget { get; init; }
}
