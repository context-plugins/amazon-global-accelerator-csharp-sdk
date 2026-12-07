using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource GlobalAcceleratorV20180706TagResource = new(
        "GlobalAccelerator_V20180706.TagResource");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706TagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GlobalAcceleratorV20180706TagResource => onGlobalAcceleratorV20180706TagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706TagResource, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706TagResource) onGlobalAcceleratorV20180706TagResource();
        else otherwise(Value);
    }
}
