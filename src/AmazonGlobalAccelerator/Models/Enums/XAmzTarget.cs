using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget GlobalAcceleratorV20180706AddCustomRoutingEndpoints = new(
        "GlobalAccelerator_V20180706.AddCustomRoutingEndpoints");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706AddCustomRoutingEndpoints,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706AddCustomRoutingEndpoints => onGlobalAcceleratorV20180706AddCustomRoutingEndpoints(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706AddCustomRoutingEndpoints, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706AddCustomRoutingEndpoints) onGlobalAcceleratorV20180706AddCustomRoutingEndpoints();
        else otherwise(Value);
    }
}
