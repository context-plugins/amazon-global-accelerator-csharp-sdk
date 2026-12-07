using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Requests.CrossAccountAttachment;

/// <summary>
/// The inputs of the CreateCrossAccountAttachment operation.
/// </summary>
public sealed record CreateCrossAccountAttachmentOperationRequest
{
    public required XAmzTargetAwsGlobalAcceleratorCrossAccountAttachmentApi XAmzTarget { get; init; }
}
