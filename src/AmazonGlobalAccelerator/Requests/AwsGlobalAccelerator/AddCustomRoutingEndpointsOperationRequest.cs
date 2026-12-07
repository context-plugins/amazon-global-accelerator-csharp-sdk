using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the AddCustomRoutingEndpoints operation.
/// </summary>
public sealed record AddCustomRoutingEndpointsOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
