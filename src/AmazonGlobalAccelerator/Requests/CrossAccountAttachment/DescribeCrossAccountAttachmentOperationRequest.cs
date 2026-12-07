using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.CrossAccountAttachment;

/// <summary>
/// The inputs of the DescribeCrossAccountAttachment operation.
/// </summary>
public sealed record DescribeCrossAccountAttachmentOperationRequest
{
    public required XAmzTargetDescribeCrossAccountAttachment XAmzTarget { get; init; }
}
