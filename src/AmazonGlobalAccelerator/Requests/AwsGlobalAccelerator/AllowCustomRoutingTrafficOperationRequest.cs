using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the AllowCustomRoutingTraffic operation.
/// </summary>
public sealed record AllowCustomRoutingTrafficOperationRequest
{
    public required XAmzTargetAllowCustomRoutingTraffic XAmzTarget { get; init; }
}
