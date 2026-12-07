using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateAcceleratorAttributes>))]
public sealed class XAmzTargetUpdateAcceleratorAttributes : OpenStringEnum<XAmzTargetUpdateAcceleratorAttributes>
{
    private XAmzTargetUpdateAcceleratorAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateAcceleratorAttributes GlobalAcceleratorV20180706UpdateAcceleratorAttributes = new(
        "GlobalAccelerator_V20180706.UpdateAcceleratorAttributes");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706UpdateAcceleratorAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706UpdateAcceleratorAttributes => onGlobalAcceleratorV20180706UpdateAcceleratorAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706UpdateAcceleratorAttributes, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706UpdateAcceleratorAttributes) onGlobalAcceleratorV20180706UpdateAcceleratorAttributes();
        else otherwise(Value);
    }
}
