using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource GlobalAcceleratorV20180706UntagResource = new(
        "GlobalAccelerator_V20180706.UntagResource");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706UntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GlobalAcceleratorV20180706UntagResource => onGlobalAcceleratorV20180706UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706UntagResource, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706UntagResource) onGlobalAcceleratorV20180706UntagResource();
        else otherwise(Value);
    }
}
