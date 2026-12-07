using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateCustomRoutingListener>))]
public sealed class XAmzTargetUpdateCustomRoutingListener : OpenStringEnum<XAmzTargetUpdateCustomRoutingListener>
{
    private XAmzTargetUpdateCustomRoutingListener(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateCustomRoutingListener GlobalAcceleratorV20180706UpdateCustomRoutingListener = new(
        "GlobalAccelerator_V20180706.UpdateCustomRoutingListener");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706UpdateCustomRoutingListener,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706UpdateCustomRoutingListener => onGlobalAcceleratorV20180706UpdateCustomRoutingListener(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706UpdateCustomRoutingListener, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706UpdateCustomRoutingListener) onGlobalAcceleratorV20180706UpdateCustomRoutingListener();
        else otherwise(Value);
    }
}
