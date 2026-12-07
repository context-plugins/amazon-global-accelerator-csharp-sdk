using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCustomRoutingListener>))]
public sealed class XAmzTargetDeleteCustomRoutingListener : OpenStringEnum<XAmzTargetDeleteCustomRoutingListener>
{
    private XAmzTargetDeleteCustomRoutingListener(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCustomRoutingListener GlobalAcceleratorV20180706DeleteCustomRoutingListener = new(
        "GlobalAccelerator_V20180706.DeleteCustomRoutingListener");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DeleteCustomRoutingListener,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DeleteCustomRoutingListener => onGlobalAcceleratorV20180706DeleteCustomRoutingListener(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DeleteCustomRoutingListener, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706DeleteCustomRoutingListener) onGlobalAcceleratorV20180706DeleteCustomRoutingListener();
        else otherwise(Value);
    }
}
