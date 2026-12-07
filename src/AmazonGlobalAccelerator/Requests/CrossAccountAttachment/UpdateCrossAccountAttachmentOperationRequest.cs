using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.CrossAccountAttachment;

/// <summary>
/// The inputs of the UpdateCrossAccountAttachment operation.
/// </summary>
public sealed record UpdateCrossAccountAttachmentOperationRequest
{
    public required XAmzTargetUpdateCrossAccountAttachment XAmzTarget { get; init; }
}
