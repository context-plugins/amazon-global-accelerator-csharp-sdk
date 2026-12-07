using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the UpdateAcceleratorAttributes operation.
/// </summary>
public sealed record UpdateAcceleratorAttributesOperationRequest
{
    public required XAmzTargetUpdateAcceleratorAttributes XAmzTarget { get; init; }
}
