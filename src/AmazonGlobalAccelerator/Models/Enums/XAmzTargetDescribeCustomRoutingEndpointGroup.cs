using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeCustomRoutingEndpointGroup>))]
public sealed class XAmzTargetDescribeCustomRoutingEndpointGroup : OpenStringEnum<XAmzTargetDescribeCustomRoutingEndpointGroup>
{
    private XAmzTargetDescribeCustomRoutingEndpointGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeCustomRoutingEndpointGroup GlobalAcceleratorV20180706DescribeCustomRoutingEndpointGroup = new(
        "GlobalAccelerator_V20180706.DescribeCustomRoutingEndpointGroup");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DescribeCustomRoutingEndpointGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DescribeCustomRoutingEndpointGroup => onGlobalAcceleratorV20180706DescribeCustomRoutingEndpointGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DescribeCustomRoutingEndpointGroup, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DescribeCustomRoutingEndpointGroup) onGlobalAcceleratorV20180706DescribeCustomRoutingEndpointGroup();
        else otherwise(Value);
    }
}
