using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCustomRoutingPortMappingsByDestination>))]
public sealed class XAmzTargetListCustomRoutingPortMappingsByDestination : OpenStringEnum<XAmzTargetListCustomRoutingPortMappingsByDestination>
{
    private XAmzTargetListCustomRoutingPortMappingsByDestination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCustomRoutingPortMappingsByDestination GlobalAcceleratorV20180706ListCustomRoutingPortMappingsByDestination = new(
        "GlobalAccelerator_V20180706.ListCustomRoutingPortMappingsByDestination");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListCustomRoutingPortMappingsByDestination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706ListCustomRoutingPortMappingsByDestination => onGlobalAcceleratorV20180706ListCustomRoutingPortMappingsByDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListCustomRoutingPortMappingsByDestination,
        Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706ListCustomRoutingPortMappingsByDestination) onGlobalAcceleratorV20180706ListCustomRoutingPortMappingsByDestination();
        else otherwise(Value);
    }
}
