using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the ListEndpointGroups operation.
/// </summary>
public sealed record ListEndpointGroupsOperationRequest
{
    public required XAmzTargetListEndpointGroups XAmzTarget { get; init; }
}
