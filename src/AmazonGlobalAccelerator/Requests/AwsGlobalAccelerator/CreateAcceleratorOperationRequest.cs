using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the CreateAccelerator operation.
/// </summary>
public sealed record CreateAcceleratorOperationRequest
{
    public required XAmzTargetCreateAccelerator XAmzTarget { get; init; }
}
