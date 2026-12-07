using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DeleteAccelerator operation.
/// </summary>
public sealed record DeleteAcceleratorOperationRequest
{
    public required XAmzTargetDeleteAccelerator XAmzTarget { get; init; }
}
