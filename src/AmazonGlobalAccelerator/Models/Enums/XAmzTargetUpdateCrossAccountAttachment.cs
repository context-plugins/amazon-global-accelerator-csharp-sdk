using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateCrossAccountAttachment>))]
public sealed class XAmzTargetUpdateCrossAccountAttachment : OpenStringEnum<XAmzTargetUpdateCrossAccountAttachment>
{
    private XAmzTargetUpdateCrossAccountAttachment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateCrossAccountAttachment GlobalAcceleratorV20180706UpdateCrossAccountAttachment = new(
        "GlobalAccelerator_V20180706.UpdateCrossAccountAttachment");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706UpdateCrossAccountAttachment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706UpdateCrossAccountAttachment => onGlobalAcceleratorV20180706UpdateCrossAccountAttachment(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706UpdateCrossAccountAttachment, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706UpdateCrossAccountAttachment) onGlobalAcceleratorV20180706UpdateCrossAccountAttachment();
        else otherwise(Value);
    }
}
