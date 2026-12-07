using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAccelerator>))]
public sealed class XAmzTargetDescribeAccelerator : OpenStringEnum<XAmzTargetDescribeAccelerator>
{
    private XAmzTargetDescribeAccelerator(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAccelerator GlobalAcceleratorV20180706DescribeAccelerator = new(
        "GlobalAccelerator_V20180706.DescribeAccelerator");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DescribeAccelerator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DescribeAccelerator => onGlobalAcceleratorV20180706DescribeAccelerator(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DescribeAccelerator, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706DescribeAccelerator) onGlobalAcceleratorV20180706DescribeAccelerator();
        else otherwise(Value);
    }
}
