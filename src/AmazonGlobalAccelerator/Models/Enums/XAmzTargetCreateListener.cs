using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateListener>))]
public sealed class XAmzTargetCreateListener : OpenStringEnum<XAmzTargetCreateListener>
{
    private XAmzTargetCreateListener(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateListener GlobalAcceleratorV20180706CreateListener = new(
        "GlobalAccelerator_V20180706.CreateListener");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706CreateListener,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GlobalAcceleratorV20180706CreateListener => onGlobalAcceleratorV20180706CreateListener(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706CreateListener, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706CreateListener) onGlobalAcceleratorV20180706CreateListener();
        else otherwise(Value);
    }
}
