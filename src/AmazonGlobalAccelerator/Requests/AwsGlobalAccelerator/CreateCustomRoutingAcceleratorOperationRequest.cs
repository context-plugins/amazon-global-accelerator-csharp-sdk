using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the CreateCustomRoutingAccelerator operation.
/// </summary>
public sealed record CreateCustomRoutingAcceleratorOperationRequest
{
    public required XAmzTargetCreateCustomRoutingAccelerator XAmzTarget { get; init; }
}
