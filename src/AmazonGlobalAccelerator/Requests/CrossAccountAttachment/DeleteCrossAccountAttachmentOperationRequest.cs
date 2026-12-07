using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.CrossAccountAttachment;

/// <summary>
/// The inputs of the DeleteCrossAccountAttachment operation.
/// </summary>
public sealed record DeleteCrossAccountAttachmentOperationRequest
{
    public required XAmzTargetDeleteCrossAccountAttachment XAmzTarget { get; init; }
}
