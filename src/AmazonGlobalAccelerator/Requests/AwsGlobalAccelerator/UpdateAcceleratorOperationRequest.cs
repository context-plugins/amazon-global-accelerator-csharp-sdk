using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the UpdateAccelerator operation.
/// </summary>
public sealed record UpdateAcceleratorOperationRequest
{
    public required XAmzTargetUpdateAccelerator XAmzTarget { get; init; }
}
