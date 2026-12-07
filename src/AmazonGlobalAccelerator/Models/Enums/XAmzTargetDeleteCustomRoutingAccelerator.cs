using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCustomRoutingAccelerator>))]
public sealed class XAmzTargetDeleteCustomRoutingAccelerator : OpenStringEnum<XAmzTargetDeleteCustomRoutingAccelerator>
{
    private XAmzTargetDeleteCustomRoutingAccelerator(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCustomRoutingAccelerator GlobalAcceleratorV20180706DeleteCustomRoutingAccelerator = new(
        "GlobalAccelerator_V20180706.DeleteCustomRoutingAccelerator");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DeleteCustomRoutingAccelerator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DeleteCustomRoutingAccelerator => onGlobalAcceleratorV20180706DeleteCustomRoutingAccelerator(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DeleteCustomRoutingAccelerator, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DeleteCustomRoutingAccelerator) onGlobalAcceleratorV20180706DeleteCustomRoutingAccelerator();
        else otherwise(Value);
    }
}
