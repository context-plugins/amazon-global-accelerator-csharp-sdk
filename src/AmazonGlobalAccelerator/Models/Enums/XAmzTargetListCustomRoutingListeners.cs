using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCustomRoutingListeners>))]
public sealed class XAmzTargetListCustomRoutingListeners : OpenStringEnum<XAmzTargetListCustomRoutingListeners>
{
    private XAmzTargetListCustomRoutingListeners(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCustomRoutingListeners GlobalAcceleratorV20180706ListCustomRoutingListeners = new(
        "GlobalAccelerator_V20180706.ListCustomRoutingListeners");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListCustomRoutingListeners,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706ListCustomRoutingListeners => onGlobalAcceleratorV20180706ListCustomRoutingListeners(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListCustomRoutingListeners, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706ListCustomRoutingListeners) onGlobalAcceleratorV20180706ListCustomRoutingListeners();
        else otherwise(Value);
    }
}
