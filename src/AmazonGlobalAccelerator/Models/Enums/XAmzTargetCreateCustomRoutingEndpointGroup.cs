using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateCustomRoutingEndpointGroup>))]
public sealed class XAmzTargetCreateCustomRoutingEndpointGroup : OpenStringEnum<XAmzTargetCreateCustomRoutingEndpointGroup>
{
    private XAmzTargetCreateCustomRoutingEndpointGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateCustomRoutingEndpointGroup GlobalAcceleratorV20180706CreateCustomRoutingEndpointGroup = new(
        "GlobalAccelerator_V20180706.CreateCustomRoutingEndpointGroup");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706CreateCustomRoutingEndpointGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706CreateCustomRoutingEndpointGroup => onGlobalAcceleratorV20180706CreateCustomRoutingEndpointGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706CreateCustomRoutingEndpointGroup, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706CreateCustomRoutingEndpointGroup) onGlobalAcceleratorV20180706CreateCustomRoutingEndpointGroup();
        else otherwise(Value);
    }
}
