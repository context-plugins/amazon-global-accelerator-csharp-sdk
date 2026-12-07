using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the ListListeners operation.
/// </summary>
public sealed record ListListenersOperationRequest
{
    public required XAmzTargetListListeners XAmzTarget { get; init; }
}
