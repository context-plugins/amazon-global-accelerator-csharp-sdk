using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCustomRoutingEndpointGroup>))]
public sealed class XAmzTargetDeleteCustomRoutingEndpointGroup : OpenStringEnum<XAmzTargetDeleteCustomRoutingEndpointGroup>
{
    private XAmzTargetDeleteCustomRoutingEndpointGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCustomRoutingEndpointGroup GlobalAcceleratorV20180706DeleteCustomRoutingEndpointGroup = new(
        "GlobalAccelerator_V20180706.DeleteCustomRoutingEndpointGroup");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DeleteCustomRoutingEndpointGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DeleteCustomRoutingEndpointGroup => onGlobalAcceleratorV20180706DeleteCustomRoutingEndpointGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DeleteCustomRoutingEndpointGroup, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DeleteCustomRoutingEndpointGroup) onGlobalAcceleratorV20180706DeleteCustomRoutingEndpointGroup();
        else otherwise(Value);
    }
}
