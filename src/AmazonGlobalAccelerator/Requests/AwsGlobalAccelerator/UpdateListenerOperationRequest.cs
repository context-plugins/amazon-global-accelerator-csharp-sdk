using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the UpdateListener operation.
/// </summary>
public sealed record UpdateListenerOperationRequest
{
    public required XAmzTargetUpdateListener XAmzTarget { get; init; }
}
