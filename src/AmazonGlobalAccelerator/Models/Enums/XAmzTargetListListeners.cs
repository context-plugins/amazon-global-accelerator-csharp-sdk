using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListListeners>))]
public sealed class XAmzTargetListListeners : OpenStringEnum<XAmzTargetListListeners>
{
    private XAmzTargetListListeners(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListListeners GlobalAcceleratorV20180706ListListeners = new(
        "GlobalAccelerator_V20180706.ListListeners");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListListeners,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GlobalAcceleratorV20180706ListListeners => onGlobalAcceleratorV20180706ListListeners(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListListeners, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706ListListeners) onGlobalAcceleratorV20180706ListListeners();
        else otherwise(Value);
    }
}
