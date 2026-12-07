using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DeleteCustomRoutingAccelerator operation.
/// </summary>
public sealed record DeleteCustomRoutingAcceleratorOperationRequest
{
    public required XAmzTargetDeleteCustomRoutingAccelerator XAmzTarget { get; init; }
}
