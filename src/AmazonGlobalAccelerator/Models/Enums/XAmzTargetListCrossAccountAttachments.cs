using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCrossAccountAttachments>))]
public sealed class XAmzTargetListCrossAccountAttachments : OpenStringEnum<XAmzTargetListCrossAccountAttachments>
{
    private XAmzTargetListCrossAccountAttachments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCrossAccountAttachments GlobalAcceleratorV20180706ListCrossAccountAttachments = new(
        "GlobalAccelerator_V20180706.ListCrossAccountAttachments");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListCrossAccountAttachments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706ListCrossAccountAttachments => onGlobalAcceleratorV20180706ListCrossAccountAttachments(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListCrossAccountAttachments, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706ListCrossAccountAttachments) onGlobalAcceleratorV20180706ListCrossAccountAttachments();
        else otherwise(Value);
    }
}
