using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.Operations;

/// <summary>
/// The inputs of the DenyCustomRoutingTraffic2 operation.
/// </summary>
public sealed record DenyCustomRoutingTraffic2Request
{
    public required XAmzTargetDenyCustomRoutingTraffic XAmzTarget { get; init; }
}
