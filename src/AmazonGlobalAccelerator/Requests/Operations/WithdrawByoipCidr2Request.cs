using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.Operations;

/// <summary>
/// The inputs of the WithdrawByoipCidr2 operation.
/// </summary>
public sealed record WithdrawByoipCidr2Request
{
    public required XAmzTargetWithdrawByoipCidr XAmzTarget { get; init; }
}
