using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEndpointGroup>))]
public sealed class XAmzTargetDescribeEndpointGroup : OpenStringEnum<XAmzTargetDescribeEndpointGroup>
{
    private XAmzTargetDescribeEndpointGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEndpointGroup GlobalAcceleratorV20180706DescribeEndpointGroup = new(
        "GlobalAccelerator_V20180706.DescribeEndpointGroup");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DescribeEndpointGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DescribeEndpointGroup => onGlobalAcceleratorV20180706DescribeEndpointGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DescribeEndpointGroup, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DescribeEndpointGroup) onGlobalAcceleratorV20180706DescribeEndpointGroup();
        else otherwise(Value);
    }
}
