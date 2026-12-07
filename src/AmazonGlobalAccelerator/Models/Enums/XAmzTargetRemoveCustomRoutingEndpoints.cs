using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveCustomRoutingEndpoints>))]
public sealed class XAmzTargetRemoveCustomRoutingEndpoints : OpenStringEnum<XAmzTargetRemoveCustomRoutingEndpoints>
{
    private XAmzTargetRemoveCustomRoutingEndpoints(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveCustomRoutingEndpoints GlobalAcceleratorV20180706RemoveCustomRoutingEndpoints = new(
        "GlobalAccelerator_V20180706.RemoveCustomRoutingEndpoints");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706RemoveCustomRoutingEndpoints,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706RemoveCustomRoutingEndpoints => onGlobalAcceleratorV20180706RemoveCustomRoutingEndpoints(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706RemoveCustomRoutingEndpoints, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706RemoveCustomRoutingEndpoints) onGlobalAcceleratorV20180706RemoveCustomRoutingEndpoints();
        else otherwise(Value);
    }
}
