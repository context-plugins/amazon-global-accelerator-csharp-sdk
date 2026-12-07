using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCustomRoutingAccelerators>))]
public sealed class XAmzTargetListCustomRoutingAccelerators : OpenStringEnum<XAmzTargetListCustomRoutingAccelerators>
{
    private XAmzTargetListCustomRoutingAccelerators(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCustomRoutingAccelerators GlobalAcceleratorV20180706ListCustomRoutingAccelerators = new(
        "GlobalAccelerator_V20180706.ListCustomRoutingAccelerators");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListCustomRoutingAccelerators,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706ListCustomRoutingAccelerators => onGlobalAcceleratorV20180706ListCustomRoutingAccelerators(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListCustomRoutingAccelerators, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706ListCustomRoutingAccelerators) onGlobalAcceleratorV20180706ListCustomRoutingAccelerators();
        else otherwise(Value);
    }
}
