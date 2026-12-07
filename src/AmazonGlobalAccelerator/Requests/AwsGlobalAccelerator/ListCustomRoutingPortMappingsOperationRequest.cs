using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the ListCustomRoutingPortMappings operation.
/// </summary>
public sealed record ListCustomRoutingPortMappingsOperationRequest
{
    public required XAmzTargetListCustomRoutingPortMappings XAmzTarget { get; init; }
}
