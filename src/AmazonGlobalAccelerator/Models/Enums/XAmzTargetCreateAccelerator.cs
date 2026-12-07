using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateAccelerator>))]
public sealed class XAmzTargetCreateAccelerator : OpenStringEnum<XAmzTargetCreateAccelerator>
{
    private XAmzTargetCreateAccelerator(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateAccelerator GlobalAcceleratorV20180706CreateAccelerator = new(
        "GlobalAccelerator_V20180706.CreateAccelerator");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706CreateAccelerator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706CreateAccelerator => onGlobalAcceleratorV20180706CreateAccelerator(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706CreateAccelerator, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706CreateAccelerator) onGlobalAcceleratorV20180706CreateAccelerator();
        else otherwise(Value);
    }
}
