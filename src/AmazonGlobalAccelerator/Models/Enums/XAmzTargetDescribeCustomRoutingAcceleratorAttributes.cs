using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeCustomRoutingAcceleratorAttributes>))]
public sealed class XAmzTargetDescribeCustomRoutingAcceleratorAttributes : OpenStringEnum<XAmzTargetDescribeCustomRoutingAcceleratorAttributes>
{
    private XAmzTargetDescribeCustomRoutingAcceleratorAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeCustomRoutingAcceleratorAttributes GlobalAcceleratorV20180706DescribeCustomRoutingAcceleratorAttributes = new(
        "GlobalAccelerator_V20180706.DescribeCustomRoutingAcceleratorAttributes");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DescribeCustomRoutingAcceleratorAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DescribeCustomRoutingAcceleratorAttributes => onGlobalAcceleratorV20180706DescribeCustomRoutingAcceleratorAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DescribeCustomRoutingAcceleratorAttributes,
        Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DescribeCustomRoutingAcceleratorAttributes) onGlobalAcceleratorV20180706DescribeCustomRoutingAcceleratorAttributes();
        else otherwise(Value);
    }
}
