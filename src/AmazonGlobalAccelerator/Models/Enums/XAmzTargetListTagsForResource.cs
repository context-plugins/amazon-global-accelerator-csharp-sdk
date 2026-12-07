using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource GlobalAcceleratorV20180706ListTagsForResource = new(
        "GlobalAccelerator_V20180706.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706ListTagsForResource => onGlobalAcceleratorV20180706ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListTagsForResource, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706ListTagsForResource) onGlobalAcceleratorV20180706ListTagsForResource();
        else otherwise(Value);
    }
}
