using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the UpdateEndpointGroup operation.
/// </summary>
public sealed record UpdateEndpointGroupOperationRequest
{
    public required XAmzTargetUpdateEndpointGroup XAmzTarget { get; init; }
}
