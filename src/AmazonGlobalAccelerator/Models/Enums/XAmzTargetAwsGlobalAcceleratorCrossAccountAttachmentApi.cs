using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsGlobalAcceleratorCrossAccountAttachmentApi>))]
public sealed class XAmzTargetAwsGlobalAcceleratorCrossAccountAttachmentApi : OpenStringEnum<XAmzTargetAwsGlobalAcceleratorCrossAccountAttachmentApi>
{
    private XAmzTargetAwsGlobalAcceleratorCrossAccountAttachmentApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsGlobalAcceleratorCrossAccountAttachmentApi GlobalAcceleratorV20180706CreateCrossAccountAttachment = new(
        "GlobalAccelerator_V20180706.CreateCrossAccountAttachment");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706CreateCrossAccountAttachment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706CreateCrossAccountAttachment => onGlobalAcceleratorV20180706CreateCrossAccountAttachment(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706CreateCrossAccountAttachment, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706CreateCrossAccountAttachment) onGlobalAcceleratorV20180706CreateCrossAccountAttachment();
        else otherwise(Value);
    }
}
