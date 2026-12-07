using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeCustomRoutingListener>))]
public sealed class XAmzTargetDescribeCustomRoutingListener : OpenStringEnum<XAmzTargetDescribeCustomRoutingListener>
{
    private XAmzTargetDescribeCustomRoutingListener(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeCustomRoutingListener GlobalAcceleratorV20180706DescribeCustomRoutingListener = new(
        "GlobalAccelerator_V20180706.DescribeCustomRoutingListener");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DescribeCustomRoutingListener,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DescribeCustomRoutingListener => onGlobalAcceleratorV20180706DescribeCustomRoutingListener(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DescribeCustomRoutingListener, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DescribeCustomRoutingListener) onGlobalAcceleratorV20180706DescribeCustomRoutingListener();
        else otherwise(Value);
    }
}
