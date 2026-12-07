using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeCustomRoutingAccelerator>))]
public sealed class XAmzTargetDescribeCustomRoutingAccelerator : OpenStringEnum<XAmzTargetDescribeCustomRoutingAccelerator>
{
    private XAmzTargetDescribeCustomRoutingAccelerator(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeCustomRoutingAccelerator GlobalAcceleratorV20180706DescribeCustomRoutingAccelerator = new(
        "GlobalAccelerator_V20180706.DescribeCustomRoutingAccelerator");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DescribeCustomRoutingAccelerator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DescribeCustomRoutingAccelerator => onGlobalAcceleratorV20180706DescribeCustomRoutingAccelerator(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DescribeCustomRoutingAccelerator, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DescribeCustomRoutingAccelerator) onGlobalAcceleratorV20180706DescribeCustomRoutingAccelerator();
        else otherwise(Value);
    }
}
