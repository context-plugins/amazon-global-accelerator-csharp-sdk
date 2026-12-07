using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAllowCustomRoutingTraffic>))]
public sealed class XAmzTargetAllowCustomRoutingTraffic : OpenStringEnum<XAmzTargetAllowCustomRoutingTraffic>
{
    private XAmzTargetAllowCustomRoutingTraffic(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAllowCustomRoutingTraffic GlobalAcceleratorV20180706AllowCustomRoutingTraffic = new(
        "GlobalAccelerator_V20180706.AllowCustomRoutingTraffic");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706AllowCustomRoutingTraffic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706AllowCustomRoutingTraffic => onGlobalAcceleratorV20180706AllowCustomRoutingTraffic(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706AllowCustomRoutingTraffic, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706AllowCustomRoutingTraffic) onGlobalAcceleratorV20180706AllowCustomRoutingTraffic();
        else otherwise(Value);
    }
}
