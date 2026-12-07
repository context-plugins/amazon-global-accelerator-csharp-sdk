using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.Operations;

/// <summary>
/// The inputs of the AllowCustomRoutingTraffic2 operation.
/// </summary>
public sealed record AllowCustomRoutingTraffic2Request
{
    public required XAmzTargetAllowCustomRoutingTraffic XAmzTarget { get; init; }
}
