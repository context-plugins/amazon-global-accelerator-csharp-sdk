using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdvertiseByoipCidr>))]
public sealed class XAmzTargetAdvertiseByoipCidr : OpenStringEnum<XAmzTargetAdvertiseByoipCidr>
{
    private XAmzTargetAdvertiseByoipCidr(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdvertiseByoipCidr GlobalAcceleratorV20180706AdvertiseByoipCidr = new(
        "GlobalAccelerator_V20180706.AdvertiseByoipCidr");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706AdvertiseByoipCidr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706AdvertiseByoipCidr => onGlobalAcceleratorV20180706AdvertiseByoipCidr(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706AdvertiseByoipCidr, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706AdvertiseByoipCidr) onGlobalAcceleratorV20180706AdvertiseByoipCidr();
        else otherwise(Value);
    }
}
