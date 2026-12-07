using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the WithdrawByoipCidr operation.
/// </summary>
public sealed record WithdrawByoipCidrOperationRequest
{
    public required XAmzTargetWithdrawByoipCidr XAmzTarget { get; init; }
}
