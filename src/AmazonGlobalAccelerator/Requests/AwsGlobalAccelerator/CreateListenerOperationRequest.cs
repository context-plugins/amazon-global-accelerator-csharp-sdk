using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the CreateListener operation.
/// </summary>
public sealed record CreateListenerOperationRequest
{
    public required XAmzTargetCreateListener XAmzTarget { get; init; }
}
