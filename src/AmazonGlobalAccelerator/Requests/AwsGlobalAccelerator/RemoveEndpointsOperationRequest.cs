using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the RemoveEndpoints operation.
/// </summary>
public sealed record RemoveEndpointsOperationRequest
{
    public required XAmzTargetRemoveEndpoints XAmzTarget { get; init; }
}
