using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateCustomRoutingAccelerator>))]
public sealed class XAmzTargetUpdateCustomRoutingAccelerator : OpenStringEnum<XAmzTargetUpdateCustomRoutingAccelerator>
{
    private XAmzTargetUpdateCustomRoutingAccelerator(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateCustomRoutingAccelerator GlobalAcceleratorV20180706UpdateCustomRoutingAccelerator = new(
        "GlobalAccelerator_V20180706.UpdateCustomRoutingAccelerator");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706UpdateCustomRoutingAccelerator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706UpdateCustomRoutingAccelerator => onGlobalAcceleratorV20180706UpdateCustomRoutingAccelerator(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706UpdateCustomRoutingAccelerator, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706UpdateCustomRoutingAccelerator) onGlobalAcceleratorV20180706UpdateCustomRoutingAccelerator();
        else otherwise(Value);
    }
}
