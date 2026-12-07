using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DescribeListener operation.
/// </summary>
public sealed record DescribeListenerOperationRequest
{
    public required XAmzTargetDescribeListener XAmzTarget { get; init; }
}
