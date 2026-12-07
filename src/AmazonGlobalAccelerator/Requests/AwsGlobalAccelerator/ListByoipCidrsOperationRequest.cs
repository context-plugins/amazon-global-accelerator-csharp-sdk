using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the ListByoipCidrs operation.
/// </summary>
public sealed record ListByoipCidrsOperationRequest
{
    public required XAmzTargetListByoipCidrs XAmzTarget { get; init; }
}
