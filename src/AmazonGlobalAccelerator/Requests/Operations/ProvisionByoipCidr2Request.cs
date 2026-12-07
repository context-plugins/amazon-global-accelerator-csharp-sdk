using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.Operations;

/// <summary>
/// The inputs of the ProvisionByoipCidr2 operation.
/// </summary>
public sealed record ProvisionByoipCidr2Request
{
    public required XAmzTargetProvisionByoipCidr XAmzTarget { get; init; }
}
