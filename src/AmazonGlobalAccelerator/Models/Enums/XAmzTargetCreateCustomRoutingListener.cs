using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateCustomRoutingListener>))]
public sealed class XAmzTargetCreateCustomRoutingListener : OpenStringEnum<XAmzTargetCreateCustomRoutingListener>
{
    private XAmzTargetCreateCustomRoutingListener(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateCustomRoutingListener GlobalAcceleratorV20180706CreateCustomRoutingListener = new(
        "GlobalAccelerator_V20180706.CreateCustomRoutingListener");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706CreateCustomRoutingListener,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706CreateCustomRoutingListener => onGlobalAcceleratorV20180706CreateCustomRoutingListener(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706CreateCustomRoutingListener, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706CreateCustomRoutingListener) onGlobalAcceleratorV20180706CreateCustomRoutingListener();
        else otherwise(Value);
    }
}
