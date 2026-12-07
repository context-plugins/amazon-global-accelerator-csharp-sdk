using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeListener>))]
public sealed class XAmzTargetDescribeListener : OpenStringEnum<XAmzTargetDescribeListener>
{
    private XAmzTargetDescribeListener(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeListener GlobalAcceleratorV20180706DescribeListener = new(
        "GlobalAccelerator_V20180706.DescribeListener");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DescribeListener,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GlobalAcceleratorV20180706DescribeListener => onGlobalAcceleratorV20180706DescribeListener(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DescribeListener, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706DescribeListener) onGlobalAcceleratorV20180706DescribeListener();
        else otherwise(Value);
    }
}
