using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the UpdateCustomRoutingAcceleratorAttributes operation.
/// </summary>
public sealed record UpdateCustomRoutingAcceleratorAttributesOperationRequest
{
    public required XAmzTargetUpdateCustomRoutingAcceleratorAttributes XAmzTarget { get; init; }
}
