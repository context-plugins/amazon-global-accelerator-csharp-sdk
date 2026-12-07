using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListByoipCidrs>))]
public sealed class XAmzTargetListByoipCidrs : OpenStringEnum<XAmzTargetListByoipCidrs>
{
    private XAmzTargetListByoipCidrs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListByoipCidrs GlobalAcceleratorV20180706ListByoipCidrs = new(
        "GlobalAccelerator_V20180706.ListByoipCidrs");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListByoipCidrs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GlobalAcceleratorV20180706ListByoipCidrs => onGlobalAcceleratorV20180706ListByoipCidrs(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListByoipCidrs, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706ListByoipCidrs) onGlobalAcceleratorV20180706ListByoipCidrs();
        else otherwise(Value);
    }
}
