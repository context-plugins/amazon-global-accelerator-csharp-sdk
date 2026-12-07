using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the ListCustomRoutingEndpointGroups operation.
/// </summary>
public sealed record ListCustomRoutingEndpointGroupsOperationRequest
{
    public required XAmzTargetListCustomRoutingEndpointGroups XAmzTarget { get; init; }
}
