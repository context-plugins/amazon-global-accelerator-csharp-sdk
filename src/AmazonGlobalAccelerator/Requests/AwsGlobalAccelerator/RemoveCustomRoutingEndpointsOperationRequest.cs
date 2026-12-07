using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the RemoveCustomRoutingEndpoints operation.
/// </summary>
public sealed record RemoveCustomRoutingEndpointsOperationRequest
{
    public required XAmzTargetRemoveCustomRoutingEndpoints XAmzTarget { get; init; }
}
