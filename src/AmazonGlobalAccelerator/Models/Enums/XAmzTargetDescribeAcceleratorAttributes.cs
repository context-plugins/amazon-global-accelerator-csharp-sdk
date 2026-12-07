using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAcceleratorAttributes>))]
public sealed class XAmzTargetDescribeAcceleratorAttributes : OpenStringEnum<XAmzTargetDescribeAcceleratorAttributes>
{
    private XAmzTargetDescribeAcceleratorAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAcceleratorAttributes GlobalAcceleratorV20180706DescribeAcceleratorAttributes = new(
        "GlobalAccelerator_V20180706.DescribeAcceleratorAttributes");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DescribeAcceleratorAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DescribeAcceleratorAttributes => onGlobalAcceleratorV20180706DescribeAcceleratorAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DescribeAcceleratorAttributes, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DescribeAcceleratorAttributes) onGlobalAcceleratorV20180706DescribeAcceleratorAttributes();
        else otherwise(Value);
    }
}
