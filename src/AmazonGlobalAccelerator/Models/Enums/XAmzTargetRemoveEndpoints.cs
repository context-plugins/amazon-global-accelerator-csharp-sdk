using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveEndpoints>))]
public sealed class XAmzTargetRemoveEndpoints : OpenStringEnum<XAmzTargetRemoveEndpoints>
{
    private XAmzTargetRemoveEndpoints(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveEndpoints GlobalAcceleratorV20180706RemoveEndpoints = new(
        "GlobalAccelerator_V20180706.RemoveEndpoints");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706RemoveEndpoints,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GlobalAcceleratorV20180706RemoveEndpoints => onGlobalAcceleratorV20180706RemoveEndpoints(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706RemoveEndpoints, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706RemoveEndpoints) onGlobalAcceleratorV20180706RemoveEndpoints();
        else otherwise(Value);
    }
}
