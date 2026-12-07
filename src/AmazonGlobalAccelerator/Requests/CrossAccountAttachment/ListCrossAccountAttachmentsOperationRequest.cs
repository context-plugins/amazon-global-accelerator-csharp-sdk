using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.CrossAccountAttachment;

/// <summary>
/// The inputs of the ListCrossAccountAttachments operation.
/// </summary>
public sealed record ListCrossAccountAttachmentsOperationRequest
{
    public required XAmzTargetListCrossAccountAttachments XAmzTarget { get; init; }
}
