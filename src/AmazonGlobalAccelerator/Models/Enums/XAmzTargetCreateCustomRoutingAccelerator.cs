using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateCustomRoutingAccelerator>))]
public sealed class XAmzTargetCreateCustomRoutingAccelerator : OpenStringEnum<XAmzTargetCreateCustomRoutingAccelerator>
{
    private XAmzTargetCreateCustomRoutingAccelerator(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateCustomRoutingAccelerator GlobalAcceleratorV20180706CreateCustomRoutingAccelerator = new(
        "GlobalAccelerator_V20180706.CreateCustomRoutingAccelerator");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706CreateCustomRoutingAccelerator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706CreateCustomRoutingAccelerator => onGlobalAcceleratorV20180706CreateCustomRoutingAccelerator(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706CreateCustomRoutingAccelerator, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706CreateCustomRoutingAccelerator) onGlobalAcceleratorV20180706CreateCustomRoutingAccelerator();
        else otherwise(Value);
    }
}
