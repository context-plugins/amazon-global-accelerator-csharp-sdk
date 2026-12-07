using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateListener>))]
public sealed class XAmzTargetUpdateListener : OpenStringEnum<XAmzTargetUpdateListener>
{
    private XAmzTargetUpdateListener(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateListener GlobalAcceleratorV20180706UpdateListener = new(
        "GlobalAccelerator_V20180706.UpdateListener");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706UpdateListener,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GlobalAcceleratorV20180706UpdateListener => onGlobalAcceleratorV20180706UpdateListener(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706UpdateListener, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706UpdateListener) onGlobalAcceleratorV20180706UpdateListener();
        else otherwise(Value);
    }
}
