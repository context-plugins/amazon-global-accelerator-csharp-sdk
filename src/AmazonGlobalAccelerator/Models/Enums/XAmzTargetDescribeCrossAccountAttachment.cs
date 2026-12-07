using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeCrossAccountAttachment>))]
public sealed class XAmzTargetDescribeCrossAccountAttachment : OpenStringEnum<XAmzTargetDescribeCrossAccountAttachment>
{
    private XAmzTargetDescribeCrossAccountAttachment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeCrossAccountAttachment GlobalAcceleratorV20180706DescribeCrossAccountAttachment = new(
        "GlobalAccelerator_V20180706.DescribeCrossAccountAttachment");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DescribeCrossAccountAttachment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DescribeCrossAccountAttachment => onGlobalAcceleratorV20180706DescribeCrossAccountAttachment(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DescribeCrossAccountAttachment, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DescribeCrossAccountAttachment) onGlobalAcceleratorV20180706DescribeCrossAccountAttachment();
        else otherwise(Value);
    }
}
