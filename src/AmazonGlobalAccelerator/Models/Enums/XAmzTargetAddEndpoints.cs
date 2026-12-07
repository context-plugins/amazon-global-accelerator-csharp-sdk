using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddEndpoints>))]
public sealed class XAmzTargetAddEndpoints : OpenStringEnum<XAmzTargetAddEndpoints>
{
    private XAmzTargetAddEndpoints(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddEndpoints GlobalAcceleratorV20180706AddEndpoints = new(
        "GlobalAccelerator_V20180706.AddEndpoints");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706AddEndpoints,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GlobalAcceleratorV20180706AddEndpoints => onGlobalAcceleratorV20180706AddEndpoints(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706AddEndpoints, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706AddEndpoints) onGlobalAcceleratorV20180706AddEndpoints();
        else otherwise(Value);
    }
}
