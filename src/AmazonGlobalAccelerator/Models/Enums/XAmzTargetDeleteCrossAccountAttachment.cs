using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCrossAccountAttachment>))]
public sealed class XAmzTargetDeleteCrossAccountAttachment : OpenStringEnum<XAmzTargetDeleteCrossAccountAttachment>
{
    private XAmzTargetDeleteCrossAccountAttachment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCrossAccountAttachment GlobalAcceleratorV20180706DeleteCrossAccountAttachment = new(
        "GlobalAccelerator_V20180706.DeleteCrossAccountAttachment");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DeleteCrossAccountAttachment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DeleteCrossAccountAttachment => onGlobalAcceleratorV20180706DeleteCrossAccountAttachment(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DeleteCrossAccountAttachment, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DeleteCrossAccountAttachment) onGlobalAcceleratorV20180706DeleteCrossAccountAttachment();
        else otherwise(Value);
    }
}
