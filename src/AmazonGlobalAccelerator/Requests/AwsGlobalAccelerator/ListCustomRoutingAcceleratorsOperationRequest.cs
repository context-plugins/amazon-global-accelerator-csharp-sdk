using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the ListCustomRoutingAccelerators operation.
/// </summary>
public sealed record ListCustomRoutingAcceleratorsOperationRequest
{
    public required XAmzTargetListCustomRoutingAccelerators XAmzTarget { get; init; }
}
