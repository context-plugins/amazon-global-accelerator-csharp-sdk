using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteListener>))]
public sealed class XAmzTargetDeleteListener : OpenStringEnum<XAmzTargetDeleteListener>
{
    private XAmzTargetDeleteListener(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteListener GlobalAcceleratorV20180706DeleteListener = new(
        "GlobalAccelerator_V20180706.DeleteListener");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DeleteListener,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GlobalAcceleratorV20180706DeleteListener => onGlobalAcceleratorV20180706DeleteListener(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DeleteListener, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706DeleteListener) onGlobalAcceleratorV20180706DeleteListener();
        else otherwise(Value);
    }
}
