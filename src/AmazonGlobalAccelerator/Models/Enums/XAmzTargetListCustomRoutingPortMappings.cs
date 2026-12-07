using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCustomRoutingPortMappings>))]
public sealed class XAmzTargetListCustomRoutingPortMappings : OpenStringEnum<XAmzTargetListCustomRoutingPortMappings>
{
    private XAmzTargetListCustomRoutingPortMappings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCustomRoutingPortMappings GlobalAcceleratorV20180706ListCustomRoutingPortMappings = new(
        "GlobalAccelerator_V20180706.ListCustomRoutingPortMappings");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListCustomRoutingPortMappings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706ListCustomRoutingPortMappings => onGlobalAcceleratorV20180706ListCustomRoutingPortMappings(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListCustomRoutingPortMappings, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706ListCustomRoutingPortMappings) onGlobalAcceleratorV20180706ListCustomRoutingPortMappings();
        else otherwise(Value);
    }
}
