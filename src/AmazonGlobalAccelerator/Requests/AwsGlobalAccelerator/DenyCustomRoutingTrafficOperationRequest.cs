using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DenyCustomRoutingTraffic operation.
/// </summary>
public sealed record DenyCustomRoutingTrafficOperationRequest
{
    public required XAmzTargetDenyCustomRoutingTraffic XAmzTarget { get; init; }
}
