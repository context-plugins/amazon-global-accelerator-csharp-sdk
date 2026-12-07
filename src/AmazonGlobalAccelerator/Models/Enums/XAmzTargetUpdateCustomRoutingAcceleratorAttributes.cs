using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateCustomRoutingAcceleratorAttributes>))]
public sealed class XAmzTargetUpdateCustomRoutingAcceleratorAttributes : OpenStringEnum<XAmzTargetUpdateCustomRoutingAcceleratorAttributes>
{
    private XAmzTargetUpdateCustomRoutingAcceleratorAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateCustomRoutingAcceleratorAttributes GlobalAcceleratorV20180706UpdateCustomRoutingAcceleratorAttributes = new(
        "GlobalAccelerator_V20180706.UpdateCustomRoutingAcceleratorAttributes");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706UpdateCustomRoutingAcceleratorAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706UpdateCustomRoutingAcceleratorAttributes => onGlobalAcceleratorV20180706UpdateCustomRoutingAcceleratorAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706UpdateCustomRoutingAcceleratorAttributes,
        Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706UpdateCustomRoutingAcceleratorAttributes) onGlobalAcceleratorV20180706UpdateCustomRoutingAcceleratorAttributes();
        else otherwise(Value);
    }
}
