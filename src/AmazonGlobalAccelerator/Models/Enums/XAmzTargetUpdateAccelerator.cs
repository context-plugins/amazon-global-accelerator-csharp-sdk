using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateAccelerator>))]
public sealed class XAmzTargetUpdateAccelerator : OpenStringEnum<XAmzTargetUpdateAccelerator>
{
    private XAmzTargetUpdateAccelerator(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateAccelerator GlobalAcceleratorV20180706UpdateAccelerator = new(
        "GlobalAccelerator_V20180706.UpdateAccelerator");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706UpdateAccelerator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706UpdateAccelerator => onGlobalAcceleratorV20180706UpdateAccelerator(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706UpdateAccelerator, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706UpdateAccelerator) onGlobalAcceleratorV20180706UpdateAccelerator();
        else otherwise(Value);
    }
}
