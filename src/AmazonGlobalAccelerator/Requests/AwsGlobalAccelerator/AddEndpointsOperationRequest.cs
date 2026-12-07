using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the AddEndpoints operation.
/// </summary>
public sealed record AddEndpointsOperationRequest
{
    public required XAmzTargetAddEndpoints XAmzTarget { get; init; }
}
