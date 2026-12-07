using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the AdvertiseByoipCidr operation.
/// </summary>
public sealed record AdvertiseByoipCidrOperationRequest
{
    public required XAmzTargetAdvertiseByoipCidr XAmzTarget { get; init; }
}
