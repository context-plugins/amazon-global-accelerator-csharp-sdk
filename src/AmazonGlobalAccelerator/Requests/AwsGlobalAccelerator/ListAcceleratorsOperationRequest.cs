using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.AwsGlobalAccelerator;

/// <summary>
/// The inputs of the ListAccelerators operation.
/// </summary>
public sealed record ListAcceleratorsOperationRequest
{
    public required XAmzTargetListAccelerators XAmzTarget { get; init; }
}
