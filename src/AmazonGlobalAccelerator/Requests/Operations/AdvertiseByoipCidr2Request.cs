using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.Operations;

/// <summary>
/// The inputs of the AdvertiseByoipCidr2 operation.
/// </summary>
public sealed record AdvertiseByoipCidr2Request
{
    public required XAmzTargetAdvertiseByoipCidr XAmzTarget { get; init; }
}
