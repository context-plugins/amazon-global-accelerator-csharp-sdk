using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCustomRoutingEndpointGroups>))]
public sealed class XAmzTargetListCustomRoutingEndpointGroups : OpenStringEnum<XAmzTargetListCustomRoutingEndpointGroups>
{
    private XAmzTargetListCustomRoutingEndpointGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCustomRoutingEndpointGroups GlobalAcceleratorV20180706ListCustomRoutingEndpointGroups = new(
        "GlobalAccelerator_V20180706.ListCustomRoutingEndpointGroups");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListCustomRoutingEndpointGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706ListCustomRoutingEndpointGroups => onGlobalAcceleratorV20180706ListCustomRoutingEndpointGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListCustomRoutingEndpointGroups, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706ListCustomRoutingEndpointGroups) onGlobalAcceleratorV20180706ListCustomRoutingEndpointGroups();
        else otherwise(Value);
    }
}
