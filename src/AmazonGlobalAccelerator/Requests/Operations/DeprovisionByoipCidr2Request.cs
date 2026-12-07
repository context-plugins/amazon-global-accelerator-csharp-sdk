using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.Operations;

/// <summary>
/// The inputs of the DeprovisionByoipCidr2 operation.
/// </summary>
public sealed record DeprovisionByoipCidr2Request
{
    public required XAmzTargetDeprovisionByoipCidr XAmzTarget { get; init; }
}
