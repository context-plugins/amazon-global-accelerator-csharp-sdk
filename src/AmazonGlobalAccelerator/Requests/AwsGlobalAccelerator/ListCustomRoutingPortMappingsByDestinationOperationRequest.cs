using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the ListCustomRoutingPortMappingsByDestination operation.
/// </summary>
public sealed record ListCustomRoutingPortMappingsByDestinationOperationRequest
{
    public required XAmzTargetListCustomRoutingPortMappingsByDestination XAmzTarget { get; init; }
}
