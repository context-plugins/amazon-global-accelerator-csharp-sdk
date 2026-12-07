using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the ProvisionByoipCidr operation.
/// </summary>
public sealed record ProvisionByoipCidrOperationRequest
{
    public required XAmzTargetProvisionByoipCidr XAmzTarget { get; init; }
}
