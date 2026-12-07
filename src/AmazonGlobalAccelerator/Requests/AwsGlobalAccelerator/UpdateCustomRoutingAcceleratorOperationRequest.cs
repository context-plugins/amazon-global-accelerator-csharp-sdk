using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the UpdateCustomRoutingAccelerator operation.
/// </summary>
public sealed record UpdateCustomRoutingAcceleratorOperationRequest
{
    public required XAmzTargetUpdateCustomRoutingAccelerator XAmzTarget { get; init; }
}
