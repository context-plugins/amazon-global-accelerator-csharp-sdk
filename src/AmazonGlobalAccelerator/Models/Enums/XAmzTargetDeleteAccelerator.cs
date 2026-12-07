using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteAccelerator>))]
public sealed class XAmzTargetDeleteAccelerator : OpenStringEnum<XAmzTargetDeleteAccelerator>
{
    private XAmzTargetDeleteAccelerator(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteAccelerator GlobalAcceleratorV20180706DeleteAccelerator = new(
        "GlobalAccelerator_V20180706.DeleteAccelerator");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DeleteAccelerator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DeleteAccelerator => onGlobalAcceleratorV20180706DeleteAccelerator(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DeleteAccelerator, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706DeleteAccelerator) onGlobalAcceleratorV20180706DeleteAccelerator();
        else otherwise(Value);
    }
}
