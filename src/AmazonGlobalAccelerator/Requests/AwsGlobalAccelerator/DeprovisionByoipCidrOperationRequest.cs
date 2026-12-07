using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the DeprovisionByoipCidr operation.
/// </summary>
public sealed record DeprovisionByoipCidrOperationRequest
{
    public required XAmzTargetDeprovisionByoipCidr XAmzTarget { get; init; }
}
