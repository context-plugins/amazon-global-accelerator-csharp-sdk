using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDenyCustomRoutingTraffic>))]
public sealed class XAmzTargetDenyCustomRoutingTraffic : OpenStringEnum<XAmzTargetDenyCustomRoutingTraffic>
{
    private XAmzTargetDenyCustomRoutingTraffic(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDenyCustomRoutingTraffic GlobalAcceleratorV20180706DenyCustomRoutingTraffic = new(
        "GlobalAccelerator_V20180706.DenyCustomRoutingTraffic");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DenyCustomRoutingTraffic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DenyCustomRoutingTraffic => onGlobalAcceleratorV20180706DenyCustomRoutingTraffic(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DenyCustomRoutingTraffic, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DenyCustomRoutingTraffic) onGlobalAcceleratorV20180706DenyCustomRoutingTraffic();
        else otherwise(Value);
    }
}
