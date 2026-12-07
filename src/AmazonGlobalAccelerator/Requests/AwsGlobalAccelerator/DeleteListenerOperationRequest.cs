using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DeleteListener operation.
/// </summary>
public sealed record DeleteListenerOperationRequest
{
    public required XAmzTargetDeleteListener XAmzTarget { get; init; }
}
