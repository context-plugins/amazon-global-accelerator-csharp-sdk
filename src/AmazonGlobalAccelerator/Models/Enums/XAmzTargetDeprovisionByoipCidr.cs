using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeprovisionByoipCidr>))]
public sealed class XAmzTargetDeprovisionByoipCidr : OpenStringEnum<XAmzTargetDeprovisionByoipCidr>
{
    private XAmzTargetDeprovisionByoipCidr(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeprovisionByoipCidr GlobalAcceleratorV20180706DeprovisionByoipCidr = new(
        "GlobalAccelerator_V20180706.DeprovisionByoipCidr");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DeprovisionByoipCidr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DeprovisionByoipCidr => onGlobalAcceleratorV20180706DeprovisionByoipCidr(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DeprovisionByoipCidr, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706DeprovisionByoipCidr) onGlobalAcceleratorV20180706DeprovisionByoipCidr();
        else otherwise(Value);
    }
}
